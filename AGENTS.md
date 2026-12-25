# AGENTS.md

## 项目定位

- WindBot 是面向 YGOPro/YGOSharp/SRVPro 协议的 C# 决斗机器人，本质上是一个自动操作的 YGOPro 客户端。
- 主程序基于 .NET Framework 4.8，解决方案支持 Any CPU 和 x86，当前默认平台与 CI 主验证平台为 Any CPU；项目是旧式非 SDK `.csproj`，不要默认使用仅适用于现代 .NET/SDK 项目的工具和 API。
- 机器人只能使用服务器发给当前客户端的信息。对方手牌、牌组、盖卡等未公开信息通常只有数量或 `Id == 0` 的占位对象，不能读取、推断或硬编码其真实内容。
- 服务器在要求客户端响应时已经给出了合法操作候选。牌组 AI 的职责主要是判断“现在是否值得这样做”以及“选哪个目标”，而不是复述发动条件。

## 解决方案与运行链路

解决方案包含两个项目：

- `WindBot.csproj`：控制台主程序，包含网络协议、客户端状态和全部决斗 AI；输出 `WindBot.exe`。
- `BotWrapper/BotWrapper.csproj`：供 YGOPro 人机模式调用的轻量启动器，整理启动参数并启动 `WindBot.exe`；输出 `Bot.exe`。

主程序的调用链如下：

1. `Program.cs` 读取命令行或配置文件，初始化牌组注册表和 `cards.cdb`，然后以单实例模式或 HTTP server 模式启动机器人。
2. `Game/GameClient.cs` 建立连接、进入房间并把收到的数据包交给 `GameBehavior`。
3. `Game/GameBehavior.cs` 按 `StocMessage`/`GameMessage` 解包，更新 `Duel`、`ClientField`、`ClientCard` 等客户端可见状态，并在需要响应时调用 `GameAI`。
4. `Game/GameAI.cs` 整理服务端给出的合法候选，按优先级查询当前牌组的 `Executor` 并返回决策；`GameBehavior` 负责验证、编码并把响应发回服务器。
5. `Game/AI/DecksManager.cs` 通过反射发现带 `[Deck]` 的执行器，并为每局实例化对应牌组 AI。
6. `Game/AI/Executor.cs` 定义公共回调和有序的 `CardExecutor` 列表；各牌组通常继承 `DefaultExecutor`。

server 模式会为每个有效的 `/runbot` HTTP 请求创建独立线程和独立的 `GameClient`/`Duel`/`Executor`。不要把单局可变状态放进静态字段，也不要让不同机器人实例共享未同步的牌组状态。

## 目录职责

- `Game/`：决斗状态、消息处理、主阶段/战斗阶段动作模型。
- `Game/AI/`：AI 调度、选择队列、通用决策、卡片扩展方法和领域常量。
- `Game/AI/Decks/`：各牌组的专用执行器，是新增或调整牌组逻辑的首选位置。
- `Game/AI/Enums/`：跨牌组共享的已知卡分类，例如压制卡、危险怪兽、不可取对象等。
- `YGOSharp.Network/`：TCP 数据帧和 CTOS/STOC 协议层。
- `YGOSharp.OCGWrapper/`、`YGOSharp.OCGWrapper.Enums/`：卡片数据库模型和协议/规则枚举。
- `Decks/`：运行时 `.ydk` 牌组文件。
- `Dialogs/`：运行时 JSON 对话资源。
- `BotWrapper/`：外部 bot 启动包装器及其配置。

层次边界应保持清晰：

- 协议解析和客户端状态同步放在 `GameBehavior`/网络层。
- 通用、确实能被多个牌组复用的决策放在 `DefaultExecutor`、`AIUtil`、`CardExtension` 或共享枚举中。
- 单一牌组的展开路线、卡片优先级和临时标志留在对应牌组执行器中。
- 不要为了一个牌组的特例污染协议层或全局默认逻辑。

## AI 决策模型

### `AddExecutor` 顺序就是优先级

`GameAI` 会按注册顺序遍历 `Executor.Executors`，再遍历服务器给出的候选卡；第一个匹配且返回 `true` 的执行器立即胜出。因此：

