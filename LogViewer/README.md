# LogViewer

English | [简体中文](README.zh-cn.md)

[logviewer.py](logviewer.py) turns one WindBot client's recording of a duel into a chronological review, a compact view for LLM analysis, or a stream of JSON events. It requires Python 3.8 or newer and uses only the standard library. You can review a file offline without WindBot or `cards.cdb`.

## Quick start

Set these options when starting WindBot.

```ini
Debug=True
DebugPrintToConsole=False
DebugLogSave=All
DebugLogDirectory=Logs
```

| Option | Default | Effect |
|---|---|---|
| `Debug` | `False` | Record every duel in this process. HTTP requests cannot override this setting with `debug`. |
| `DebugPrintToConsole` | `True` | Print live duel summaries independently of the file policy. |
| `DebugLogSave` | `All` | Controls automatic saving at duel end. `All` saves every duel. `Error` saves duels with errors or unknown results. `Warning` also saves duels with warnings. `None` disables automatic saving. |
| `DebugLogDirectory` | `Logs` | Accept an absolute path or resolve a relative path from the directory containing the executable. |

On a busy server, use `DebugLogSave=Error` to limit automatic saving to duels with `complete=false`. A normal loss alone does not trigger automatic saving. WindBot does not delete saved recordings automatically.

You can save cached logs on demand even with `DebugLogSave=None`. Enable `Debug=True DebugLogCache=True` on the server and pass `logid` to `/runbot` to cache the bot's first duel. See [Server mode](../README.md#server-mode).

A typical path is `Logs/20261217/20261217T042329Z-36f2506b2b054184adab5554d81baa50.jsonl.gz`. Both the date and time use UTC. If both bots record the duel, each file has its own duel ID, event numbers and perspective.

Run these commands from the repository root. Replace `duel.jsonl.gz` with your file path and quote paths containing spaces.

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

In Windows PowerShell 5.1, these commands find the latest recording in the default Debug output directory and save a UTF-8 review. Setting the encoding on both sides of the pipe preserves non-ASCII names.

```powershell
$log = Get-ChildItem .\bin\Debug\Logs -Recurse -Filter *.jsonl.gz | Sort-Object LastWriteTime -Descending | Select-Object -First 1
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
python -X utf8 LogViewer/logviewer.py $log.FullName --format llm | Set-Content -Encoding UTF8 review.txt
```

## Optional card database

```console
python LogViewer/logviewer.py duel.jsonl.gz --cdb cards.cdb --format llm
```

Use `--cdb PATH` when a card ID has no recorded name, including when the final event is missing. LogViewer opens the supplied SQLite database read-only and looks up `texts.id` and `texts.name`. Recorded names take priority. Unmatched IDs remain numeric and hidden cards stay unknown. The database cannot restore missing events or determine which ID a hidden card had.

The human and LLM views and `--snapshot` use these names. `--format trace` preserves the raw fields and skips the database. Neither input file is modified.

## Reviewing a directory

```console
python LogViewer/logviewer.py bin/Debug/Logs --top 10
python LogViewer/logviewer.py bin/Debug/Logs --format jsonl --cdb cards.cdb
```

A directory input scans `.jsonl` and `.jsonl.gz` files recursively, one recording at a time. The default output is a tab-separated table. Use `--format jsonl` for one JSON object per row. `--top N` keeps the N most frequent rows in each section, sorted by event count. Omit it to see all rows. Single-recording filters and trace mode require a file.

| Section | What counts as an event |
|---|---|
| `executor` | One recording for the deck executor |
| `issue` | A warning, error or automatic fill grouped by executor and code |
| `detail` | The same issue broken down by linked rule and card ID where available |
| `card` | A successful executor check involving the card, grouped by executor and ID |
| `rule` | A successful check grouped by executor, action, registration or method and card ID |

Use `detail.example` to open a relative file and look up the event after `#` with `--event N`. For a missed preference or automatic fill, the viewer follows `selectionId` back to the rule and request that created it, then looks for an accepted check. A card that was automatically selected need not be the cause. Missing evidence leaves the attribution blank. A miss and the subsequent fill are separate events. Accepted checks do not prove successful resolution.

`events` counts occurrences. `recordings` counts distinct client perspectives containing at least one occurrence. Copies with the same `duelId` count once. Opposite clients have separate IDs. Each row counts wins, losses, draws and incomplete recordings once per perspective. `winPct` is wins divided by wins plus losses plus draws as a percentage. Incomplete or unknown results are excluded. Card and rule rates describe the subset of recordings containing those checks and cannot establish causality.

