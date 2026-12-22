# WindBot

WindBot is a C# duel bot for [YGOPro](https://github.com/Fluorohydride/ygopro). It is compatible with [YGOSharp](https://github.com/IceYGO/ygosharp) and [SRVPro](https://github.com/mycard/srvpro) servers.

## Usage

1. Build `WindBot.sln` with Visual Studio/MSBuild or Mono.
2. Place `cards.cdb` in the working directory or set `DbPath`.
3. Start a YGOPro host.
4. Run WindBot with options in `Key=Value` format, for example:
   ```text
   WindBot.exe Name=WindBot Deck=Blue-Eyes Host=127.0.0.1 Port=7911
   ```
5. The bot will connect to the host and start dueling.
6. Refer to `BotWrapper/bot.conf` or the `[Deck]` declarations of each file in `Game/AI/Decks` for available decks.

Contributor guidance for creating and modifying deck AIs is available in `AGENTS.md`.

## Options

- `Name`: The bot's nickname.
- `Deck`: The built-in deck AI to use. Leave this empty to select a random deck with the `Normal` level. Deck names are defined by the executors in `Game/AI/Decks`.
- `DeckFile`: Override the bot's deck with a custom `.ydk` file.
- `DeckCode`: Override the bot's deck with a Base64-encoded deck list. See [Overriding the deck](#overriding-the-deck) for the format.
- `Dialog`: A JSON file name in the `Dialogs` directory, such as `cirno.zh-CN`.
- `Host`: The host name or IP address of the YGOPro server.
- `Port`: The server port.
- `HostInfo`: The room password.
- `Version`: The protocol version WindBot reports when joining a YGOPro room. WindBot only supports the latest YGOPro protocol, and changing this value does not change how it parses packets.
- `Hand`: For testing your deck, forces the bot's rock-paper-scissors choice: `1` for Scissors, `2` for Rock, or `3` for Paper. The default is `0`, meaning random for most deck AIs.
- `Seed` sets the seed for all random choices made by WindBot. Use a nonzero signed 32-bit integer such as `Seed=42` for a repeatable sequence. The default, `0`, enables automatic seeding. In server mode, WindBot ignores this option on the command line and in configuration files. Do not give both bots in the same duel the same fixed seed. They may make identical rock-paper-scissors choices every round and tie indefinitely. Opposite seeds such as `42` and `-42` also produce the same sequence due to the limit of C# API.
- `GoFirst` makes the bot choose to go first whenever it has the choice. Set it to `True` to bypass the deck AI's decision. The default is `False`.
- `Chat`: Set to `False` to disable bot chat.
- `Debug`: Set to `True` to record detailed duel logs and print summaries. Defaults to `False`.
- `DebugPrintToConsole`: Print live duel summaries when debugging. Defaults to `True`.
- `DebugLogSave`: With `Debug=True`, choose which logs to save automatically at duel end. `All` (default) saves every duel. `Error` saves duels with errors or unknown results. `Warning` also saves duels with warnings. `None` disables automatic saving. Cached logs can still be saved on request.
- `DebugLogCache`: Allow server requests to cache individual recordings for later saving. Requires `Debug=True` and defaults to `False`. Automatic saving still follows `DebugLogSave`.
- `DebugLogDirectory`: Set the recording directory. Relative paths start at the executable directory. Defaults to `Logs`.
- `UsePreErrataEffects`: Set to `True` if the server uses pre-errata card effects.
- `Config`: Selects the user configuration file. This option is only read from the command line.
- `DbPath`: Lists candidate YGOPro database files. See the `Database paths` section below.
- `ServerMode`: Set to `True` to run WindBot in server mode, providing an HTTP interface to run the bots. `serve` is a command-line shortcut for `ServerMode=True`.
- `ServerAddress`: The HTTP listen address in server mode. The default is `127.0.0.1` (IPv4 loopback).
- `ServerPort`: The HTTP listen port in server mode. The default is `2399`.

## Configuration

WindBot uses the first available value for each option in the following order.

