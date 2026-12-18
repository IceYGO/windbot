"""Read WindBot JSONL or gzip logs, optionally filling missing card names from a CDB."""
import argparse
import gzip
import json
import re
import sqlite3
import sys
import zlib
from collections import Counter, defaultdict
from contextlib import closing
from pathlib import Path

ZONES = {"MonsterZone": "M", "SpellZone": "S", "Hand": "H", "Grave": "GY",
         "Deck": "D", "Extra": "EX", "Removed": "B"}


def material_location(state, player, location, slot, index):
    zone = {1: "Deck", 2: "Hand", 4: "MonsterZone", 8: "SpellZone", 16: "Grave",
            32: "Removed", 64: "Extra"}.get(location & 127, "?")
    host = "?"
    if state and player in (0, 1) and zone not in ("Deck", "?"):
        field = state["fields"][player]
        cards = (obj["card"] for obj in field["field"]) if zone in ("MonsterZone", "SpellZone") else field.get(zone.lower(), [])
        for card in cards:
            if card.get("zone") == zone and card.get("slot") == slot:
                host = card.get("name") or card.get("id") or "?"
                break
    return f"{host}@{ZONES.get(zone, zone)}{slot}/xyz[{index}]"


def resolve_cards(value, names, materials=None):
    if isinstance(value, list):
        for item in value:
            resolve_cards(item, names, materials)
    elif isinstance(value, dict):
        if materials is not None and value.get("Overlays"):
            value["Overlays"] = [f"{i}:{names.get(str(code)) or code or '?'}" for i, code in enumerate(value["Overlays"])]
        if materials and value.get("zone") == "Overlay" and value.get("cardRef") in materials:
            value["material"] = materials[value["cardRef"]]
        if "cardRef" in value and value.get("id") and not value.get("name"):
            name = names.get(str(value["id"]))
            if name:
                value["name"] = name
        else:
            for item in value.values():
                resolve_cards(item, names, materials)


def compact(value):
    if isinstance(value, dict):
        if "zone" in value and "slot" in value and "player" in value:
            name = value.get("name") or value.get("id") or "?"
            if value["zone"] == "Overlay":
                return f"{name} ({value.get('material', 'xyz[?]')})"
            zone = ZONES.get(value["zone"], value["zone"])
            return f"{name}@{zone}{value['slot']}"
        return " ".join(f"{key}={compact(item)}" for key, item in value.items() if item is not None)
    if isinstance(value, list):
        return "[" + ", ".join(map(compact, value)) + "]"
    return str(value)


def scene(state, previous=None):
    # Between turn summaries, moves and draws already describe zone changes.
    # Preserve changes that arrive only through state updates, especially battle stats.
    if previous is not None and previous["Turn"] == state["Turn"]:
        changes = []
        for side, field, old in zip(("BOT", "OPP"), state["fields"], previous["fields"]):
            prior = {obj["card"].get("cardRef"): obj for obj in old["field"]}
            for obj in field["field"]:
                card, stats = obj["card"], obj["stats"]
                before = prior.get(card.get("cardRef"), {})
                if stats:
                    keys = ("Attack", "Defense", "Disabled", "Level", "Rank", "Attribute", "Race")
                    delta = {k: stats[k] for k in keys if before.get("stats", {}).get(k) != stats[k]
                             and (before or k in ("Attack", "Defense") and card["zone"] == "MonsterZone"
                                  or k == "Disabled" and stats[k])}
                    for key in ("Overlays", "EquipTarget", "TargetCards"):
                        if obj.get(key) != before.get(key) and (before or obj.get(key)):
                            delta[key] = obj.get(key) or []
                    if delta:
                        changes.append(f"{side} {compact(card)} {compact(delta)}")
        return " | ".join(changes)
    parts = [f"T{state['Turn']} {state['phase']}"]
    for side, field in zip(("BOT", "OPP"), state["fields"]):
        hand = field["hand"]
        cards = []
        for obj in field["field"]:
            card, stats = obj["card"], obj["stats"]
            label = compact(card) + f" pos={card['pos']}"
            if stats:
                label += f" {stats['Attack']}/{stats['Defense']}"
                if stats["Disabled"]:
                    label += " disabled"
            if obj["Overlays"]:
                label += " xyz=" + compact(obj["Overlays"])
            cards.append(label)
        parts.append(f"{side} LP{field['lp']} H{compact(hand) if side == 'BOT' else len(hand)} "
                     f"F{compact(cards)} G{compact(field['grave'])} B{compact(field['removed'])}")
    if state["chain"]:
        parts.append("chain " + compact(state["chain"]))
    return " | ".join(parts)


