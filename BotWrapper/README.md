## BotWrapper

`BotWrapper` is a lightweight launcher for YGOPro's built-in bot mode. It converts the arguments supplied by YGOPro into WindBot options, supports random bot selection, and starts `WindBot.exe`.

Windows uses the C# launcher `Bot.exe`. Linux and macOS use `BotWrapper.py`, which requires Python 3.6 or later and Mono. Both `python3` and `mono` must be on YGOPro's `PATH`.

On Linux and macOS, copy `BotWrapper.py` to the YGOPro directory as `bot` and run `chmod +x bot` there. Place `bot.conf` alongside it and the WindBot distribution in `windbot/` (or `WindBot/`). YGOPro starts `./bot` directly. The Python launcher reports errors on standard error.

`BotWrapper/bot.conf` is in the format that YGOPro expects for its bot mode.

YGOPro passes bot options, a decimal bitmask and a port to BotWrapper. Bit 0 (`0x1`) forces `Hand=1`. BotWrapper ignores unknown bits and preserves any configured `Hand` value when bit 0 is clear.

### DeckFile paths

BotWrapper resolves all relative `DeckFile` paths, including plain file names, against its original working directory (normally the YGOPro directory). It passes an absolute path to WindBot.

- Through BotWrapper, `DeckFile=Example.ydk` selects `Example.ydk` in the YGOPro directory. Use `DeckFile=deck/Example.ydk` for a deck in YGOPro's `deck` directory.
- This behavior differs from WindBot, where `DeckFile=Example.ydk` selects `Decks/Example.ydk` under WindBot's working directory.