1. **HTTP request (server mode only).** Pass each option as a query parameter in the `/runbot` request. Some options cannot be set this way.
2. **Command line.** Pass each option as a separate argument, as in `Name=WindBot Deck=Blue-Eyes`.
3. **User configuration.** WindBot reads `WindBot.user.conf` from the working directory unless you specify another file on the command line with `Config=path/to/file.conf`. Write one `Key=Value` pair per line. WindBot ignores blank lines and lines starting with `#`.
4. **Application configuration.** WindBot reads the XML `appSettings` section of `WindBot.exe.config`. Package maintainers can customize this file to match their distribution. Keep personal settings in the user configuration file because updates may overwrite `WindBot.exe.config`.

## Database paths

Separate database files in `DbPath` with semicolons. WindBot resolves relative paths from the working directory and uses the first existing file.

- **YGOPro** — The default `DbPath` value in `WindBot.exe.config` is `cards.cdb;../cards.cdb`. WindBot searches the working directory first, then the parent directory, which is typically the YGOPro installation directory.
- **YGOPro2** — To search the parent YGOPro2 directory's `cdb` folder, set `DbPath=cards.cdb;../cdb/cards.cdb` in `WindBot.user.conf`.

## Overriding the deck

`Deck` selects the AI. Each AI's executor typically specifies a default deck file built for its strategy. **Most users should set only `Deck` and leave `DeckFile` and `DeckCode` unset.**

Most executors only play cards they were explicitly programmed to use. They won't summon monsters or activate cards or effects they don't recognize. WindBot does not use the file name or contents of `DeckFile` to find a matching executor.

To change the cards the selected AI plays, set `DeckFile` or `DeckCode`. If both are set, `DeckCode` takes precedence. An invalid code causes deck loading to fail without falling back to a file.

### DeckFile

WindBot prepends `Decks/` only to bare file names. It resolves relative paths from the working directory and uses absolute paths directly. The examples below assume a working directory of `C:\WindBot`.