def rule_label(rule):
    method, location = rule.get("method"), rule.get("registration")
    if location:
        return location if not method or method.startswith("<") else f"{method} {location}"
    return method or ""


def card_label(code, names):
    name = names.get(str(code))
    return f"{code} ({name})" if name else str(code)


def review(request, group, rules, human, names):
    data = request["data"]
    kind = data["kind"]
    inputs = data["input"].copy()
    if inputs.get("cardId") and not inputs.get("card"):
        inputs["cardId"] = card_label(inputs["cardId"], names)
    options = {}
    actions = {}
    for entry in data["candidates"]:
        raw = entry.get("raw", {})
        name = compact(entry["card"]) if entry.get("card") else card_label(entry.get("id", "?"), names)
        if "OpParam1" in raw:
            name += f"({raw['OpParam1']}/{raw['OpParam2']})"
        desc = raw.get("desc")
        if desc is not None and (desc != 0 or entry["group"] == "Activate"):
            name += f"/desc={desc}"
        if raw.get("diratt"):
            name += "/direct"
        if raw.get("forced"):
            name += "!"
        if entry.get("skipped"):
            name += "(skipped)"
        if kind in ("SelectIdleCmd", "SelectBattleCmd", "SelectChain"):
            index = entry["index"]
            actions[entry["group"].lower(), index] = (name, entry.get("aiIndex"))
            name = f"{index}:{name}"
        options.setdefault(entry["group"], []).append(name)
    if options:
        inputs.pop("candidateIndexes", None)
        if kind in ("SelectCard", "SelectTribute", "SelectSum", "SelectUnselect"):
            inputs.pop("mandatoryCards", None)
            inputs.pop("cards", None)
    if "avail" in inputs:
        del inputs["avail"]
        inputs["fullList"] = "trace"
    inputs.pop("rawField", None)
    for key in ("CanBattlePhase", "CanMainPhaseTwo", "CanEndPhase", "canShuffle"):
        if inputs.pop(key, False):
            options.setdefault("phase" if key != "canShuffle" else "other", []).append(key[3:])
    decision = next((e["data"] for e in group if e["type"] == "decision"), {})
    response = next((e["data"] for e in group if e["type"] == "response"), {})
    if decision.get("source") == "empty" and response.get("status") == "submitted":
        return None
    value = decision.get("value")
    action = compact(response.get("value", "?"))
    if kind == "AnnounceCard":
        action = card_label(action, names)
    card_response = response.get("value") if kind in ("SelectCard", "SelectTribute", "SelectUnselect") else None
    if card_response == -1:
        action = "finish" if kind == "SelectUnselect" and inputs.get("finishable") else "cancel"
    elif card_response == [0]:
        action = "[]"
    elif isinstance(value, dict) and value.get("action"):
        action = value["action"]
        key = (action.lower(), value.get("index"))
        if key in actions:
            label, ai_index = actions[key]
            action += f"[{key[1]}] {label}"
            if key[0] == "activate":
                accepted = next((c.get("aiIndex") for c in decision.get("checks", []) if c.get("result")), None)
                if accepted is not None and accepted >= 0 and accepted != ai_index:
                    action += f" [activation mismatch: accepted aiIndex={accepted}, submitted aiIndex={ai_index}]"
        elif key[0] == "activate":
            action += f"[{key[1]}] [missing candidate]"
    else:
        for event in group:
            if event["type"] == "selection" and "selected" in event["data"]:
                action = compact(event["data"]["selected"])
    if kind == "SelectEffectYn" and value:
        action = "activate" if value["value"] else "pass"
    if kind in ("SelectOption", "AnnounceNumber") and value:
        choices = inputs.get("options", inputs.get("numbers", []))
        if 0 <= value["value"] < len(choices):
            action += " (" + str(choices[value["value"]]) + ")"
    if response.get("status") != "submitted":
        action += " [response missing/failed]"
    source = decision.get("source", "?")
    filled = any(e["type"] == "selection" and e["data"].get("filled") for e in group)
    if filled:
        source += " → auto_fill"
    if human:
        if filled:
            action += f" ({source})"
        if kind == "AnnounceCard":
            return f"{kind} {compact(inputs)} → {action}"
        return f"{kind} → {action}" if action != "pass" else None
    for check in decision.get("checks", []):
        if check.get("result"):
            rule = check["rule"]
            source += f" #{rule} {rules.get(rule) or ''}"
        elif check.get("blocked"):
            source += " " + check["blocked"]
    choices = " ".join(group + compact(items) for group, items in options.items())
    return " ".join(filter(None, (kind, choices, compact(inputs), "→", action, f"({source})")))