- 构造函数中的 `AddExecutor` 顺序具有决定性影响，调整顺序属于行为修改，不是格式整理。
- 更具体、更紧急的响应放在前面，通用处理和兜底放在后面。
- 同一张卡的不同效果或不同局面可以注册多次；需要用 `Card`、`ActivateDescription`、`CurrentTiming` 和当前连锁状态区分。
- `AddExecutor(type, cardId)` 表示匹配后在牌组级别无条件接受，仅受 `OnPreActivate` 等通用逻辑影响；只应在所有合法出现时都适合执行的场景使用。
- `GoToBattlePhase`、`GoToEndPhase`、`Surrender` 等没有卡片上下文，其条件函数不能依赖 `Card`。

服务器给出的候选已经满足“能否发动/召唤”的基本规则，所以执行器条件应回答“是否适合发动/召唤”。只有在策略确实需要时，才检查会被无效、资源不足、后续路线冲突、每回合次数等因素。
特别地，支付生命值发动的效果在规则上允许自杀，此类效果的执行器条件应该检查当前生命值以避免自杀。

执行器条件可能在一次响应过程中被多次查询。避免在返回 `false` 的路径上消耗资源、写入已发动标志或排入残留选择；只有确定接受动作时才提交与该动作绑定的选择和状态。

### 已知架构局限

- 机器人无法得知自己或对方发动某个效果后，游戏引擎和卡片脚本接下来会如何处理。它只能依据服务器当前已发送的状态，以及编写者对卡片效果和规则的知识做基本判断；这是本项目最主要的局限之一。不要把策略写成能够预演脚本、完整结算效果或读取未来状态。
- 卡片逻辑中的选卡是预先选择：执行器接受动作时通过 `AI.Select*` 排入选择，等处理效果的选择消息到达后再消费。目前预选项与具体效果、连锁环节之间没有稳定的一一对应关系，同一连锁包含多次发动或选择流程与预期不一致时可能消费错位；这是另一项主要局限。
- 预先选择的顺序必须与卡片脚本实际发出选择请求的顺序一致。卡片脚本可参考 `https://raw.githubusercontent.com/Fluorohydride/ygopro-scripts/refs/heads/master/c{id}.lua`，其中 `{id}` 替换为卡片 `Id`；较复杂的效果不能仅凭效果文本猜测选目标、选cost、选素材等请求的先后顺序。

### 卡号与卡名

- 卡号指游戏王卡片左下角的 8 位数字密码，项目中称为 `Id` 或 `Code`。YGOPro 协议和本项目均使用卡号识别卡片。
- 异画共用非异画 `Id`，规则同名卡保留各自的 `Id`，改名效果不改变 `Id`。
- AI 决策不区分异画，提供给决策层的卡号统一为非异画 `Id`，故牌组常量和查询参数应只使用非异画 `Id`。
- 规则同名卡因效果不同，使用卡片上不同的 `Id`，但 `OriginalCodeRule` 相同。
- `ClientCard.IsCode` 按 `Id` 匹配。普通卡的规则同名和临时改名均不参与匹配，但衍生物是特例，允许 `OriginalCodeRule` 匹配。
- `Bot.HasInMonstersZone`、`AI.SelectCard(id)`、`AI.SelectMaterials(ids)` 等使用 `IsCode` 匹配，也适用衍生物特例。`AddExecutor` 和 `Bot.HasInDeck` 按具体 `Id` 匹配。
- 数据库中的 `NamedCard.Alias` 可能表示异画或规则同名，统一由 `NamedCard.IsAltartAlias()` 区分。`ClientCard.Alias` 还会随决斗中的改名效果更新，牌组逻辑不应直接依赖该字段。
- 判断游戏中当前卡名时使用 `card.CurrentCode == id`。`CurrentCode` 是 `Alias` 的只读包装，优先取非零的 `Alias`，否则取 `Id`。
- 判断是否存在满足指定卡名要求的卡片时，应按 `CurrentCode` 筛选相应区域。需要按当前卡名预选时，优先传入筛选后的 `ClientCard` 对象或对象列表。
- 判断规则上的原本卡名时使用 `card.OriginalCodeRule == id`。`OriginalCodeRule` 合并异画和规则同名卡，不受临时改名影响。按原本卡名查询己方牌组使用 `Bot.HasInDeckByOriginalCodeRule(code)`。
- 连锁发动快照中的 `ActivateId` 和 `ActivateOriginalCodeRule` 分别对应发动时的 `Id` 和 `OriginalCodeRule`。`ChainInfo.IsActivateCode(id)` 只匹配 `ActivateId`。墓穴的指名者等按发动来源的原本卡名判断时使用 `ActivateOriginalCodeRule`。`ChainInfo.IsCode(id)` 调用活卡的 `RelatedCard.IsCode(id)`。
- `ClientCard.RawId` 和连锁快照中的 `ActivateRawId` 保留协议原始卡号。除非有明确需求区分异画或保留原始卡号，牌组执行器不应使用这两个字段。
- 移植 Lua 的 `Card.IsCode` 时要注意，Lua 检查游戏中的当前卡名而不是原本卡名，不能直接照搬为 WindBot 的 `IsCode`。

