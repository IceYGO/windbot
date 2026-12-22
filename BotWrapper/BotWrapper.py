#!/usr/bin/env python3

import os
import random
import re
import sys


# YGOPro appends DeckFile last without escaping apostrophes in the file name.
DECK_FILE = re.compile(r"DeckFile='(.*\.ydk)'$", re.IGNORECASE)
OPTION = re.compile(r'''(\w+)=('[^"]*?'|"[^"]*"|(?!')[^\s"]*)(?=\s|$)''')


def parse_options(command):
    options = {}
    command = command.strip()
    while command:
        deck = DECK_FILE.match(command)
        if deck:
            options["deckfile"] = deck.group(1)
            break
        match = OPTION.match(command)
        if not match:
            raise ValueError(f"Invalid bot options: {command}")
        key, value = match.groups()
        if value.startswith(("'", '"')):
            value = value[1:-1]
        options[key.lower()] = value
        command = command[match.end():].lstrip()
    return options


def get_random_bot(flag):
    commands = []
    with open("bot.conf", encoding="utf-8-sig") as bots:
        for line in bots:
            if not line.startswith("!"):
                continue
            command = next(bots, "").strip()
            next(bots, None)  # description
            flags = next(bots, "").split()
            if command and flag in flags:
                commands.append(command)
    return random.choice(commands) if commands else None


def build_arguments(args):
    if not args:
        return []
    if len(args) != 3:
        raise ValueError("Expected bot options, a decimal bitmask and a port (1-65535).")
    command, bot_flags, port = args
    if not re.fullmatch(r"\s*\+?[0-9]+\s*", bot_flags) or int(bot_flags) > 0xFFFFFFFF:
        raise ValueError("Expected an unsigned 32-bit decimal bitmask.")
    if not re.fullmatch(r"\s*\+?[0-9]+\s*", port) or not 1 <= int(port) <= 65535:
        raise ValueError("Expected a port between 1 and 65535.")

    options = parse_options(command)
    if "random" in options:
        command = get_random_bot(options.pop("random"))
        if command:
            options = {**parse_options(command), **options}
        else:
            print("No bot matches this flag. Falling back to random selection.", file=sys.stderr)

    if options.get("deckfile"):
        options["deckfile"] = os.path.abspath(options["deckfile"])
    if int(bot_flags) & 0x1:
        options["hand"] = "1"
    options["port"] = str(int(port))
    return [f"{key}={value}" for key, value in options.items()]


if __name__ == "__main__":
    try:
        arguments = build_arguments(sys.argv[1:])
        os.chdir("windbot" if os.path.isdir("windbot") else "WindBot")
        os.execvp("mono", ["mono", "WindBot.exe", *arguments])
    except (OSError, ValueError) as error:
        sys.exit(f"WindBot can't be started! {error}")
