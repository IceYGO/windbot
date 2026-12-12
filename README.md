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
- `DeckFile`: Overrides the `.ydk` deck file used by the selected `Deck`. The selected AI may not use unsupported cards correctly.
- `Dialog`: The dialog set to use. Available dialog files are in `Dialogs` directory.
- `Host`: The host name or IP address of the YGOPro server.
- `Port`: The server port.
- `HostInfo`: The room password.
- `Version`: The protocol version WindBot reports when joining a YGOPro room. WindBot only supports the latest YGOPro protocol, and changing this value does not change how it parses packets.
- `Hand`: For testing your deck, forces the bot's rock-paper-scissors choice: `1` for Scissors, `2` for Rock, or `3` for Paper. The default is `0`, meaning random for most deck AIs.
- `Chat`: Set to `False` to disable bot chat.
- `Debug`: Set to `True` to print detailed card-movement logs.
- `UsePreErrataEffects`: Set to `True` if the server uses pre-errata card effects.
- `Config`: Selects the user configuration file. This option is only read from the command line.
- `DbPath`: Lists candidate database files.
- `ServerMode`: Set to `True` to run WindBot in server mode, providing an HTTP interface to run the bots. `serve` is a command-line shortcut for `ServerMode=True`.
- `ServerAddress`: The HTTP listen address in server mode. The default is `127.0.0.1` (IPv4 loopback).
- `ServerPort`: The HTTP listen port in server mode. The default is `2399`.

## Configuration

For each startup option, WindBot uses the first value it finds in the following order.

1. **HTTP request (server mode only).** Each `/runbot` request supplies the bot's options. Omitted optional parameters such as `chat` and `debug` use built-in defaults and do not inherit startup settings.
2. **Command line.** Pass each option as a separate argument, as in `Name=WindBot Deck=Blue-Eyes`.
3. **User configuration.** WindBot reads `WindBot.user.conf` from the working directory unless you specify another file on the command line with `Config=path/to/file.conf`. Write one `Key=Value` pair per line. WindBot ignores blank lines and lines starting with `#`.
4. **Application configuration.** WindBot reads the XML `appSettings` section of `WindBot.exe.config`. Package maintainers can customize this file to match their distribution. Keep personal settings in the user configuration file because updates may overwrite `WindBot.exe.config`.

## Database paths

Separate database files in `DbPath` with semicolons. WindBot resolves relative paths from the working directory and uses the first existing file.

- **YGOPro** — The default `DbPath=cards.cdb;../cards.cdb` in `WindBot.exe.config` searches the working directory first, then the parent YGOPro directory.
- **YGOPro2** — To also search the parent directory's `cdb` folder, set `DbPath=cards.cdb;../cards.cdb;../cdb/cards.cdb` in `WindBot.user.conf`.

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

Use `GET /runbot` to start a bot. HTTP 200 means the worker thread started. Connecting to the game server happens asynchronously. This example uses the default port:

```text
http://127.0.0.1:2399/runbot?name=%E2%91%A8&deck=Blue-Eyes&host=127.0.0.1&port=7911&dialog=cirno.zh-CN
```

Query parameter names are lowercase. Supported parameters are `name`, `deck`, `host`, `port`, `dialog`, `version`, `password`, `hand`, `debug`, and `chat`. The `name`, `host`, and `port` parameters are required. `deckfile` is not supported.

The bot launch API returns UTF-8 JSON with a boolean `success` and a human-readable `message`. For example, a successful request returns HTTP 200 with this body:

```json
{"success":true,"message":"Bot started."}
```

A missing name returns HTTP 400 with this body:

```json
{"success":false,"message":"`name` parameter is missing."}
```

Use `GET /bots.json` to list available bots. If `bots.json` exists next to `WindBot.exe`, the server returns its contents unchanged. Otherwise, it lists registered decks with level `Normal`, using the default nickname and dialog. A response with one deck looks like this:

```json
{"windbots":[{"name":"WindBot","deck":"Blue-Eyes","dialog":"default"}]}
```

The service has no authentication. Only expose it to trusted callers. On Windows, the service account may need a URL reservation matching the configured prefix.

```text
netsh http add urlacl url=http://127.0.0.1:2399/ user=Everyone
```

In order to maintain compatibility, the original `GET /` endpoint remains available, equivalent to `GET /runbot`. Set `ServerAddress` to `+` to listen on all network interfaces, which is the previous behavior.

## Known issue

- When a chain contains multiple activations that rely on preselected `AI.SelectCard` choices, a later activation may consume the wrong selection.

## TODO list

- Add and update deck AIs.
- Add linked-zone and non-linked-zone preferences to `AI.SelectPlace`.
- Add an `AI.SelectTribute` preselection interface.
- Keep the known-card enums up to date.
- Add more executors for commonly used cards.

## Related projects

### BotWrapper

`BotWrapper` is a lightweight launcher for YGOPro's built-in bot mode. It converts the arguments supplied by YGOPro into WindBot options, supports random bot selection, and starts `WindBot.exe`.

`BotWrapper/bot.conf` is in the format that YGOPro expects for its bot mode.

BotWrapper resolves relative `DeckFile` paths against its original working directory (normally the YGOPro directory) and passes an absolute path to WindBot. For example, `DeckFile='deck/My Deck.ydk'` selects the file under YGOPro's `deck` directory even when WindBot runs in a subdirectory.

### Template generator

The [WindBot template generator](https://mercury233.me/windbot/gen.html) creates a deck AI template from a YGOPro `.ydk` file.

### WindBot Arena

[WindBot Arena](https://github.com/mercury233/windbot-arena) is a self-hosted automated duel experimentation console for running regression tests, deck challenges, smoke tests, and win-rate rankings with WindBot.