def recording_stats(path):
    names = {}
    counts = Counter()
    examples = {}
    origins = {}
    accepted = {}
    rules = {}
    start = end = None
    opener = gzip.open if path.suffix == ".gz" else open
    with opener(path, "rb") as stream:
        for seq, line in enumerate(stream, 1):
            event = json.loads(line)
            kind, data = event["type"], event["data"]
            if event["seq"] != seq or end is not None:
                raise ValueError(f"invalid event order at #{seq}")
            if seq == 1:
                if kind != "duel_start" or not data.get("duelId") or not data.get("executor"):
                    raise ValueError("missing duel_start or identity")
                if not isinstance(data["duelId"], str) or not isinstance(data["executor"], str):
                    raise ValueError("invalid recording identity")
                start = data
                rules = {r["rule"]: r for r in data.get("rules", [])}
            elif kind == "duel_start":
                raise ValueError("multiple duel_start events")
            elif kind == "duel_end":
                end = data
            elif kind == "decision":
                for check in data.get("checks", []):
                    if not check.get("result"):
                        continue
                    rule = rules.get(check["rule"], {})
                    card = check.get("card") or {}
                    code = card.get("id")
                    if code and card.get("name"):
                        names.setdefault(str(code), card["name"])
                    label = " ".join(filter(None, (rule.get("action"), rule_label(rule)))) or "?"
                    accepted[event["requestId"], check["rule"]] = (label, code)
                    counts["rule", label, code, ""] += 1
                    if code:
                        counts["card", "", code, ""] += 1
            elif kind == "preselection" and data["stage"] == "create":
                origins[seq] = (event.get("requestId"), event.get("rule"))
            elif kind in ("warning", "error") or kind == "selection" and data.get("filled"):
                detail = data if isinstance(data, dict) else {}
                issue = "AUTO_FILL" if kind == "selection" else detail.get("code") or kind
                # Associate a preference with the rule that created it, never the card picked by a fallback.
                origin = origins.get(detail.get("selectionId"), (event.get("requestId"), event.get("rule")))
                label, code = accepted.get(origin, ("", None))
                code = code or (detail.get("card") or {}).get("id") or detail.get("cardId")
                for key in (("issue", "", None, issue), ("detail", label, code, issue)):
                    counts[key] += 1
                    examples.setdefault(key, seq)
    if start is None or end is None:
        raise ValueError("missing duel_start or duel_end")
    counts["executor", "", None, ""] = 1
    result = end.get("result")
    if not end.get("complete") or result not in ("Win", "Lose", "Draw"):
        result = "Incomplete"
    names.update(end.get("cardNames", {}))
    return start["duelId"], start["executor"], result, counts, examples, names


