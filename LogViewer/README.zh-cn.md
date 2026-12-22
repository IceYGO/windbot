# LogViewer 使用与决斗日志格式

[English](README.md) | 简体中文

[logviewer.py](logviewer.py) 将一场决斗中一个 WindBot 客户端的记录转换为人类阅读、LLM 复盘或程序分析用的文本。需要 Python 3.8 及以上版本，只使用标准库。阅读日志时无需启动 WindBot，也无需提供 `cards.cdb`。

## 快速开始

在 WindBot 进程启动时设置以下选项。

```ini
Debug=True
DebugPrintToConsole=False
DebugLogSave=All
DebugLogDirectory=Logs
```

| 选项 | 默认值 | 作用 |
|---|---|---|
| `Debug` | `False` | 开启后自动记录所有决斗。HTTP 请求中的 `debug` 参数被忽略 |
| `DebugPrintToConsole` | `True` | 在开启 Debug 时控制实时决斗摘要，不影响文件保存策略 |
| `DebugLogSave` | `All` | 控制对局结束时自动保存哪些日志。`All` 保存全部对局，`Error` 保存有错误或结果未知的对局，`Warning` 还会保存有警告的对局，`None` 关闭自动保存 |
| `DebugLogDirectory` | `Logs` | 可用绝对路径。相对路径从 WindBot 可执行文件所在目录解析 |

服务器模式下可用 `DebugLogSave=Error` 仅自动保存 `complete=false` 的对局。正常败北不会触发自动保存。WindBot 不会自动清理已保存的日志。