以墓地中的阿不思的落胤、黑衣龙和白龙之落胤为例，假设黑衣龙的改名效果适用，且没有其他改名效果。

| 查询 | 阿不思的落胤（含异画） | 黑衣龙 | 白龙之落胤 |
| --- | --- | --- | --- |
| `card.IsCode(CardId.FallenOfAlbaz)` | 是 | 否 | 否 |
| `card.IsCode(CardId.AlbionTheShroudedDragon)` | 否 | 是 | 否 |
| `card.IsCode(CardId.FallenOfTheWhiteDragon)` | 否 | 否 | 是 |
| `card.CurrentCode == CardId.FallenOfAlbaz` | 是 | 是 | 是 |
| `card.OriginalCodeRule == CardId.FallenOfAlbaz` | 是 | 否 | 是 |

### 上下文、状态与选择

- `Executor.SetCard` 会在查询执行器条件前设置当前 `Type`、`Card`、`ActivateDescription`、`CurrentTiming`。这些字段只表示“当前正在查询的执行器候选”，不是当前决斗动作或当前连锁的全局上下文；仅可在执行器条件及其同步调用的辅助方法中使用。
- `OnSelectCard`、`OnSelectPlace`、`OnSelectPosition` 等函数和生命周期回调不得依赖上述字段。应根据回调参数、`Duel.GetCurrentChainCard()`、`Duel.GetCurrentSolvingChainInfo()` 或明确维护的牌组状态识别上下文；在回调中假设评估某张候选卡时，应把候选卡、效果描述和时点显式传给辅助方法。
- `Bot` 和 `Enemy` 分别是本机视角的 `Duel.Fields[0]` 与 `Duel.Fields[1]`；协议玩家编号应通过现有本地化逻辑转换，不要自行假定座位编号。
- 优先使用 `ClientField`、`ClientCard`、`AIUtil`、`CardExtension` 的现有查询方法，避免重复遍历和散落的区域位掩码。
- 未知卡的 `Id` 可能为 `0`，`Data`/`Name` 可能为 `null`。对隐藏区域只能依赖客户端实际知道的数量、位置和已公开历史；己方牌组的卡号计数应通过专用 API 查询。
- 脚本的 `aux.Stringid(code, index)` 与 WindBot 的 `Util.GetStringId(id, option)` 使用相同编码：`cardId * 16 + offset`。其中 `offset` 是从 `0` 开始的字符串偏移量，不是 Lua 表下标；它对应 YGOPro 的 `cards.cdb` 的 `texts.str{offset + 1}`，例如偏移量 `0` 对应 `str1`，偏移量 `3` 对应 `str4`。
- `StringId` 的偏移量不一定等同于卡片效果编号。判断某个描述值的实际语义时，应同时核对卡片脚本中该值传给了哪个 API。难以确定时可以查询 `cards.cdb` 中对应的 `texts.str*` 内容。
- 避免无意义或错误地检查 `ActivateDescription`。只有同一候选上下文确实可能对应多个效果、且协议会提供真实效果描述时才用它区分；单独出现的可选诱发效果可能以通用提示到达并被转换为 `-1`，此时 `-1` 只表示描述未知，不能默认映射到某个效果。优先用卡片位置、阶段、事件状态等可靠上下文区分；脚本在单个效果内部通过 `Duel.SelectOption` 等 API 提供的选项也不能用 `ActivateDescription` 判断。
- `Bot.Deck` 只表示客户端可见的牌堆槽位，不可直接按其中对象的卡号查询剩余牌组：决斗开始时其中的卡通常为 `Id == 0`，洗牌后也会被重置为 `Id == 0`。因此禁止用 `Bot.Deck.Any(card => card.IsCode(...))` 或等价写法判断某卡是否仍在牌组。
- 需要判断己方牌组中是否还有某卡时，使用 `Bot.HasInDeck(...)` 或 `Bot.GetCardCountInDeck(...)`；这些方法从本地 `.ydk` 初始化计数并随服务器消息维护。Tag Duel 中己方非活动队友的牌组不能查询。
- 牌组执行器的回合、阶段、连锁、召唤尝试和使用次数标志应在 `OnNewTurn`、`OnNewPhase`、`OnChainEnd`、`OnSpSummoning`、`OnMove` 等正确生命周期回调中维护和重置。
- `Duel.CurrentChain`、`CurrentChainInfo`、`ChainTargets`、`LastSummonedCards` 等状态由消息流维护；使用前注意它表示当前客户端已收到的时点，而不是完整规则模拟。
- `GameBehavior.OnChaining` 先调用牌组的 `OnChaining(int player, ClientCard card)`，再将本次发动写入 `CurrentChain`、`CurrentChainInfo` 并更新 `LastChainPlayer`。回调内用参数 `player` 和 `card` 识别本次发动，此时 `Duel.GetCurrentChainCard()` 返回上一连锁环节的卡，首个环节则返回 `null`。