Diagnostics and file counts go to stderr. Missing boundaries, broken numbering and unreadable files are skipped. The command returns 1 if any file was skipped or no recordings were usable. A valid file with `complete=false` still contributes to `incomplete`.

## Views and filters

| Option | Output |
|---|---|
| `--format human` | Default chronological view of turns, boards, actions, chains, warnings and results. Usually omits passes and candidate details. |
| `--format llm` | Candidates, decision sources, accepted rules, checks that returned false on a pass, and state changes. Repeated snapshots within a turn become deltas. |
| `--format trace` | Re-encoded JSONL events in original order with original fields and sequence numbers. Use this to inspect full candidate lists, checks and responses. |
| `--summary` | One line per played turn with the starting event number, active player, LP changes, actions and diagnostics. |
| `--decks` | Prepend the bot's initial main, extra and side decks. Copies are grouped by card ID and shown with their name or ID and count. |
| `--turn N` | Only turn N. Events before the first `turn` belong to turn 0. |
| `--event N` | Event N and linked requests, decisions, preferences, responses and snapshots. Both text views show rejected and blocked checks, empty chain windows and selection details. |
| `--context N` | With `--event`, include N raw events on either side. Defaults to 0. A view may combine or omit events. |
| `--snapshot N` | Print a heading and indented JSON for the state before the associated request. Otherwise use the latest snapshot strictly before N. Takes precedence over views and filters. |
| `--warnings` | Warnings, errors, related requests and available preference origins. |
| `--passes` | Passes in nonempty chain windows and negative `SelectEffectYn` answers. |
| `--fallbacks` | Default decisions, protocol corrections, forced fallbacks, missed preferences and automatic fills. |
| `--unused` | Preferences cleared without a recorded `match` or `use`. Cancelled actions can also appear here. |

The four category filters form a union. Event and turn filters narrow that union and can hide links across turns. Empty output can mean no matches. To follow a request, find its number and run `--format trace --event N` without the other filters. Use `--snapshot` separately.

`#827` identifies a raw event. In a decision source, `executor #44` identifies a registered rule. A card suffix such as `@M2` means monster zone slot 2. `/desc=…` gives the effect description, `!` marks a mandatory candidate, `/direct` allows a direct attack and `(skipped)` marks a candidate withheld from the AI. In main, battle and chain prompts, the number before a candidate is its zero-based protocol index within the group. `Activate[0] Dragon Ravine@S5/desc=996240705` identifies the chosen effect. An `activation mismatch` flags different AI indexes for the accepted candidate and the candidate named by the response. Check `trace` for skipped entries and response status.

### Finding a turn to investigate

For long duels, start with `--summary`, then inspect a turn with `--format llm --turn 2`. In this example the bot submitted five actions during the opponent's turn. Use `--event 697` to investigate the first warning.

```text
#625 T2 player=OPP BOT LP 6000→6000 OPP LP 9000→9000 actions=5 passes=2 empty=16 fallbacks=6 warnings=1 errors=0 firstIssue=#697
```

- `actions` counts summons, sets, position changes, attacks and activations submitted by the bot, including forced activations. It excludes phase changes, follow-up selections and opponent actions. Submission does not guarantee resolution.
- `passes` counts submitted passes in nonempty chain windows and negative effect confirmations. `empty` counts responses to chain windows with no candidates. `fallbacks` counts distinct requests matching `--fallbacks`, including default choices. One request can count as both an action and a fallback.
- `warnings` and `errors` count events. `firstIssue` points to the first warning or error that turn. The last turn includes the result when a closing event is available. Initialization (turn 0) has no separate row.

Use `--summary` with `--turn`, `--decks` or `--cdb`. Event ranges and category filters are incompatible with whole-turn summaries. Even with turn or event filters, `--decks` reveals the full starting lists, so check them before sharing. Both options require a single recording and text output. Neither works with `trace` or `--snapshot`.

### Reading a decision summary

Both summaries open with the duel rule, the side going first, and the main, extra and side deck sizes. For example, `rule=5 first=BOT main=40 extra=15 side=0` shows that the bot went first. Shuffle events identify the action and zone, as in `BOT shuffles Hand`. LP changes show the previous and final values, as in `OPP Damage 1850 LP 5500→3650`.