| Path type | Option | File WindBot opens |
| --- | --- | --- |
| Bare file name | `DeckFile=Custom.ydk` | `C:\WindBot\Decks\Custom.ydk` |
| Relative path containing `/` or `\` | `DeckFile=./Custom.ydk` | `C:\WindBot\Custom.ydk` |
| Absolute path | `DeckFile=D:\YGOPro\deck\Custom.ydk` | `D:\YGOPro\deck\Custom.ydk` |

WindBot appends `.ydk` if you omit it in any of these forms.

### DeckCode

Use standard Base64 to encode the binary YGOPro `UpdateDeck` payload. Omit the packet length and message ID. Write every value as a little-endian 32-bit signed integer in the following order.

| Field | Values |
| --- | --- |
| Main and extra deck count (`N`) | Total number of cards in both decks |
| Side deck count (`S`) | Number of side deck cards, or `0` for an empty side deck |
| Main and extra deck IDs | `N` card IDs, main deck first, then extra deck |
| Side deck IDs | `S` card IDs |

Repeat each card ID once per copy. The decoded payload must contain exactly `8 + 4 × (N + S)` bytes. As with a `.ydk` file, WindBot uses the local card database to identify extra deck cards and skips unknown IDs.

For a small encoding example, take one main deck card (`89631139`), one extra deck card (`23995346`) and one side deck card (`14558127`). Encoding the five integers `2, 1, 89631139, 23995346, 14558127` gives the following option.

```text
DeckCode=AgAAAAEAAACjqVcF0iNuAa8j3gA=
```

## Server mode

Server mode exposes an HTTP endpoint that starts a bot for each valid request.

Start the HTTP server with the default settings:

```text
WindBot.exe serve
```

You can set `ServerAddress` and `ServerPort` on the command line, or in a configuration file. Command-line options take precedence.

```text
WindBot.exe serve ServerAddress=127.0.0.1 ServerPort=8080
```

**Use `GET /runbot` to start a bot.** HTTP 200 means the worker thread started. Connecting to the game server happens asynchronously. This example uses the default port:

```text
http://127.0.0.1:2399/runbot?name=%E2%91%A8&deck=Blue-Eyes&host=127.0.0.1&port=7911&password=example&dialog=cirno.zh-CN
```

Query parameter names are lowercase. Each request must supply `name`, `deck`, `host`, `port`, and `password`.

Optional parameters include `deckcode`, `dialog`, `version`, `hand`, `seed`, `gofirst`, `chat`, and `logid`. The legacy `debug` query parameter is ignored. `deckfile` is not supported.

To override the selected AI's default deck, URL-encode the [DeckCode](#deckcode) value (especially `+` as `%2B`) and pass it as `deckcode`. The worker checks the code when loading the deck, so HTTP 200 does not guarantee a valid code.

Use `gofirst=true` or `gofirst=false` to override the server setting for one bot.

Append `&seed=42` to set the random seed for this bot alone. HTTP requests accept seeds from `1` to `2147483647`. Omit `seed` for automatic seeding.

Use different seeds for opposing bots in the same duel. Identical seeds can cause an endless series of ties in rock-paper-scissors.

Set `Debug=True` on the process to record duels. By default, each duel produces one compressed JSONL file in `DebugLogDirectory` (default `Logs`, relative to the executable). Files include the bot's hand and deck. Set `DebugPrintToConsole=False` to suppress duel summaries during batch runs. Use `python LogViewer/logviewer.py FILE --format llm` to review a recording. See the [LogViewer usage and log format guide](LogViewer/README.md).

The bot launch API returns UTF-8 JSON with a boolean `success` and a human-readable `message`. For example, a successful request returns HTTP 200 with this body:

```json
{"success":true,"message":"Bot started."}
```

A missing name returns HTTP 400 with this body:

```json
{"success":false,"message":"`name` parameter is missing."}
```

**Save selected duel logs on demand.** For regression runs, start the server with `Debug=True DebugPrintToConsole=False DebugLogSave=Warning DebugLogCache=True`. This automatically saves warnings, errors and unknown results. Use `DebugLogSave=None` to save only on request. HTTP clients cannot change these process settings.

Append `&logid=550e8400e29b41d4a716446655440000` to `GET /runbot` to request caching for the first duel. Generate a fresh GUID per bot using 32 hexadecimal digits without hyphens. WindBot lowercases the ID and uses it in both the recording and the filename. Omit `logid` to skip caching. An occupied ID returns 409. All three endpoints return 400 for malformed IDs and 409 for cache requests when debugging or caching is disabled.

| Request | Response |
| --- | --- |
| `POST /logs/{logid}/save` | 200 if saved now or previously, 202 with `success: false` while recording or saving (retry later), 404 if unavailable, 500 if recording or saving failed. A failed write can be retried while the data remains cached. |
| `DELETE /logs/{logid}` | 200 even if already released or missing, 409 while saving. An early release cancels caching. Automatic saving still applies and existing files are never deleted. |

Send requests to the same server process. Recordings stay on the WindBot host. The following process settings accept positive integers.

| Setting | Default | Description |
| --- | ---: | --- |
| `DebugLogCacheMaxMiB` | 128 | Maximum total compressed size of completed cache entries, including temporary files. |
| `DebugLogCacheMaxCount` | 2000 | Maximum number of completed cache entries, including status-only entries. |
| `DebugLogCacheLifetimeSeconds` | 600 | Time a completed entry remains available, in seconds. |
| `DebugLogCacheCleanupIntervalSeconds` | 30 | Interval between background sweeps for expired entries, in seconds. |
| `DebugLogSpillThresholdMiB` | 2 | Compressed size at which a recording starts spilling to a temporary file. Applies even when caching is disabled. Maximum 1,024 MiB. |

The cache evicts the oldest completed entries first when either limit is exceeded. In-progress recordings are excluded from both limits. A recording larger than the size limit cannot be cached. Expired entries are unavailable immediately, even before the next sweep. Automatically saved logs retain only their status. Repeated saves are idempotent while that status is available.

**Use `GET /bots.json` to list available bots.** If `bots.json` exists next to `WindBot.exe`, the server returns its contents unchanged. Otherwise, it lists registered decks with level `Normal`, using the default nickname and dialog. A response with one deck looks like this:

```json
{"windbots":[{"name":"WindBot","deck":"Blue-Eyes","dialog":"default"}]}
```

The service has no authentication. Only expose it to trusted callers. On Windows, the service account may need a URL reservation matching the configured prefix.

```text
netsh http add urlacl url=http://127.0.0.1:2399/ user=Everyone
```

In order to maintain compatibility, the original `GET /` endpoint remains available, equivalent to `GET /runbot`. Set `ServerAddress` to `+` to listen on all network interfaces, which is the previous behavior.

**Disk usage in server mode.** Use `DebugLogSave=Error` to limit automatic saving to duels with errors or unknown results. Each bot applies the policy independently. WindBot does not rotate saved files, so monitor free space and arrange regular cleanup. Use `Debug=False` to disable recording entirely.

## Known issues

- WindBot does not read the effect text of its own cards. Most executors only summon or activate cards they are explicitly programmed to use. `DoEverythingExecutor` and `LuckyExecutor` try to use every card, but they cannot reliably decide when or how to play each one.
- WindBot only recognizes opposing cards it is explicitly programmed to handle. For other cards, it can only base its decisions on basic stats such as ATK.
- When a chain contains multiple activations that rely on preselected `AI.SelectCard` choices, a later activation may consume the wrong selection.

## TODO list

- Add and update deck AIs.
- Add linked-zone and non-linked-zone preferences to `AI.SelectPlace`.
- Add an `AI.SelectTribute` preselection interface.
- Keep the known-card enums up to date.
- Add more executors for commonly used cards.

## Included source code

### Mono.Data.Sqlite

WindBot uses Mono.Data.Sqlite to read the card database of YGOPro. The provider source was extracted from the [official Mono repository](https://github.com/mono/mono/tree/main/mcs/class/Mono.Data.Sqlite) with a few local changes. See the [Mono.Data.Sqlite README](ThirdParty/Mono.Data.Sqlite/README.md) for details.

### YGOSharp

[YGOSharp](https://github.com/IceYGO/ygosharp) is a C# server that hosts YGOPro duels using the `ocgcore` library. Upstream development has effectively stopped since March 2020.

WindBot acts as a YGOPro client and reuses selected parts of YGOSharp to communicate with duel servers and read card data. These sources have been substantially modified for WindBot.

- [YGOSharp.Network](YGOSharp.Network/) handles TCP connections, packet framing and protocol message types.
- [YGOSharp.OCGWrapper](YGOSharp.OCGWrapper/) loads card data from `cards.cdb` and provides card models.
- [YGOSharp.OCGWrapper.Enums](YGOSharp.OCGWrapper.Enums/) defines constants for duel messages, card properties and game state.

## Related projects

### BotWrapper

`BotWrapper` is a lightweight launcher for YGOPro's built-in bot mode. It converts the arguments supplied by YGOPro into WindBot options, supports random bot selection, and starts `WindBot.exe`.

`BotWrapper/bot.conf` is in the format that YGOPro expects for its bot mode. See the [bot.conf format and quoting rules](BotWrapper/README.md#botconf-format) when adding or editing bots.

### Template generator

The [WindBot template generator](https://mercury233.me/windbot/gen.html) creates a deck AI template from a YGOPro `.ydk` file.

### WindBot Arena

[WindBot Arena](https://github.com/mercury233/windbot-arena) is a self-hosted automated duel experimentation console for running regression tests, deck challenges, smoke tests, and win-rate rankings with WindBot.

## License

WindBot is distributed under the [MIT License](LICENSE). The included YGOSharp code is also [MIT-licensed](https://github.com/IceYGO/ygosharp/blob/master/LICENSE).

Mono.Data.Sqlite includes public domain and MIT-licensed code. See its [license notices](ThirdParty/Mono.Data.Sqlite/README.md#license-notices) for details. The [bundled SQLite DLLs](ThirdParty/sqlite/README.md) are in the [public domain](https://www.sqlite.org/copyright.html).