动作和后续选卡通常分两步发生：

- 在接受动作前用 `AI.SelectCard`、`AI.SelectNextCard`、`AI.SelectThirdCard`、`AI.SelectMaterials`、`AI.SelectPlace`、`AI.SelectPosition`、`AI.SelectOption` 等预设后续响应。
- `SelectCard` 是第一个选择；必须先调用它，再调用 `SelectNextCard`/`SelectThirdCard`。
- 选择器会在后续服务端选择消息到达时消费，并可能跨越多个连续选择。不要排入与实际效果流程不一致的额外选择。
- 复杂的、依赖 `hint`/`min`/`max`/候选集合的选择应覆盖 `OnSelectCard` 或素材选择回调；无法处理时返回 `base`/`null`，让通用逻辑继续。
- 返回的卡片数量必须满足 `min`/`max`，并且对象必须来自服务器传入的候选集合；唯一的数量例外是 `cancelable == true` 时可以返回空列表以取消选择。

必发效果的发动和选卡需要特别处理：

- 必发效果可能由服务器标记为强制候选，尤其是候选总数为一，且该候选为强制候选时，`GameBehavior` 会直接选择该候选，牌组注册的 `Activate` 执行器、条件函数和 `Executor.OnSelectChain` 都不会被调用。因此不要依赖发动条件函数为必发效果排入 `AI.Select*`、设置状态或完成其他副作用；通常只需让服务器发动，并在实际选择回调中处理选卡。
- 也就是说，`AddExecutor(ExecutorType.Activate, CardId.Sangan, SanganActivate);` 中在 `SanganActivate` 调用 `AI.SelectCard` 等方法基本是无意义的；必发效果的 `ExecutorType.Activate` 的意义应仅限于多个同时发动候选的优先级。
- 卡片发动时选择支付代价或选择指定目标，发生在连锁建立阶段。此时该卡已经加入 `Duel.CurrentChain`，但尚未进入连锁处理，应在 `OnSelectCard` 中用 `Duel.GetCurrentChainCard()` 识别最新连锁卡；同时检查控制者、卡号和 `hint`，再从服务器给出的候选中返回对象。
- 效果处理时才进行的选卡，例如从牌组检索、特殊召唤或效果处理中的丢弃，发生在连锁处理阶段，应在 `OnSelectCard` 中用 `Duel.GetCurrentSolvingChainInfo()` 识别正在处理的连锁。优先用发动快照字段判断：`ActivatePlayer`（发动者）、`IsActivateCode` / `ActivateId`（发动卡号）、`ActivateSequence` / `ActivateLocation` 等。该方法在发动、支付代价和指定目标时会返回 `null`。仅当需要活卡引用比较（如 `Enemy.SpellZone[i] == info.RelatedCard`）或调试日志时再使用 `RelatedCard`；一般不要用 `GetCurrentSolvingChainCard()` 做卡号/控制者判断。
- 注意，**发动条件函数可能被完全绕过的问题仅限于强制候选**，典型情况是满足条件必定发动的 `EFFECT_TYPE_TRIGGER_F` 效果。效果文本中写“〇〇的场合才能发动”通常不是必发效果，写“〇〇的场合发动”通常是必发效果。普通可选发动的效果一般应使用 `AI.SelectCard` 等方法预先选择，仅在选择目标难以预测时改用 `OnSelectCard` 处理；一旦改用 `OnSelectCard`，上述连锁建立阶段与处理阶段的上下文区分同样适用，并不限于必发效果。
- `GetCurrentChainCard()` 只表示尚未开始处理时的最新连锁卡，连锁开始处理后返回 `null`；`GetCurrentSolvingChainInfo()` / `GetCurrentSolvingChainCard()` 只表示当前正在处理的连锁（Info 为发动快照，Card 为活卡引用）。识别处理中的连锁源时优先用 Info。不要用 `CurrentChain.LastOrDefault()` 或 `AIUtil.GetLastChainCard()` 代替这一区分，否则多段连锁倒序处理时可能把选卡归给错误的连锁卡。
- 如果同一张卡同时具有发动时目标、处理时选卡或多个不同效果，必须结合 `hint`、候选区域和必要的效果描述进一步区分。不要让 `OnSelectCard` 返回选择的同时还保留同一流程的预选队列，否则残留选择可能污染下一次选卡。