- `[C2 activating]` marks the construction of chain link 2, including costs and targeting. `[C2 solving]` marks its resolution. `[after C2]` marks a response prompt with two links already on the chain. The next link may never be created.
- In the LLM view, `pass (no_executor_accepted rejected #52 EyeOfTimaeusEffect …)` means rule 52 returned false. With multiple candidates, `rejected[aiIndex=1]` identifies the second entry in the AI list. Blocked and unevaluated checks do not count as rejections. Look at `executor_trace`, the snapshot or the source code to understand why. The `--passes` filter also shows these details.
- In detailed requests, `hint=AddToHand(506)` identifies a selection to add to the hand. `SelectPlace` looks up its hint as a card ID, as in `hint=5318639 (旋风)`. A mask of `pos=5(FaceUpAttack|FaceUpDefence)` offers either face-up position. The chosen position follows the arrow. Unknown values remain numeric.
- `PRESELECT_MISS` and `AUTO_FILL` follow `selectionId` back to the preference. For example, `request=#694 origin=#656 rule=#50 EternalSoulEffect … expected=毁灭之黑魔术师@GY2` means rule 50 created the preference during request 656 and request 694 consumed it. `expected` shows the original cards, IDs or zone. `filled` shows the cards added automatically. Missing origins or rules are omitted.
- `SelectPlace` and `SelectDisfield` decode both available and chosen zones. For example, `1024(BOT:S2)` is the bot's spell/trap slot 2. `Field` identifies the field zone and `P0` and `P1` identify separate pendulum zones. `SelectChain` expands the combined timing mask, for example `timing=2129920(ChainEnd|ToHand)`, and keeps the raw `hint1` and `hint2`. Unknown bits appear in hexadecimal. `PlayerHint DescAdd` and `DescRemove` identify the affected player and retain the description number.
- `--event` also shows failed checks before another action was accepted. `pass (no candidates)` means the server offered no choices. Follow a preference ID in either direction to see creation, matching, use, replacement or cleanup and the associated request snapshots. Selecting a preference event follows only the IDs it references to avoid expanding unrelated preferences in linked requests.

## Following a missed discard preference for Super Polymerization

This HeroBeat1103 versus DebrisPlant recording illustrates how to track one preference across two requests. The numbers apply only to this recording.

| Events | What happened |
|---|---|
| `#814` → `#815` | During `SelectChain`, rule 44 created discard preference 815. |
| `#823` → `#824` | `SelectCard` referenced snapshot 823. The discard prompt (`hint=501`) offered Monster Reborn and Gorz the Emissary of Darkness, in that order. |
| `#825` → `#826` | The selector popped preference 815 and found no match. `relatedRequestId=814` links to the original request. |
| `#827` → `#828` | After `PRESELECT_MISS`, the selector filled the required slot with the first candidate. |
| `#829` → `#832` | Validation accepted the selection. The submitted bytes `[1,0]` mean one card at index 0. |
| `#833` | The server reported Monster Reborn moving from hand to graveyard. |

These three events are an excerpt and cannot be read as a complete file.

```jsonl
{"seq":826,"type":"preselection","requestId":824,"chainId":10,"solving":0,"data":{"selectionId":815,"stage":"match","result":[],"min":1,"max":1,"retained":false,"relatedRequestId":814,"basis":"selectionId"}}
{"seq":827,"type":"warning","requestId":824,"chainId":10,"solving":0,"summary":"Preselection missed","data":{"code":"PRESELECT_MISS","selectionId":815}}
{"seq":832,"type":"response","requestId":824,"chainId":10,"solving":0,"data":{"value":[1,0],"status":"submitted"}}
```

When `selection.filled` contains cards, both summaries show `preselected → auto_fill` for a preselected decision, including partial fills. The raw `decision.source=preselected` shows that a selector ran. Check `match.result` and `selection.filled` to see whether the preference matched. Check later server events to establish what resolved.

## File format

### Container and common fields

The viewer accepts UTF-8 `.jsonl` and gzip-compressed `.jsonl.gz`. The final `.gz` suffix selects decompression. Each physical line contains one JSON object with embedded newlines escaped. Field names are case-sensitive. A complete file starts with `duel_start` and ends with `duel_end`.