def directory_report(args, database):
    seen, names, totals, samples = set(), {}, defaultdict(Counter), {}
    skipped = duplicates = 0
    paths = sorted(p for p in args.file.rglob("*") if p.is_file() and p.name.endswith((".jsonl", ".jsonl.gz")))
    for path in paths:
        try:
            duel_id, executor, result, counts, examples, labels = recording_stats(path)
            if duel_id in seen:
                duplicates += 1
                continue
            seen.add(duel_id)
            for code, label in labels.items():
                if label:
                    names.setdefault(code, label)
        except (ValueError, KeyError, TypeError, AttributeError, OSError, EOFError, zlib.error) as exc:
            print(f"Skipped {path}: {exc}", file=sys.stderr)
            skipped += 1
            continue
        for key, count in counts.items():
            row = (executor,) + key
            totals[row]["events"] += count
            totals[row][result] += 1
            if key in examples:
                samples.setdefault(row, f"{path.relative_to(args.file)}#{examples[key]}")

    print(f"Recordings: {len(seen)}, duplicates: {duplicates}, skipped: {skipped}", file=sys.stderr)
    sections = ["executor", "issue", "detail", "card", "rule"]
    order = sorted(totals, key=lambda k: (sections.index(k[1]), -totals[k]["events"], str(k)))
    shown = Counter()
    for key in order:
        executor, section, rule, code, issue = key
        shown[section] += 1
        if args.top and shown[section] > args.top:
            continue
        t = totals[key]
        completed = t["Win"] + t["Lose"] + t["Draw"]
        row = dict(section=section, executor=executor, issue=issue, cardId=code,
                   name=names.get(str(code)) or database.get(str(code)), rule=rule,
                   events=t["events"], recordings=completed + t["Incomplete"],
                   wins=t["Win"], losses=t["Lose"], draws=t["Draw"], incomplete=t["Incomplete"],
                   winPct=round(100 * t["Win"] / completed, 2) if completed else None, example=samples.get(key))
        if args.format == "jsonl":
            print(json.dumps(row, ensure_ascii=False))
        else:
            if key == order[0]:
                print("\t".join(row))
            print("\t".join("-" if v is None or v == "" else " ".join(str(v).split()) for v in row.values()))
    return int(bool(skipped) or not seen)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("file", type=Path, help="single log or directory to summarize recursively")
    parser.add_argument("--top", type=int, help="limit rows per directory report section")
    parser.add_argument("--cdb", type=Path, metavar="PATH", help="look up missing card names in a read-only cards.cdb")
    parser.add_argument("--format", choices=["human", "llm", "trace", "jsonl"], default="human",
                        help="file: human, llm or trace; directory: tab-separated table or jsonl")
    parser.add_argument("--turn", type=int)
    parser.add_argument("--event", type=int)
    parser.add_argument("--snapshot", type=int)
    parser.add_argument("--context", type=int, default=0)
    for flag in ("warnings", "passes", "fallbacks", "unused"):
        parser.add_argument("--" + flag, action="store_true")
    args = parser.parse_args()
    if args.context < 0:
        parser.error("--context must be nonnegative")

    directory = args.file.is_dir()
    if directory and (args.format == "trace" or args.context or args.warnings or args.passes or args.fallbacks or
                      args.unused or any(n is not None for n in (args.turn, args.snapshot, args.event))):
        parser.error("directory summaries do not accept trace or single-log filters")
    if not directory and (args.format == "jsonl" or args.top is not None):
        parser.error("--format jsonl and --top require a directory")
    if args.top is not None and args.top < 1:
        parser.error("--top must be positive")
    database = {}
    if args.cdb and (args.snapshot is not None or args.format != "trace"):
        try:
            uri = args.cdb.resolve().as_uri() + "?mode=ro"
            with closing(sqlite3.connect(uri, uri=True)) as db:
                for code, name in db.execute("SELECT id, name FROM texts WHERE id > 0 AND name <> ''"):
                    database.setdefault(str(code), name)
        except (OSError, sqlite3.Error) as exc:
            parser.error(f"Cannot read card database {args.cdb}: {exc}")

    if directory:
        return directory_report(args, database)

    events, turns, groups, snapshots = {}, {}, {}, {}
    turn = 0
    incomplete = False
    opener = gzip.open if args.file.suffix == ".gz" else open
    try:
        with opener(args.file, "rb") as stream:
            for line in stream:
                event = json.loads(line)
                seq, kind, data = event["seq"], event["type"], event["data"]
                if seq != len(events) + 1 and not incomplete:
                    print(f"Sequence gap at #{seq}", file=sys.stderr)
                    incomplete = True
                if seq in events:
                    raise ValueError(f"Duplicate #{seq}")
                if kind == "turn":
                    turn = data["Turn"]
                if kind == "snapshot":
                    snapshots[seq] = data
                if "requestId" in event:
                    groups.setdefault(event["requestId"], []).append(event)
                turns[seq] = turn
                events[seq] = event
    except (ValueError, KeyError, TypeError, OSError, EOFError, zlib.error) as exc:
        print(f"Read stopped after {len(events)} events: {exc}", file=sys.stderr)
        incomplete = True
    if not events:
        return 1
    last = events[next(reversed(events))]
    if events.get(1, {}).get("type") != "duel_start" or last["type"] != "duel_end":
        print("Missing duel_start or duel_end", file=sys.stderr)
        incomplete = True
    for number in (args.snapshot, args.event):
        if number is not None and number not in events:
            parser.error(f"No event #{number}")

    names = last["data"].get("cardNames", {}) if last["type"] == "duel_end" else {}
    if database:
        database.update({k: v for k, v in names.items() if v})
        names = database

    if args.snapshot is not None:
        number = args.snapshot
        request = events[number].get("requestId")
        if request:
            snap = events.get(request, {}).get("data", {}).get("snapshotId")
            title = f"Before request #{request}"
        else:
            snap = max((n for n in snapshots if n < number), default=None)
            title = "Earlier snapshot; intervening changes possible"
        if snap not in snapshots or snap >= (request or number):
            parser.error("Missing earlier snapshot")
        print(f"{title} (#{snap})")
        resolve_cards(snapshots[snap], names)
        print(json.dumps(snapshots[snap], ensure_ascii=False, indent=2))
        return int(incomplete)

    links = {}
    created = set()
    consumed = set()
    unused = {}
    materials = {}
    changed = set()
    state = None
    for n, e in events.items():
        data = e["data"]
        # A request can display a later selection even when that event is filtered out.
        if args.format != "trace":
            if e["type"] == "snapshot":
                state = data
                changed.clear()
            elif e["type"] == "request":
                materials.clear()
                for entry in data["candidates"]:
                    raw, card = entry.get("raw", {}), entry.get("card") or {}
                    if card.get("zone") != "Overlay" or not raw.get("loc", 0) & 128:
                        continue
                    index = raw.get("pos", raw.get("sseq", "?"))
                    if data["kind"] == "SelectCard":
                        index = raw.get("param", "?")
                    player = raw.get("player", raw.get("con"))
                    host = material_location(snapshots.get(data["snapshotId"]), player, raw["loc"], raw["seq"], index)
                    location = ("BOT " if player == 0 else "OPP " if player == 1 else "") + host
                    card["material"] = location
                    if card.get("cardRef"):
                        materials[card["cardRef"]] = location
            elif e["type"] in ("swap", "shuffle"):
                state = None
            elif e["type"] == "move":
                # Old summaries encoded the host zone numerically. A move can invalidate earlier slot identities.
                for prefix in ("previous", "current"):
                    loc = data.get(prefix + "Location", 0)
                    player, slot = data.get(prefix + "Controler"), data.get(prefix + "Sequence")
                    if not loc & 128:
                        changed.add((player, loc, slot if loc in (4, 8) else None))
                        continue
                    token = f"{loc}#{slot}"
                    if token not in e.get("summary", ""):
                        continue
                    zone = loc & 127
                    stale = (player, zone, slot if zone in (4, 8) else None) in changed
                    label = material_location(None if stale else state, player, loc, slot, data[prefix + "Position"])
                    if prefix == "current":
                        e["summary"] = e["summary"].rsplit(token, 1)[0] + label
                    else:
                        e["summary"] = e["summary"].replace(token, label, 1)
            resolve_cards(data, names, materials)
        if e["type"] == "preselection":
            if data["stage"] == "create" and data.get("selectionId") == n:
                created.add(n)
            if data["stage"] in ("use", "match", "discard") and data["selectionId"] in created:
                consumed.add(data["selectionId"])
            if data["stage"] == "clear":
                cleared = set(data.get("cards", []))
                cleared.update((data.get("material"), data.get("selectionId")))
                for pending in data.get("pending", {}).values():
                    cleared.update(pending)
                remaining = sorted((cleared & created) - consumed)
                if remaining:
                    unused[n] = remaining
        if isinstance(data, dict) and data.get("relatedRequestId"):
            links.setdefault(data["relatedRequestId"], set()).add(n)
        if e["type"] in ("selection", "preselection") and data.get("selectionId") in created:
            links.setdefault(e.get("requestId"), set()).add(data["selectionId"])
    chosen = set(events)
    if args.event is not None:
        chosen = set(range(args.event - args.context, args.event + args.context + 1))
        event = events[args.event]
        request = event.get("requestId")
        if not request and isinstance(event["data"], dict):
            request = event["data"].get("relatedRequestId")
        if request:
            chosen.update(e["seq"] for e in groups.get(request, []))
            chosen.update(links.get(request, set()))
            for related in list(chosen):
                item = events.get(related, {})
                if item.get("type") == "preselection":
                    chosen.update(e["seq"] for e in groups.get(item.get("requestId"), []))
            if request in events:
                chosen.add(events[request]["data"]["snapshotId"])
    if args.warnings or args.passes or args.fallbacks or args.unused:
        matches = set()
        for n, e in events.items():
            data = e["data"]
            decision = e["type"] == "decision"
            warn = e["type"] in ("warning", "error")
            fallback = (decision and data.get("source") in ("default", "default_attack", "fallback", "forced_fallback") or
                        warn and isinstance(data, dict) and data.get("code") in ("INVALID_SELECTION", "PRESELECT_MISS") or
                        e["type"] == "preselection" and data.get("stage") == "discard" or
                        e["type"] == "selection" and data.get("filled"))
            passed = decision and data.get("source") != "empty" and isinstance(data.get("value"), dict) and (
                data["value"].get("action") == "pass" or
                events.get(e.get("requestId"), {}).get("data", {}).get("kind") == "SelectEffectYn" and data["value"]["value"] == 0)
            if args.warnings and warn or args.fallbacks and fallback or args.passes and passed:
                matches.add(n)
                matches.update(item["seq"] for item in groups.get(e.get("requestId"), []))
            if args.unused and n in unused:
                matches.add(n)
                matches.update(unused[n])
        # A failed preference may have been created by a different request.
        for n in list(matches):
            item = events[n]["data"]
            if isinstance(item, dict) and item.get("selectionId") in created:
                origin = events[item["selectionId"]]
                matches.add(origin["seq"])
                matches.update(entry["seq"] for entry in groups.get(origin.get("requestId"), []))
        chosen &= matches

    rules = {r["rule"]: rule_label(r) for r in events.get(1, {}).get("data", {}).get("rules", [])}
    human = args.format == "human"
    previous = None
    for n, e in events.items():
        if n not in chosen or args.turn is not None and turns[n] != args.turn:
            continue
        if args.format == "trace":
            print(json.dumps(e, ensure_ascii=False))
            continue
        kind, data = e["type"], e["data"]
        text = e.get("summary")
        if kind == "request":
            if data["snapshotId"] not in snapshots:
                print(f"#{n} missing snapshot", file=sys.stderr)
                incomplete = True
            text = review(e, groups.get(n, []), rules, human and not (args.warnings or args.passes or args.fallbacks or args.event), names)
        elif kind == "snapshot":
            if not human or args.event or events.get(n-1, {}).get("type") == "turn":
                text = scene(data, None if human or args.event else previous)
                previous = data
        elif kind == "battle":
            if not human and data["zone"]:
                side = "BOT" if data["player"] == 0 else "OPP"
                text = f"{side} M{data['slot']} {data['attack']}/{data['defense']} flag={data['flag']}"
        elif kind == "move" and not human:
            for zone, short in ZONES.items():
                text = text.replace(zone + "#", short)
        elif kind == "summon" and not text:
            text = data["kind"] + " " + compact(data.get("cards", []))
        elif kind == "duel_end":
            text = kind + " " + compact({k: v for k, v in data.items() if k != "cardNames"})
        elif kind in ("warning", "error"):
            text = kind + " " + compact(data)
        elif kind == "duel_start":
            text = f"{data['duelId']} {data['executor']} {', '.join(filter(None, data['players']))}"
        elif kind == "preselection" and (data["stage"] == "discard" or args.event or args.fallbacks or args.warnings or args.unused):
            text = f"unused {unused[n]}" if n in unused else compact(data)
        elif kind in ("reason", "deck_trace", "shuffle") and not human:
            text = compact(data)
        elif kind == "selection" and (data.get("filled") or data.get("truncated")):
            text = compact(data)
        elif not text and kind not in ("decision", "response", "selection", "preselection", "hint", "summon",
                                       "reason", "deck_trace", "battle", "shuffle", "snapshot", "swap"):
            print(f"#{n} unknown event {kind}", file=sys.stderr)
            text = kind + " " + compact(data)
        if text:
            if kind != "duel_start" and "{card:" in text:
                text = re.sub(r"\{card:([0-9]+)\}", lambda m: names.get(m[1], m[1]), text)
            print(f"#{n} " + "".join(c if c.isprintable() else " " for c in text))
    return int(incomplete)


if __name__ == "__main__":
    sys.stdout.reconfigure(errors="backslashreplace")
    sys.exit(main())
