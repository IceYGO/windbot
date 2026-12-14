## BotWrapper

`BotWrapper` is a lightweight launcher for YGOPro's built-in bot mode. It converts the arguments supplied by YGOPro into WindBot options, supports random bot selection, and starts `WindBot.exe`.

Windows uses the C# launcher `Bot.exe`. Linux and macOS use `BotWrapper.py`, which requires Python 3.6 or later and Mono. Both `python3` and `mono` must be on YGOPro's `PATH`.

On Linux and macOS, copy `BotWrapper.py` to the YGOPro directory as `bot` and run `chmod +x bot` there. Place `bot.conf` alongside it and the WindBot distribution in `windbot/` (or `WindBot/`). YGOPro starts `./bot` directly. The Python launcher reports errors on standard error.

`BotWrapper/bot.conf` is in the format that YGOPro expects for its bot mode.

BotWrapper resolves relative `DeckFile` paths against its original working directory (normally the YGOPro directory) and passes an absolute path to WindBot. For example, `DeckFile='deck/My Deck.ydk'` selects the file under YGOPro's `deck` directory even when WindBot runs in a subdirectory.