| Top-level field | Meaning |
|---|---|
| `seq` | Consecutive event number starting at 1, used for ordering and references. |
| `type` | Event kind determining the shape of `data`. |
| `data` | Usually an object. Diagnostics and executor traces may be strings. |
| `summary` | Optional display text with card references such as `{card:83764718}`. Prefer structured fields for analysis. |
| `snapshotId` | A snapshot's own sequence number. Requests reference it through **`data.snapshotId`**. |
| `requestId` | Sequence number of the active decision request. A preference can be used in a different request. |
| `rule`, `aiIndex` | Current rule and AI candidate index, when available. |
| `chainId`, `solving` | Chain identifier and currently resolving link. During construction `solving=0`. See `data.chainIndex` for the link involved in an event. |

The following sections describe fields inside `data` unless specified otherwise. Distinguish absent fields, `null`, empty arrays and zero.

### Start, result and identity

- `duel_start` includes `duelId`, `utc`, `instanceId`, program `version`, `bot`, seat names `players`, seat `Position`, `executor`, duel `rule` and `IsFirst`. Seat entries may be empty. Seat indexes do not directly identify BOT and OPP.
- `main`, `extra` and `side` are arrays of integer card IDs from the loaded deck. Duplicate copies repeat. The order does not describe the shuffled deck. Each entry in `rules[]` has a one-based `rule`, `action`, `CardId` and `method`. Unconditional rules can have a null method. `registration` gives the source filename and line of the `AddExecutor` call at build time. The LLM view uses this location for anonymous methods. Check against the matching source revision.
- `win` records the protocol value `raw`, `reason` and local `result` (`Win`, `Lose`, `Draw` or `Unknown`). Raw value 2 means a draw.
- `duel_end` records the closing `reason` (such as `duel_end`, `disconnect` or `next_duel`), `Turn`, `result`, `errors`, `complete` and `cardNames`. A known result with zero errors sets `complete=true`. Warnings may still exist. Separate unknown and failed runs in win-rate calculations.

### Cards and zones

`duel_end.data.cardNames` maps decimal strings to database names, for example `{"83764718":"死者苏生"}`. Each available name is stored once per ID across deck lists, known card objects and summary references. The full list of possible card declarations does not populate this table.

Even when filtering an early turn, LogViewer reads the final event. The human and LLM views expand references. `--snapshot` adds `name` to recognized cards. Trace retains IDs and placeholders, so a filtered excerpt may lack the dictionary. If the final event is missing, the viewer can still use known IDs and an optional card database.

A card object in an event looks like this.

```json
{"player":0,"zone":"Hand","slot":0,"pos":10,"cardRef":40,"id":83764718}
```

- `player` is the local controller, 0 for BOT and 1 for OPP. `slot` is usually zero-based and can be -1 for a temporary material. Moving a card can change its slot.
- `id` is the card code. Display falls back from name to ID to `?`. `cardRef` distinguishes observed instances of the same card within one file.
- Unknown cards can contain only location fields. Shuffles, rearranging face-down cards and tag changes can invalidate identity links. Never backfill hidden cards from later reveals. Evaluate decisions using only information available to that client at the time.

| Zone | `zone` | Label | Mask |
|---|---|---|---|
| Deck | `Deck` | D | 1 |
| Hand | `Hand` | H | 2 |
| Monster | `MonsterZone` | M | 4 |
| Spell/trap | `SpellZone` | S | 8 |
| Graveyard | `Grave` | GY | 16 |
| Banished | `Removed` | B | 32 |
| Extra deck | `Extra` | EX | 64 |
| Material | `Overlay` | Overlay | 128, combinable with a host zone |

`pos` uses 1 for face-up attack, 2 for face-down attack, 4 for face-up defense and 8 for face-down defense. Masks 5 and 10 represent face-up and face-down respectively. For materials, the move position byte is the zero-based material index. In `Cyber Dragon Infinity@M2/xyz[0]`, slot 2 holds the host and 0 identifies the material. The overlay bit combines with the host zone, so 132 means the monster zone and 192 the extra deck. Missing host or index information appears as `?`. See [CardLocation.cs](../YGOSharp.OCGWrapper.Enums/CardLocation.cs) and [CardPosition.cs](../YGOSharp.OCGWrapper.Enums/CardPosition.cs).

### State and protocol events