## 新增或修改牌组

新增牌组时通常需要同时完成：

1. 在 `Game/AI/Decks/` 添加继承 `DefaultExecutor` 的执行器。
2. 添加唯一的 `[Deck("外部名称", "AI_牌组文件名", "级别")]`。外部名称用于 `Deck=...`；文件名对应 `Decks/<文件名>.ydk`，不带扩展名。
3. 在 `Decks/` 添加匹配的 `.ydk`。
4. 从高到低注册 `AddExecutor`，并实现必要的目标、素材、选项、位置等回调。
5. `BotWrapper/bot.conf`、`Dialogs/` 等素材一般人工编写，新增牌组时不要自行编写，而是提醒用户修改。

注意：

- `[Deck]` 名称重复会在 `DecksManager.Init()` 初始化字典时失败。
- 未指定牌组时，随机选择只接受 `Level == "Normal"` 的执行器；`Easy`、`NotFinished`、`Test` 不会进入普通随机池。
- `Game/AI/Decks/*.cs`、`Game/AI/Enums/*.cs`、`Decks/*.ydk` 和 `Dialogs/*.json` 已由项目文件通配包含。
- 旧式项目不会自动包含其他目录中的新 `.cs` 文件；在核心目录新增源码时必须同步检查 `WindBot.csproj` 的 `<Compile Include=...>`。
- 卡片静态数据来自运行时 `cards.cdb`。不要仅为某张卡复制数据库字段到代码；卡号常量和确有必要的策略分类除外。

修改已有牌组时，先阅读它的构造函数注册顺序、相关覆盖回调和邻近的同类牌组实现。尽量做局部修改，避免顺手重排整个执行器列表或大范围统一旧代码风格。

## 协议和核心状态修改

- `GameBehavior` 的读取顺序、整数宽度、控制者转换和响应格式必须与协议完全一致；不要在没有协议依据时增删字段。
- 新增 `GameMessage`/`StocMessage` 处理时，同时检查枚举、消息注册、状态更新和响应路径。
- 状态应先在 `Duel`/`ClientField`/`ClientCard` 中正确落地，再供 AI 使用；不要让牌组执行器直接解析网络包。
- 区域、位置、卡片类型和查询标志使用 `YGOSharp.OCGWrapper.Enums` 中的枚举。位标志判断保留按位语义，不要改成普通相等判断。
- 公共行为修改会影响全部牌组。修改 `DefaultExecutor`、`AIUtil`、`GameAI` 或选择器时，要快速检查多个调用点以及兜底行为。

## 构建与验证

- CI 在 Windows 上使用 MSBuild 构建 `WindBot.sln` 的 Release 配置，未显式指定平台时使用项目默认的 Any CPU；Mono CI 也显式构建 Release Any CPU。本地对应命令为：

  ```powershell
  msbuild WindBot.sln /t:Build /p:Configuration=Release
  ```

