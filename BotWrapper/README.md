## BotWrapper

`BotWrapper` is a lightweight launcher for YGOPro's built-in bot mode. It converts the arguments supplied by YGOPro into WindBot options, supports random bot selection, and starts `WindBot.exe`.

Windows uses the C# launcher `Bot.exe`. Linux and macOS use `BotWrapper.py`, which requires Python 3.6 or later and Mono. Both `python3` and `mono` must be on YGOPro's `PATH`.

On Linux and macOS, copy `BotWrapper.py` to the YGOPro directory as `bot` and run `chmod +x bot` there. Place `bot.conf` alongside it and the WindBot distribution in `windbot/` (or `WindBot/`). YGOPro starts `./bot` directly. The Python launcher reports errors on standard error.

`BotWrapper/bot.conf` is in the format that YGOPro expects for its bot mode.

YGOPro passes bot options, a decimal bitmask and a port to BotWrapper. Bit 0 (`0x1`) forces `Hand=1`. BotWrapper ignores unknown bits and preserves any configured `Hand` value when bit 0 is clear.

### bot.conf format

Both YGOPro and BotWrapper expect `bot.conf` to follow this four-line entry format.

Each entry occupies four consecutive lines. Start the menu label with `!`, then write the bot options, a description and a space-separated list of flags. Place any blank lines or `#` comments between entries.

Keep the menu label (excluding `!`), options line and description to 240 UTF-8 bytes each. YGOPro may truncate longer values.

Save `bot.conf` as UTF-8 without a BOM so YGOPro recognizes the first entry even when it starts on the first line.

```text
!Swordsman - Level VIII
Name='Mystic Swordsman LV4' Deck='Level VIII' Dialog=swordsman.zh-CN
Level 8 Synchro deck.
AI_LV2 SUPPORT_MASTER_RULE_3 SUPPORT_NEW_MASTER_RULE SUPPORT_MASTER_RULE_2020
```

On the fourth line, include at least one of `SUPPORT_MASTER_RULE_3`, `SUPPORT_NEW_MASTER_RULE` or `SUPPORT_MASTER_RULE_2020`. YGOPro shows the bot only when the selected master rule matches one of these flags. Add `SELECT_DECKFILE` to let the player choose a deck file.

The following rules apply only to the options line. The menu label and description can contain spaces without quotes.

- Separate options with spaces. Write `Key=Value` without spaces around `=`. Keys are case-insensitive. For a random bot, use an option such as `Random=AI_LV2` to match a flag on the fourth line of another entry.
- Enclose the entire value in straight single quotes if it contains whitespace or starts with an apostrophe. Simple values such as `Deck=Blue-Eyes` need no quotes. The same rules apply to `Name`, `Deck`, `Dialog`, `DeckFile` and other options.
- Write backslashes, equals signs and internal apostrophes literally, as in `DeckFile='deck/O'Brien A=B.ydk'`. There is no backslash escape syntax. Do not double apostrophes or backslashes.
- Inside a single-quoted value, an apostrophe followed by whitespace ends the value. Avoid such names in portable configurations. The parsers also accept double-quoted values, but YGOPro on Windows wraps the entire options line in double quotes and does not escape inner double quotes. Avoid double quotes in cross-platform files.
- YGOPro appends a user-selected deck as the final option. A final `DeckFile='…ydk'` uses the last apostrophe as its closing quote, so even `DeckFile='deck/Players' Choice.ydk'` works. This exception requires the `.ydk` extension and the final position.

### DeckFile paths

BotWrapper resolves all relative `DeckFile` paths, including plain file names, against its original working directory (normally the YGOPro directory). It passes an absolute path to WindBot.

- Through BotWrapper, `DeckFile=Example.ydk` selects `Example.ydk` in the YGOPro directory. Use `DeckFile=deck/Example.ydk` for a deck in YGOPro's `deck` directory.
- This behavior differs from WindBot, where `DeckFile=Example.ydk` selects `Decks/Example.ydk` under WindBot's working directory.