`snapshot` contains `Turn`, `player`, `phase`, `fields[0..1]`, `chain`, `SolvingChainIndex`, `NegatedChainIndexList`, `ChainTargets`, `SummoningCards` and `LastSummonedCards`. During initialization the turn is 0 and the player can be -1. From a new turn until its first phase message, snapshots use `TurnStart`. The recorder samples after parsing and state updates, before requesting a decision. Identical consecutive states reuse a snapshot ID.

Each side has `lp`, a `deck` count, `DeckTrackingActive`, `hand`, `extraCount`, known `extra`, `grave`, `removed`, `BattlingMonster`, `UnderAttack` and `HintDescriptions`. Occupied slots appear in `field[]`. Locate each by `card.zone` and `card.slot`. Entries include visible `stats`, material IDs in `Overlays`, `EquipTarget`, `TargetCards` and `OwnTargets`. Stats and disabled status can change without a move.

| Event | Key fields |
|---|---|
| `turn`, `phase` | `Turn`, `Player` and phase name `phase`. |
| `draw`, `reveal` | Player, `count`, visible `drawn` cards or revealed `card`. |
| `move` | `cardId`, `card`, `reason` and the prefixes `previous` and `current` on `Controler`, `Location`, `Sequence` and `Position`. The single l in `Controler` is intentional here. |
| `swap`, `shuffle`, `position` | `card1` and `card2`, shuffled zone or kind, previous and current positions `pp` and `cp`. |
| `summon` | `kind` distinguishes attempts (`card`, `code`) from successful summons (`cards`). |
| `attack`, `battle` | `attackcard` and `defendcard` at declaration, `disabled` on cancellation. Battle events record `attacker`, location, stats and `flag` per side. A direct attack has defender zone 0. |
| `lp` | `kind` distinguishes `Damage`, `PayLpCost`, `Recover` and `Update`. Includes `before`, `final` and sometimes `amount`. |
| `hint` | `type`, `player`, `data` or `player`, `hintType`, `description`. |
| `chain` | `stage` is `build`, `target`, `solving`, `negated`, `disabled`, `solved` or `end`. During construction `cc` identifies the activator and `desc` the effect. Activation and effect negation are separate. At `build`, `chainIndex` comes from the server. A `CHAIN_INDEX_MISMATCH` warning includes the client's `expectedChainIndex`. |

### Requests, decisions and responses

Group by top-level `requestId` and follow the events in order.

1. `request.kind` identifies the server prompt. `snapshotId` points to the preceding state. `input` holds prompt parameters and `candidates` contains explicitly grouped choices. Some prompts list options only in `input`.
2. In `candidates[]`, `group` and zero-based `index` locate the protocol entry. `aiIndex` refers to the list passed to the AI. A skipped entry can have a `skipped` reason instead. Inspect `raw` for position, description and forced flags.
3. `decision` contains `value`, `source` and ordered `checks`. Checks may include `rule`, `card`, `desc`, `aiIndex`, `result`, `unconditional` or `blocked`. An untested rule does not count as a rejection. Surrender can appear separately as `action=surrender`.
4. `response` records the final `value` and `status`. Interpret integers by prompt type. Byte responses are integer arrays. Main and battle commands encode the action in the low 16 bits and the index in the high 16 bits. Ordinary card selections start with the count followed by protocol indexes. Other arrays use their own protocol layouts.

| Request | Fields to inspect |
|---|---|
| `SelectIdleCmd`, `SelectBattleCmd` | Action groups, phase transitions, `canShuffle` and `diratt`. See [MainPhaseAction.cs](../Game/MainPhaseAction.cs) and [BattlePhaseAction.cs](../Game/BattlePhaseAction.cs). |
| `SelectChain` | `hint1`, `hint2`, combined `timing`, `forced`, `rawDesc` and `desc`. Raw 221 maps to 0. A response of -1 passes. |
| `SelectEffectYn`, `SelectYesNo`, `SelectOption` | Effect descriptions 0 and 221 map to -1 (unknown). Yes and no use 1 and 0. Option responses index `options`. |
| `SelectCard`, `SelectTribute`, `SelectUnselect` | `hint`, count limits, cancellation and candidate mapping. For incremental choices distinguish `finishable`, `cancelable`, `AIEndSelect` and already selected cards. A response of `[0]` displays as `[]`. A response of `-1` displays as `finish` for `SelectUnselect` with `finishable=true`, otherwise as `cancel`. When both are allowed the protocol cannot distinguish intent. |
| `SelectSum`, `SelectCounter` | Mandatory and optional materials, `sumval`, `exactEqual`, numeric parameters or counter type, total and per-card availability. |
| `SelectPlace`, `SelectDisfield`, `SelectPosition` | Original `rawField`, available `field`, count or card code and `pos` mask. |
| `AnnounceCard`, `AnnounceNumber`, `AnnounceAttrib`, `AnnounceRace` | Server `opcodes` produce local `avail` candidates. Summaries show conditions, count and chosen code. Numbers use indexes, attributes and races use masks. |