即使设置了 `DebugLogSave=None`，也可以按需保存缓存的日志。在服务器上开启 `Debug=True DebugLogCache=True`，并在 `/runbot` 请求中提供 `logid`，即可为该客户端的首局启用缓存。详见[服务器模式](../README.md#server-mode)。

文件名形如 `Logs/20261217/20261217T042329Z-36f2506b2b054184adab5554d81baa50.jsonl.gz`，日期和时间均为 UTC。双方都开启 Debug 时会分别生成文件，各自拥有独立的局号、事件编号和可见信息。

以下命令在仓库根目录运行。将 `duel.jsonl.gz` 替换为实际路径，路径包含空格时加引号。

```console
python LogViewer/logviewer.py duel.jsonl.gz
python LogViewer/logviewer.py duel.jsonl.gz --summary --decks
python LogViewer/logviewer.py duel.jsonl.gz --format llm --turn 3
python LogViewer/logviewer.py duel.jsonl.gz --event 827
python LogViewer/logviewer.py duel.jsonl.gz --warnings
python LogViewer/logviewer.py duel.jsonl.gz --format trace --event 827 --context 6
python LogViewer/logviewer.py duel.jsonl.gz --snapshot 827
python LogViewer/logviewer.py --help
```

Windows PowerShell 5.1 中可用以下命令查看默认 Debug 输出目录下最近保存的对局，并将复盘结果保存为 UTF-8 文本。这里显式指定管道两端的编码，避免中文卡名乱码。

```powershell
$log = Get-ChildItem .\bin\Debug\Logs -Recurse -Filter *.jsonl.gz | Sort-Object LastWriteTime -Descending | Select-Object -First 1
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
python -X utf8 LogViewer/logviewer.py $log.FullName --format llm | Set-Content -Encoding UTF8 review.txt
```

## 可选的卡片数据库

```console
python LogViewer/logviewer.py duel.jsonl.gz --cdb cards.cdb --format llm
```

记录中有卡号但缺少名称时，例如文件缺失局尾，可以使用 `--cdb PATH`。LogViewer 以只读方式打开指定的 SQLite 数据库，按 `texts.id` 查询 `texts.name`。优先使用日志中已有的卡名。查不到时保留卡号，隐藏卡仍显示为未知。数据库无法恢复丢失的事件，也不能推断隐藏卡的卡号。

`human`、`llm` 和 `--snapshot` 使用补充的名称。`--format trace` 保留原始字段，跳过数据库读取。工具不会修改日志或数据库。

## 批量复盘

```console
python LogViewer/logviewer.py bin/Debug/Logs --top 10
python LogViewer/logviewer.py bin/Debug/Logs --format jsonl --cdb cards.cdb
```

输入目录时，工具递归扫描 `.jsonl` 和 `.jsonl.gz` 文件，逐份读取。默认输出以制表符分隔的表格。`--format jsonl` 每行输出一个 JSON 对象。`--top N` 按事件次数降序保留每个分区的前 N 行，省略时显示全部。单局筛选参数和 trace 模式需要指定文件。

| 分区 | 事件计数口径 |
|---|---|
| `executor` | 每个牌组执行器的一份客户端记录计一次 |
| `issue` | 按执行器和代码统计警告、错误与自动补选 |
| `detail` | 将上述问题按可关联的规则和卡号进一步细分 |
| `card` | 按执行器和卡号统计执行器检查返回 true 的次数 |
| `rule` | 按执行器、动作、注册位置或方法、卡号统计检查返回 true 的次数 |

从 `detail` 的 `example` 取得相对文件路径，将 `#` 后的事件号传给 `--event N` 即可回查。预选失配或自动补选时，工具沿 `selectionId` 回查创建预选的请求及规则，再匹配实际接受的执行器检查。被补选的卡未必是问题来源。证据不足时保留空项。一次失配和随后发生的补选是两条独立事件。执行器接受动作不代表效果结算成功。

`events` 统计发生次数，`recordings` 统计至少发生过一次的独立客户端记录数。相同 `duelId` 的副本只计一次，双方各自的日志有不同局号。每行的胜负、平局和不完整记录按客户端视角各计一次。`winPct` 为胜局数除以胜、负、平总数的百分比，排除不完整及结果未知的记录。卡片和规则的胜率只反映触发过该检查的样本，不能据此判断因果。

读取诊断和文件计数输出到标准错误。首尾缺失、编号异常或不可读的文件会跳过。跳过文件或没有可用记录时返回 1。结构完整但 `complete=false` 的记录仍计入 `incomplete`。

## 选择视图和筛选条件

| 参数 | 输出内容 |
|---|---|
| `--format human` | 默认视图。按事件顺序展示回合、场面、操作、连锁、警告和结果，通常隐藏放弃响应和候选细节 |
| `--format llm` | 展示操作候选、决策来源、接受的规则、放弃时返回 false 的规则和关键状态变化。同回合内省略重复快照，完整场面可按编号回查 |
| `--format trace` | 对筛选后的原始事件逐行重新编码为 JSON，保留字段、原始序号和事件顺序。适合检查全部候选、判断记录和响应值 |
| `--summary` | 每个实际回合一行，显示回合开始事件号、回合玩家、双方 LP 变化及操作和诊断计数 |
| `--decks` | 在输出前列出机器人初始的主牌组、额外牌组和副牌组，按卡号合并重复项，显示卡名或卡号及张数 |
| `--turn N` | 仅输出回合 N。`turn` 首次出现前的初始化记录属于回合 0 |
| `--event N` | 定位事件 N，展开关联请求、决策、预选、响应和快照。两种摘要都会显示被拒绝或拦截的检查、空连锁窗口及选卡详情 |
| `--context N` | 配合 `--event` 加入目标前后各 N 个事件，默认 0。计数单位是原始事件，摘要可能将它们合并或省略 |
| `--snapshot N` | 查看事件 N 的请求前快照。其他事件显示严格早于 N 的最近快照。输出说明行和缩进的 JSON，优先于视图和筛选参数 |
| `--warnings` | 查找 `warning`、`error` 和关联请求，尽可能带上预选的创建来源 |
| `--passes` | 查找非空连锁窗口中的放弃，以及 `SelectEffectYn` 的否定回答 |
| `--fallbacks` | 查找默认选择、协议层修正、强制兜底、预选失配和自动补齐 |
| `--unused` | 查找清理时仍有创建记录、但此前未见 `match` 或 `use` 的预选。被取消的操作也可能命中 |

四个分类筛选取并集，再与事件范围及回合条件取交集。回合限制可能隐藏其他回合的关联事件。没有匹配时可以没有输出。要查完整的请求链，建议先筛选，再单独运行 `--format trace --event N`。不要同时指定 `--snapshot` 和其他筛选条件。

摘要中 `#827` 是原始事件序号。在决策来源中，`executor #44` 的 44 是本局执行器注册序号。卡名后的 `@M2` 表示怪兽区索引 2，`/desc=…` 是效果描述，`!` 表示强制候选，`/direct` 表示可直接攻击，`(skipped)` 表示该候选未传给 AI。主阶段、战斗阶段和连锁候选前的数字是从 0 开始的组内协议索引。`Activate[0] 龙之溪谷@S5/desc=996240705` 标明选中的效果。`activation mismatch` 表示执行器接受的候选和响应所指候选的 AI 索引不同。可用 `trace` 核对跳过的候选和提交状态。

### 先定位回合，再检查决策

长对局可先用 `--summary` 找出感兴趣的回合，再用 `--format llm --turn 2` 查看操作。下面这行显示机器人在对方回合提交了 5 个动作，第一条警告可用 `--event 697` 回查。

```text
#625 T2 player=OPP BOT LP 6000→6000 OPP LP 9000→9000 actions=5 passes=2 empty=16 fallbacks=6 warnings=1 errors=0 firstIssue=#697
```

- `actions` 统计机器人提交的召唤、盖放、表示形式变更、攻击和发动，包括强制发动。阶段切换、后续选卡和对方操作不计入。提交不保证结算成功。
- `passes` 统计非空连锁窗口中提交的放弃和效果确认中的否定回答，`empty` 单独统计无候选的连锁响应。`fallbacks` 按符合 `--fallbacks` 条件的请求去重，包含默认选择。同一请求可以同时计入动作和兜底。
- `warnings` 和 `errors` 按事件计数。`firstIssue` 指向本回合第一条警告或错误。最后一回合有局尾记录时显示结果。初始化阶段（回合 0）不单列。

`--summary` 可配合 `--turn`、`--decks` 和 `--cdb`，不能与事件范围、分类筛选同时使用。`--decks` 即使筛选了回合或事件也会列出完整的初始牌组，分享前请检查。两者都只适用于单局文本输出，不能与 `trace` 或 `--snapshot` 同用。

### 读懂决策摘要

两种摘要的首行都显示决斗规则、先手方及主牌组、额外牌组和副牌组的张数。例如 `rule=5 first=BOT main=40 extra=15 side=0` 表示机器人先手。洗牌行会标明动作和区域，如 `BOT shuffles Hand`。生命值按变化前后的顺序显示，如 `OPP Damage 1850 LP 5500→3650`。

- `[C2 activating]` 表示正在建立连锁第 2 环，例如支付代价或选取对象。`[C2 solving]` 表示正在处理第 2 环。`[after C2]` 表示已有两环时收到的响应询问，此时尚未确定是否会建立下一环。
- LLM 视图中，`pass (no_executor_accepted rejected #52 EyeOfTimaeusEffect …)` 表示规则 52 的条件返回了 false。多个候选时，`rejected[aiIndex=1]` 指向 AI 列表中的第 2 项。框架拦截和未执行的检查不算拒绝。具体原因需结合 `executor_trace`、快照或源码判断。`--passes` 也会显示这些详情。
- 请求详情中，`hint=AddToHand(506)` 表示加入手牌。`SelectPlace` 的提示按卡号查名，如 `hint=5318639 (旋风)`。`pos=5(FaceUpAttack|FaceUpDefence)` 表示可以选择表侧攻击或表侧守备，箭头后显示实际选择。无法解码时保留数值。
- `PRESELECT_MISS` 和 `AUTO_FILL` 会沿 `selectionId` 回查预选。例如 `request=#694 origin=#656 rule=#50 EternalSoulEffect … expected=毁灭之黑魔术师@GY2` 表示规则 50 在请求 656 中创建了该偏好，请求 694 消费了它。`expected` 显示创建时的卡片、卡号列表或区域，`filled` 显示实际补选。缺少创建记录或规则时省略对应字段。
- `SelectPlace` 和 `SelectDisfield` 会解码可选及选中区域。例如 `1024(BOT:S2)` 是己方索引 2 的魔法与陷阱区。`Field` 表示场地区，`P0`、`P1` 表示独立灵摆区。`SelectChain` 只展开合并后的时点，如 `timing=2129920(ChainEnd|ToHand)`，保留原始 `hint1` 和 `hint2`。未知位以十六进制显示。`PlayerHint DescAdd` 和 `DescRemove` 标明哪一方增加或移除了效果提示，保留描述编号。
- `--event` 还会显示最终接受其他动作之前失败的检查。`pass (no candidates)` 表示服务器没有提供候选。沿同一预选编号可以双向查看创建、匹配、使用、替换或清理，以及相关请求的快照。直接定位某条预选时，只追踪该事件涉及的编号，避免继续展开其他请求中无关的预选。

## 从超融合弃牌追查预选失配

下面是一次 HeroBeat1103 对 DebrisPlant 的历史对局。编号仅适用于这份记录。判断失配时应沿两个请求追踪同一项预选。

| 事件 | 观察结果 |
|---|---|
| `#814` → `#815` | AI 响应 `SelectChain`，规则 44 创建弃牌偏好，编号为 815 |
| `#823` → `#824` | 新请求 `SelectCard` 引用快照 823。`hint=501` 表示丢弃，候选依次为死者苏生和冥府之使者 格斯 |
| `#825` → `#826` | 从队列取出预选 815。匹配结果为空，通过 `relatedRequestId=814` 找到创建时的请求 |
| `#827` → `#828` | 记录 `PRESELECT_MISS`，选择器用第一张候选补足一张 |
| `#829` → `#832` | 原选择通过合法性校验，提交 `[1,0]`，即选择一张、组内索引 0 |
| `#833` | 服务器报告死者苏生从手牌进入墓地 |

该局的三条原始事件如下。片段省略了其他事件，不能单独作为完整日志输入。

```jsonl
{"seq":826,"type":"preselection","requestId":824,"chainId":10,"solving":0,"data":{"selectionId":815,"stage":"match","result":[],"min":1,"max":1,"retained":false,"relatedRequestId":814,"basis":"selectionId"}}
{"seq":827,"type":"warning","requestId":824,"chainId":10,"solving":0,"summary":"Preselection missed","data":{"code":"PRESELECT_MISS","selectionId":815}}
{"seq":832,"type":"response","requestId":824,"chainId":10,"solving":0,"data":{"value":[1,0],"status":"submitted"}}
```

当 `selection.filled` 中有卡时，两种摘要均会将预选来源显示为 `preselected → auto_fill`，包括部分命中后补齐的情况。单看原始 `decision.source=preselected` 只能得知使用了预选选择器。要判断偏好是否真正命中，还要看 `match.result` 和 `selection.filled`。判断效果最终有没有发生，要继续看服务器后续事件。

## 文件格式

### 封装和公共字段

工具接受未压缩的 UTF-8 `.jsonl` 或 GZip 压缩的 `.jsonl.gz`，按最后一个扩展名 `.gz` 选择解压方式。每个物理行是一个独立 JSON 对象，字符串内的换行经过转义。字段名区分大小写。完整文件以 `duel_start` 开始，以 `duel_end` 结束。

| 顶层字段 | 含义 |
|---|---|
| `seq` | 从 1 递增的局内事件序号，用于排序和引用 |
| `type` | 事件种类，决定 `data` 的结构 |
| `data` | 事件内容，通常为对象。部分诊断信息和执行器调试信息是字符串 |
| `summary` | 可选的显示文本，用 `{card:83764718}` 引用卡号。自动分析优先解析结构化字段 |
| `snapshotId` | 完整快照事件自身的序号。请求通过 **`data.snapshotId`** 引用它 |
| `requestId` | 当前决策请求的 `seq`。一项预选可能在另一个请求中使用 |
| `rule`、`aiIndex` | 当前规则及 AI 候选索引，有上下文时才提供 |
| `chainId`、`solving` | 局内连锁编号和当前正在处理的环节。建连锁时 `solving=0`。环节的具体事件另见 `data.chainIndex` |

以下各表的字段均在 `data` 内，除非特别说明。缺失字段、`null`、空数组和数值 0 应分别处理。

### 局首、局尾与身份

- `duel_start` 包含 `duelId`、`utc`、`instanceId`、程序版本 `version`、机器人名 `bot`、房间座位名称 `players`、座位 `Position`、执行器 `executor`、决斗规则 `rule` 和 `IsFirst`。座位表可能有空项，不能直接用它的下标判断 BOT 和 OPP。
- `main`、`extra`、`side` 为实际载入的己方牌组，每项为整数卡号，重复卡有重复条目。此清单不表示洗牌后的顺序。规则表 `rules[]` 的 `rule` 从 1 开始，另有 `action`、`CardId`、`method`，无条件执行器的方法名可为 `null`。`registration` 保存编译时调用 `AddExecutor` 的文件名和行号。LLM 视图中匿名方法以注册位置显示，需对照相同版本的源码。
- `win` 保存协议原值 `raw`、原因 `reason` 和本机视角的 `result`。可能为 `Win`、`Lose`、`Draw`、`Unknown`。原值 2 代表平局。
- `duel_end` 的 `reason` 表示记录结束方式，如 `duel_end`、`disconnect`、`next_duel`。另有 `Turn`、`result`、错误数 `errors` 和 `complete`。已知结果且无错误时 `complete=true`，仍可能存在警告。统计胜率时单独处理未知结果和异常局。

### 卡片和区域

局尾 `duel_end.data.cardNames` 按卡号汇总名称，例如 `{ "83764718": "死者苏生" }`。键为十进制字符串。己方牌组、已知卡片对象和摘要中引用的卡号共用这张表，每个可查到名称的卡号只保存一次。宣言卡名的完整候选列表不会自动扩充此表。

即使只筛选前几个回合，LogViewer 也会读取局尾。`human` 和 `llm` 展开卡名，`--snapshot` 给已知卡片补充 `name`。`trace` 保留编号和占位符，筛选后的片段可能不含局尾。局尾缺失时仍可显示已知卡号，也可指定卡片数据库补充卡名。

局内卡片对象示例

```json
{"player":0,"zone":"Hand","slot":0,"pos":10,"cardRef":40,"id":83764718}
```

- `player` 为本地化的控制者，0 表示 BOT，1 表示 OPP。`slot` 通常从 0 开始，临时构造的素材对象可以为 -1。卡片移动后槽位可能改变。
- `id` 是卡片密码。离线展示按名称、卡号、`?` 的顺序回退。同名或同卡号的多个实例使用 `cardRef` 区分。局内引用不能跨文件比较。
- 未知卡可以只有位置字段。洗牌、盖卡打乱、Tag 换人等操作会使身份关联失效。禁止用后续公开信息反填先前未知的卡。复盘 AI 决策时应只使用该视角在当时可知的信息。

| 区域 | `zone` | 摘要 | 协议位值 |
|---|---|---|---|
| 牌组 | `Deck` | D | 1 |
| 手牌 | `Hand` | H | 2 |
| 怪兽区 | `MonsterZone` | M | 4 |
| 魔陷区 | `SpellZone` | S | 8 |
| 墓地 | `Grave` | GY | 16 |
| 除外 | `Removed` | B | 32 |
| 额外牌组 | `Extra` | EX | 64 |
| 叠放素材 | `Overlay` | Overlay | 128，可与宿主区域组合 |

`pos` 是位标志。1、2、4、8 分别为表侧攻击、里侧攻击、表侧守备、里侧守备。5 和 10 可分别表示表侧和里侧。移动消息涉及叠放素材时，位置字节是从 0 开始的素材索引。`电子龙·无限@M2/xyz[0]` 表示宿主位于怪兽区 2 号位，这是其第 0 号素材。叠放标志与宿主区域组合后，132 表示怪兽区，192 表示额外牌组。无法确定宿主或序号时显示 `?`。完整枚举见 [CardLocation.cs](../YGOSharp.OCGWrapper.Enums/CardLocation.cs) 和 [CardPosition.cs](../YGOSharp.OCGWrapper.Enums/CardPosition.cs)。

### 场面和协议事件

`snapshot` 保存 `Turn`、`player`、`phase`、`fields[0..1]`、`chain`、`SolvingChainIndex`、`NegatedChainIndexList`、`ChainTargets`、`SummoningCards` 和 `LastSummonedCards`。初始化时回合为 0，回合玩家可为 -1。新回合开始至收到首个阶段消息之间，快照阶段为 `TurnStart`。请求前在解析和必要状态更新完成后采样，与上一份快照相同时复用原编号。

每方的 `fields` 包含 `lp`、`deck` 数量、`DeckTrackingActive`、`hand`、`extraCount`、已知的 `extra`、`grave`、`removed`、`BattlingMonster`、`UnderAttack`、`HintDescriptions`。非空场上位置列在 `field[]` 中，使用 `card.zone` 和 `card.slot` 定位。每项还包括可见的 `stats`、素材卡号 `Overlays`、装备对象 `EquipTarget`、`TargetCards` 和 `OwnTargets`。攻守和无效状态可以在没有移动事件的情况下更新。

| 事件 | 主要字段及解释 |
|---|---|
| `turn`、`phase` | `Turn`、`Player` 和阶段名 `phase` |
| `draw`、`reveal` | 玩家、抽卡数 `count`、可见抽卡对象 `drawn` 或公开的 `card` |
| `move` | `cardId`、`card`、`reason`，以及带 `previous` / `current` 前缀的 `Controler`、`Location`、`Sequence`、`Position`。保留源码的单 l 拼写 |
| `swap`、`shuffle`、`position` | 交换的 `card1`、`card2`，打乱的区域或类型，变更前后表示形式 `pp`、`cp` |
| `summon` | `kind` 区分召唤尝试和成功。尝试记录 `card`、`code`，成功记录 `cards` |
| `attack`、`battle` | 宣言记录 `attackcard` 和 `defendcard`，攻击无效记录 `disabled`。战斗双方分别记录 `attacker`、位置、攻守和 `flag`，直接攻击的空防守方区域为 0 |
| `lp` | `kind` 区分 `Damage`、`PayLpCost`、`Recover`、`Update`，记录 `before`、`final` 和可用的 `amount` |
| `hint` | `type`、`player`、`data` 或 `player`、`hintType`、`description` |
| `chain` | `stage` 为 `build`、`target`、`solving`、`negated`、`disabled`、`solved` 或 `end`。建链时 `cc` 为发动者，`desc` 为效果描述。发动无效和效果无效分别记录。`build` 的 `chainIndex` 来自服务器。若与客户端预期不同，`CHAIN_INDEX_MISMATCH` 警告会给出 `expectedChainIndex` |

### 请求、判断与响应

按顶层 `requestId` 归组，依次检查以下记录。

1. `request.kind` 对应服务器请求类型，`snapshotId` 指向决策前场面。`input` 存放本类请求参数，`candidates` 存放显式分组候选。有些请求只通过 `input` 提供选项。
2. `candidates[]` 的 `group` 和 `index` 共同定位协议候选，索引从 0 开始。`aiIndex` 指向实际传给 AI 的列表，跳过的项可只有 `skipped` 原因。检查 `raw` 对照卡片位置、描述、强制标志等原始信息。
3. `decision` 记录 `value`、`source` 和按执行顺序排列的 `checks`。每项可含 `rule`、`card`、`desc`、`aiIndex`、`result`、`unconditional` 或 `blocked`。没有执行的规则不能计作拒绝。投降可单独记录为 `action=surrender`。
4. `response` 记录最终 `value` 和 `status`。整数按请求种类解释，字节响应存为整数数组。主阶段和战斗阶段指令的低 16 位是动作，高 16 位是索引。普通选卡的首字节是数量，此后为协议候选索引。其他数组按对应协议解码。

| 请求 | 需要关注的字段 |
|---|---|
| `SelectIdleCmd`、`SelectBattleCmd` | 动作组、可切换阶段、`canShuffle`、直接攻击标志 `diratt`。动作编码见 [MainPhaseAction.cs](../Game/MainPhaseAction.cs) 和 [BattlePhaseAction.cs](../Game/BattlePhaseAction.cs) |
| `SelectChain` | `hint1`、`hint2`、按位或后的 `timing`、每项的 `forced`、`rawDesc` 和 `desc`。原值 221 转为 0，响应 -1 表示不连锁 |
| `SelectEffectYn`、`SelectYesNo`、`SelectOption` | 效果确认中描述 0 或 221 转为 -1，表示未知。是非回答使用 1 或 0。选项响应为 `options` 的索引 |
| `SelectCard`、`SelectTribute`、`SelectUnselect` | `hint`、数量限制、取消条件和候选映射。逐次勾选时区分 `finishable`、`cancelable`、`AIEndSelect` 和已选组，显示数量不等于单次回答数量。响应 `[0]` 显示为 `[]`。响应 `-1` 在 `SelectUnselect` 且 `finishable=true` 时显示为 `finish`，其余选卡情况显示为 `cancel`。同时允许结束和取消时，协议无法区分意图 |
| `SelectSum`、`SelectCounter` | 必选和可选素材、`sumval`、`exactEqual`、数值参数，或指示物种类、总量和各卡可用数量 |
| `SelectPlace`、`SelectDisfield`、`SelectPosition` | 原始区域掩码 `rawField`、可选区域掩码 `field`、数量，或卡号与表示形式掩码 `pos` |
| `AnnounceCard`、`AnnounceNumber`、`AnnounceAttrib`、`AnnounceRace` | 宣言卡名时服务器给出 `opcodes`，本地数据库生成 `avail`。摘要只列条件、总数和最终卡号。数字宣言返回索引，属性和种族使用掩码 |

排序和多区域选择中，`callback` 表示采用回调结果，`default` 表示回调未指定选择。区域掩码被修正或重新选择时来源为 `fallback`。`INVALID_SELECTION` 警告保留原始掩码 `selected` 和过滤结果 `masked`。数值素材选择每次返回非空引用且校验失败时均立即记录警告，包含原始选择和回调名称或预选编号。最终来源以 `decision.source` 为准。

`source` 常见值包括 `executor`、`callback`、`preselected`、`default`、`default_attack`（默认直接攻击）、`default_phase`（默认切换阶段）、`fallback`、`forced`、`forced_fallback`、`empty`、`no_matching_rule`、`no_executor_accepted`。单个强制候选可直接响应，检查列表为空是正常情况。

`executor_trace` 是执行器调用 `DuelLogger.Trace()` 主动记录的调试信息。LLM 视图显示这些消息，默认人类视图将其隐藏。消息可以包含决策理由、策略状态或中间计算结果。判断某条规则为何接受或拒绝操作时，应区分明确说明的理由和仅供参考的状态。

`submitted` 表示本地发送调用已返回，`failed` 表示调用抛出异常。异步传输仍可能失败。只有后续协议事件能确认实际结果。跨请求关联使用 `relatedRequestId` 和 `basis`，不要仅凭时间接近或卡名相同建立因果关系。

### 预选、警告与错误

- `preselection.stage=create` 创建偏好，`selectionId` 取创建事件序号。普通选卡在 `preference` 中保存队列位置、选择类型、卡号、对象或区域等。其他预选可以直接用 `kind` 和 `value`。非零 `replaced` 指向被覆盖的预选。
- `pop` 表示出队，`match` 保存补齐和截断前的 `result`、数量限制和是否保留 `retained`。素材选择器可以重复匹配。`use` 表示使用其他类型的预选，`clear` 记录清理时的剩余项。多区域请求丢弃单区域预选时记录 `stage=discard`、`reason=multi_zone`。`--fallbacks` 可查到这次丢弃，`--unused` 不会重复统计。同一连接连续决斗时，上一局未消费的预选在上一局日志中清理，新局重新编号。
- `selection` 可记录 `filled`、`truncated`、原始选择 `stage=original` 和校验后选择 `stage=validated`。后者的 `originalValid` 表示修正前是否合法。不同请求不一定经过全部步骤。
- `PRESELECT_MISS` 表示有最低数量要求且偏好未命中，`AUTO_FILL` 表示补齐，`INVALID_SELECTION` 表示非法选择，`ACTIVATION_LIMIT` 表示框架拦截。补齐和未消费都需要结合候选及后续事件判断。
- `error` 中的 `RETRY` 尽可能通过 `responseSeq` 和 `relatedRequestId` 指向上一次提交。发生断线、异常或日志写入失败时还应查看程序错误输出。

## 完整性与分享

启用自动保存或为本局请求缓存时，记录器会逐条压缩事件。压缩缓冲区达到 `DebugLogSpillThresholdMiB` 指定的阈值（默认 2 MiB）时，记录器会将缓冲数据写入临时文件。对局结束时，符合自动保存策略的日志会生成最终文件。其余日志若进入缓存，会保留在内存或临时文件中，供后续按需保存，否则会被丢弃。强制终止进程可能丢失内存记录或留下 `.tmp` 文件。工具一次读取整局，不跟踪实时追加。

普通对局通常到结束时才写盘。在一次 LV4 对 LV5 随机卡组的 1,000 局测试中，双方共生成 2,000 份日志。单个机器人视角的压缩日志大小中位数约为 92 KiB，最大约为 565 KiB，均低于 2 MiB。特别长的对局仍可能触发分批写盘，日志文件大小可以超过 2 MiB。

工具将复盘写到标准输出，将读取诊断写到标准错误。正常返回 0。检测到截断、序号缺口、首尾缺失等问题时，尽量展示已解析的内容并返回 1。参数错误、卡片数据库无法读取、指定事件不存在或请求前快照不可用时返回 2。退出码描述工具执行情况，判断对局记录是否完整还需检查 `duel_end.data.complete`。

日志含玩家名、己方实际牌组、手牌、选择偏好及可能的异常详情。分享前检查内容。即使只导出某个回合或事件，关联记录和快照也可能包含这些信息。

实现入口见 [记录器](../Game/DuelLogger.cs)、[协议事件](../Game/GameBehavior.cs)、[AI 决策](../Game/GameAI.cs) 和 [选择器](../Game/AI/CardSelector.cs)。