- 这是旧式 .NET Framework 解决方案，优先使用 Visual Studio/MSBuild；不要把 `dotnet build` 当作默认验证方式。
- 仓库目前没有自动化测试项目。不要声称“测试通过”来代替实际构建或对局验证。
- 文档、对话或单纯 `.ydk` 修改通常无需编译。修改 C# 时按影响范围决定是否构建。
- 协议、状态同步、选择队列和公共 AI 修改应至少做 Debug Any CPU 构建。
- 运行 `WindBot.exe` 需要可访问的 `cards.cdb`；项目输出还依赖随仓库提供的 SQLite 组件以及复制到输出目录的 `Decks`/`Dialogs` 资源。
- `Debug=True` 时，`Game/DuelLogger.cs` 为每个客户端每局保存一份压缩 JSONL 决斗日志，默认位于可执行文件旁的 `Logs/`。`DebugPrintToConsole=False` 只关闭实时摘要，批量对战时注意磁盘占用。
- 决斗日志复盘使用 `python LogViewer/logviewer.py FILE --format llm`，按事件号用 `--format trace --event N` 核对候选、执行器和响应，必要时用 `--cdb PATH` 补充缺失卡名。格式与用法见 [LogViewer 中文说明](LogViewer/README.zh-cn.md)。
- 游戏王随机性大，单局对战的抽卡顺序、先手后手都会显著影响结果。因此少于 100 场对局的统计数据不应直接作为策略调整的依据，只能分析其中的趋势和潜在问题。单方面用相同起手和先后手重测因对方随机起手的手坑干扰往往也无法得到有效结论。

## 代码与协作约定

- 保持与现有代码一致的 C# 风格：4 空格缩进、Allman 大括号、清晰的显式控制流；不要为无关文件做批量格式化。
- 代码文件的目标格式是 UTF-8 和 CRLF，但仓库中的历史文件尚未完全统一。新文件使用 UTF-8、CRLF，建议无 BOM；已有 BOM 不做无关调整。
- 避免引入 .NET Framework 4.8 或当前编译方式不支持的 API/语法。
- 为兼容项目支持的旧版 Mono 构建链，使用 C# 7 及以上语法时遵循以下限制：
  - 已确认可用：对已经声明的变量或其他可赋值位置进行简单解构赋值，包括用 `(left, right) = (right, left);` 交换两个值。此用法不得把元组作为值保存、传递或返回。
  - 已确认不可用：在类型声明、泛型参数、参数或返回值中使用元组类型及命名元组，例如 `Dictionary<(int zone, ClientCard[] cards), int>`；创建并保存元组值、访问命名元组元素，以及使用 `var (left, right) = value;` 等解构声明。
  - 已确认不可用：局部函数，包括普通、表达式体和递归局部函数；应改为类级方法，或在确有必要时使用 C# 6 支持的委托和 lambda。
  - 已确认不可用：`default` 字面量；应写成 `default(T)` 等显式形式。
  - 其他未经旧版 Mono 构建验证、且只是语法糖的 C# 7 及以上语法默认避免使用，例如模式匹配、内联 `out` 变量、弃元和 throw 表达式；优先使用清晰的 C# 6 等价写法。
- Linq可以积极使用，空条件运算符（`?.`）和空合并运算符（`??`）也可以使用。
- 不要提取只在单个函数中调用一次、且没有明显复用价值的小函数。但 GameBehavior 和牌组 Executor 的批量注册除外。
- 注释可以复述超过 30 行的单个函数的整体行为。
- 保留用户已有的未提交和暂存更改。除非用户明确要求，不要暂存、提交、切换分支或改动暂存区。
- 除非用户明确要求，不要新增独立文档文件；必要说明优先更新现有文档。
- 审阅更改时，除列出问题外，还应简述改动内容，评价充分性、必要性、优缺点和明显优化点，并快速搜索项目内是否存在同类问题。

## 本地 AGENTS.md

- 本地可能存在 `AGENTS.local.md` 或 `AGENTS.user.md`，并被 `.gitignore` 或 `.git/info/exclude` 忽略。
- 它们可以包含本地开发者的特殊要求、ygopro 和 ygopro-scripts 的本地路径等。
- 这些文件不会被提交到仓库，但应与此 AGENTS.md 文件同时读取。