For sorting and multi-zone requests, `callback` indicates an accepted callback result and `default` indicates no preference. A corrected or replaced zone mask uses `fallback`. The `INVALID_SELECTION` warning preserves the original `selected` mask and its `masked` intersection with available zones. Each invalid non-null sum selection generates a warning immediately with the original selection and callback name or preference ID. Read `decision.source` for the final source.

Common `source` values include `executor`, `callback`, `preselected`, `default`, `default_attack` (direct attack), `default_phase` (phase change), `fallback`, `forced`, `forced_fallback`, `empty`, `no_matching_rule` and `no_executor_accepted`. A single mandatory candidate can bypass checks.

`executor_trace` contains debug messages written by an executor through `DuelLogger.Trace()`. The LLM view shows these messages and the human view hides them. A message may explain a decision, describe strategy state or report an intermediate result. Treat only an explicit explanation as evidence of why a rule accepted or rejected an action.

`submitted` means the local send call returned. `failed` means it threw. Asynchronous delivery can still fail. Look for subsequent protocol events to confirm the outcome. Follow `relatedRequestId` and `basis` across requests. Timing and matching names alone cannot establish causality.

### Preferences, warnings and errors

- `preselection.stage=create` assigns the creation event number as `selectionId`. A card `preference` can store queue position, selection type, IDs, objects or zones. Other preferences use `kind` and `value`. A nonzero `replaced` points to the overwritten preference.
- `pop` removes a queued entry. `match` records the `result` before filling or trimming, count limits and `retained`. Material selectors can match repeatedly. `use` consumes other preferences. `clear` lists remaining entries. A multi-zone request drops a pending single-zone preference with `stage=discard` and `reason=multi_zone`. This appears under `--fallbacks` and does not count as `--unused`. At a duel boundary, pending preferences are cleared in the outgoing recording before sequence numbers restart.
- `selection` can include `filled`, `truncated`, `stage=original` and `stage=validated`. The latter's `originalValid` describes validity before correction. Stages vary by request.
- `PRESELECT_MISS` indicates a required selection without a preference match. `AUTO_FILL` indicates filling, `INVALID_SELECTION` an invalid choice and `ACTIVATION_LIMIT` a framework block. Review candidates and subsequent actions before diagnosing a fill or unused preference.
- A `RETRY` error links to the previous submission via `responseSeq` and `relatedRequestId` where possible. Also inspect process errors after a disconnect, exception or write failure.

## Integrity and sharing

When automatic saving is enabled or caching is requested for a duel, the recorder compresses events as they arrive. It writes buffered data to a temporary file whenever the compressed buffer reaches `DebugLogSpillThresholdMiB` (default 2 MiB). At duel end, the recorder publishes logs that match the automatic save policy. It keeps other logs in memory or temporary files if cached and discards the rest. Killing the process can lose buffered events or leave a `.tmp` file. LogViewer loads one whole recording and does not follow live writes.

Most duels finish before the recorder writes anything to disk. In a benchmark of 1,000 duels between randomly selected LV4 and LV5 decks, the two bots produced 2,000 recordings. The median compressed size per bot was about 92 KiB and the largest was about 565 KiB, both well below 2 MiB. Particularly long duels can trigger multiple writes and produce files larger than 2 MiB.

Reviews go to stdout and diagnostics to stderr. Exit code 0 means normal processing. Code 1 indicates a read or integrity issue such as truncation, a sequence gap or a missing boundary event. The viewer displays recoverable events where possible. Code 2 indicates invalid arguments, an unreadable card database, missing requested events or unavailable earlier snapshots. Check `duel_end.data.complete` separately for duel completeness.

Review files before sharing them. Player names, your deck, hand, preferences and exception details can appear even in linked events or snapshots from a filtered export.

See the [recorder](../Game/DuelLogger.cs), [protocol handler](../Game/GameBehavior.cs), [decision engine](../Game/GameAI.cs), and [selector](../Game/AI/CardSelector.cs).
