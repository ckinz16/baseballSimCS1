#!/usr/bin/env python3
"""Counts the real MLB value of every rate in Probability.cs from Retrosheet play-by-play.

Usage: python3 tools/real_rates.py [--data DIR] [season ...]      (default: 2023 2024 2025)

Event files are downloaded into DIR (default: retrosheet-data, ignored by git) the first time.
Each rate uses the same denominator as the sim; docs/probability-sources.md explains them.

The information used here was obtained free of charge from and is copyrighted by Retrosheet.
Interested parties may contact Retrosheet at "www.retrosheet.org".
"""
import argparse
import re
import urllib.request
from collections import Counter
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

MIRROR = "https://raw.githubusercontent.com/chadwickbureau/retrosheet/master/seasons"

# Pitch codes: https://www.retrosheet.org/eventfile.htm
IN_PLAY = "XY"
FOUL = "FLR"      # L is a foul bunt
MISS = "SMQTO"    # T and O are foul tips: strike three with two strikes, so a miss in the sim
CALLED = "C"
BALL = "BP"       # P is a pitchout
HIT_BATTER = "H"
# Not counted as pitches: A and V (automatic strike/ball), I (intentional ball), N (no pitch),
# K and U (unknown), and pickoff throws and other markers.

HITS = {"S": 1, "D": 2, "T": 3, "H": 4}
HOME = 4
COUNTS = [f"{balls}-{strikes}" for balls in range(4) for strikes in range(3)]


def fetch(season, data):
    """Returns the season's event files, downloading any that are missing."""
    folder = data / str(season)
    folder.mkdir(parents=True, exist_ok=True)

    def get(name):
        path = folder / name
        if not path.exists():
            with urllib.request.urlopen(f"{MIRROR}/{season}/{name}", timeout=60) as response:
                path.write_bytes(response.read())
        return path

    teams = [line.split(",") for line in get(f"TEAM{season}").read_text().splitlines()]
    # ALS and NLS are the All-Star teams.
    names = [f"{season}{t[0]}.EV{t[1]}" for t in teams if t[0] not in ("ALS", "NLS")]
    with ThreadPoolExecutor(8) as pool:
        return list(pool.map(get, names))


def is_out(notes):
    """An X advance is an out unless its notes hold an error and no clean fielding play."""
    groups = re.findall(r"\(([^)]*)\)", notes)
    error = any(re.match(r"\d*E\d", g) for g in groups)
    return not error or any(re.match(r"\d+(/|$)", g) for g in groups)


def parse(event):
    """Returns (kind, moves): moves maps "B", 1, 2, 3 to (base, is_out) for whoever moved."""
    event = re.sub(r"[!#?]", "", event)
    play, _, advances = event.partition(".")
    # Modifiers start at the first slash outside parentheses.
    basic = re.match(r"(?:\([^)]*\)|[^/(])*", play).group()
    main, _, extra = basic.partition("+")
    moves = {}
    running = basic

    if re.match(r"(S|D|T)(\d|$)|DGR|HR|H(\d|$)", main):
        kind = main[0]
        moves["B"] = (HITS[kind], False)
        running = ""
    elif re.match(r"HP", main):
        kind, moves["B"], running = "HP", (1, False), ""
    elif re.match(r"IW?$", main):
        kind, moves["B"], running = "IW", (1, False), extra
    elif re.match(r"W$", main):
        kind, moves["B"], running = "W", (1, False), extra
    elif re.match(r"K", main):
        kind, moves["B"], running = "K", (1, True), extra
    elif main == "C":
        kind, moves["B"], running = "CI", (1, False), ""
    elif re.match(r"\d*E\d", main):
        kind, moves["B"], running = "E", (1, False), ""
    elif re.match(r"FC", main):
        kind, moves["B"], running = "FC", (1, False), ""
    elif re.match(r"\d", main):
        kind, running = "OUT", ""
        for base in re.findall(r"\(([B123])\)", main):
            moves["B" if base == "B" else int(base)] = (1 if base == "B" else int(base) + 1, True)
        if "B" not in moves:
            # Ending on a fielder means the last out was the batter; ending on (1) was a force.
            moves["B"] = (1, not main.endswith(")"))
    elif re.match(r"NP|FLE", main):
        return main[:2], {}
    else:
        kind = "RUN"

    for part in running.split(";") if running else []:
        if m := re.match(r"SB([23H])", part):
            base = HOME if m[1] == "H" else int(m[1])
            moves[base - 1] = (base, False)
        elif m := re.match(r"(?:PO)?CS([23H])(.*)", part):
            base = HOME if m[1] == "H" else int(m[1])
            moves[base - 1] = (base, is_out(m[2]))
        elif m := re.match(r"PO([123])(.*)", part):
            moves[int(m[1])] = (int(m[1]), is_out(m[2]))

    for part in advances.split(";") if advances else []:
        m = re.match(r"([B123])([-X])([123H])(.*)", part)
        start = "B" if m[1] == "B" else int(m[1])
        base = HOME if m[3] == "H" else int(m[3])
        moves[start] = (base, m[2] == "X" and is_out(m[4]))
    return kind, moves


def out_kind(event):
    """Returns "air" or "ground" for a ball in play that wasn't a hit, or None if it isn't recorded."""
    event = re.sub(r"[!#?]", "", event).partition(".")[0]
    basic = re.match(r"(?:\([^)]*\)|[^/(])*", event).group()
    modifiers = event[len(basic):].split("/")
    if any(re.match(r"B?G(\d|$|[+-])|G[DT]P", m) for m in modifiers):
        return "ground"
    if any(re.match(r"B?[PL](\d|$|[+-])|F(\d|$|[+-])|B?[FLP][DT]P|SF|IF$", m) for m in modifiers):
        return "air"
    return None


class Season:
    def __init__(self):
        self.n = Counter()

    def count_pitches(self, sequence):
        """Adds up the pitches, in total and by the count each was thrown on. Returns the last pitch's count."""
        balls = strikes = 0
        count = "0-0"
        for pitch in sequence:
            if pitch in IN_PLAY + FOUL + MISS + CALLED + BALL + HIT_BATTER + "AVIKU":
                count = f"{balls}-{strikes}"
            for name, codes in (("in_play", IN_PLAY), ("foul", FOUL), ("miss", MISS), ("called", CALLED),
                                ("ball", BALL), ("hbp_pitch", HIT_BATTER), ("automatic", "AV"), ("unknown", "KU")):
                if pitch in codes:
                    self.n[name] += 1
                    self.n[name, count] += 1
            # Automatic and intentional balls and strikes aren't pitches here, but they change the count.
            if pitch in BALL + "VI":
                balls = min(balls + 1, 3)
            elif pitch in FOUL + MISS + CALLED + "AK":
                strikes = min(strikes + 1, 2)
        return count

    def count_extra_bases(self, kind, bases, moves):
        """Mirrors Bases.AdvanceOnHit: who could try for one more base, who did, who was out."""
        n = self.n
        end = {b: moves.get(b, (b, False)) for b in bases}

        def chance(name, start, target):
            base, out = end[start]
            n[name + "_open"] += 1
            if base >= target:
                n[name + "_try"] += 1
                n[name + "_out"] += out

        if kind == "S":
            if 2 in bases:
                chance("2toH", 2, HOME)
            # 3rd is open unless the runner ahead stopped there.
            if 1 in bases and not any(end[b] == (3, False) for b in bases if b > 1):
                chance("1to3", 1, 3)
        elif kind == "D" and 1 in bases:
            chance("1toH", 1, HOME)

    def count_error(self, bases, moves):
        """Mirrors Bases.AdvanceOnError: who moved up, and who took a second base if it was open."""
        n = self.n
        end = {b: moves.get(b, (b, False)) for b in bases}
        for base in bases:
            n["error_runner"] += 1
            n["error_runner_up"] += end[base][0] > base and not end[base][1]
            # Only runners on 1st and 2nd can take two. 3rd is open unless the runner ahead stopped there.
            if base == 3 or (base == 1 and any(end[b] == (3, False) for b in bases if b > 1)):
                continue
            n["error_extra_open", base] += 1
            n["error_extra", base] += end[base][0] >= base + 2 and not end[base][1]

    def count_steals(self, new_pitches, event, bases, moves):
        """Mirrors Bases.TrySteal: on each pitch, a runner whose next base is open may try to steal it."""
        n = self.n
        pitches = sum(p in IN_PLAY + FOUL + MISS + CALLED + BALL + HIT_BATTER for p in new_pitches)
        for base in (2, 3):
            # At most one of the two is possible at a time. In a double steal, only the lead runner counts.
            if base - 1 not in bases or base in bases:
                continue
            n["steal_chance", base] += pitches
            stolen = f"SB{base}" in event
            if stolen or f"CS{base}" in event:
                n["steal_try", base] += 1
                # A runner who is safe on an error made the base, though it is scored as caught stealing.
                n["steal", base] += stolen or not moves[base - 1][1]

    def count_loose_pitches(self, new_pitches, event, kind, bases, outs, moves):
        """Mirrors Probability.PitchGetsAway and IsBalk: chances per pitch for everyone on base to move up."""
        n = self.n
        if not bases:
            return
        pitches = [p for p in new_pitches if p in IN_PLAY + FOUL + MISS + CALLED + BALL + HIT_BATTER]
        n["balk_chance"] += len(pitches)
        balk = event.startswith("BK")
        n["balk"] += balk

        def situation(pitch):
            return "strike" if pitch in MISS + CALLED else "ball, 3rd" if 3 in bases else "ball, no 3rd"

        # The sim doesn't roll on a strikeout that ends the inning.
        ends_inning = kind == "K" and outs == 2
        last = pitches[-1] if pitches else "B"
        for pitch in pitches[:-1] if ends_inning else pitches:
            if pitch in MISS + CALLED + BALL:
                n["loose_chance", situation(pitch)] += 1
        # Only plays scored as a wild pitch or passed ball, alone or with a walk or strikeout.
        got_away = re.match(r"(?:(?:K\d*|W)\+)?(WP|PB)", event)
        if got_away and not ends_inning:
            n["loose", situation(last)] += 1
            n["loose_type", got_away[1]] += 1
            n["loose_odd_pitch"] += last not in MISS + CALLED + BALL
        if (got_away and not ends_inning) or balk:
            play = "balk" if balk else "loose"
            for base in bases:
                n[play + "_runner"] += 1
                n[play + "_runner_up"] += base in moves and moves[base][0] > base and not moves[base][1]
                n[play + "_runner_two"] += base in moves and moves[base][0] > base + 1 and not moves[base][1]
            n[play + "_runs"] += sum(base == HOME and not out for base, out in moves.values())

    def count_in_play_out(self, kind, bases, outs, moves):
        """Mirrors Probability.GetInPlayOut and Bases.AdvanceOnOut for a ball in play that wasn't a hit or an error."""
        n = self.n
        out = [b for b in moves if moves[b][1]]
        dp_chance = outs < 2 and 1 in bases and len(out) < 3
        if kind is None:
            n["no_out_kind"] += 1
            return

        situation = "dp_possible" if dp_chance else "dp_impossible"
        n[situation, "kind"] += 1
        n[situation, "air"] += kind == "air"
        if dp_chance:
            n["dp_chance", kind] += 1
            n["dp", kind] += len(out) == 2
        if len(out) != 1:
            return

        def forced(base):
            return all(b in bases for b in range(1, base))

        if kind == "ground" and 1 in bases and (out == ["B"] or forced(out[0])):
            when = "2 outs" if outs == 2 else "0-1 outs"
            n["force_chance", when] += 1
            n["force", when] += out != ["B"]
            if out != ["B"] and 2 in bases:
                loaded = "loaded" if 3 in bases else "1st and 2nd"
                n["force_base", loaded, when] += 1
                n["force_base", loaded, when, out[0] + 1] += 1

        if out == ["B"] and outs < 2:
            end = {b: moves.get(b, (b, False))[0] for b in bases}
            for base in bases:
                # The next base is open unless the runner ahead stopped there.
                if any(end[b] == base + 1 for b in bases if b > base and base + 1 < HOME):
                    continue
                name = "forced" if kind == "ground" and forced(base) else base
                n["advance_open", kind, name] += 1
                n["advance", kind, name] += end[base] > base

    def count_file(self, path):
        n = self.n
        half, bases, outs, pending, auto_runner = None, set(), 0, "", None
        steal_seen = ""  # the pitches of this at-bat already passed to count_steals

        def end_half(last_of_game):
            if half is not None:
                self.count_pitches(pending)  # an at-bat cut short by a runner's out
                n["halves"] += 1
                # The last half of a game can end early on a walk-off or rain.
                if outs != 3 and not last_of_game:
                    n["bad_halves"] += 1

        for line in path.read_text(encoding="latin-1").splitlines():
            f = line.split(",")
            if f[0] == "id":
                end_half(True)
                half, bases, outs, pending, steal_seen = None, set(), 0, "", ""
                n["games"] += 1
            elif f[0] == "radj":
                # The automatic runner in extra innings. Usually listed after a no-play line of the
                # new half, but possibly before any line of it, so apply it at the next real play.
                auto_runner = int(f[2])
            elif f[0] == "play":
                if half != (f[1], f[2]):
                    end_half(False)
                    half, bases, outs, pending, steal_seen = (f[1], f[2]), set(), 0, "", ""

                kind, moves = parse(f[6])
                if kind in ("NP", "FL"):
                    pending = f[5] or pending
                    continue
                if auto_runner:
                    bases.add(auto_runner)
                    auto_runner = None

                n["bad_sequences"] += not f[5].startswith(steal_seen)
                self.count_steals(f[5][len(steal_seen):], f[6], bases, moves)
                self.count_loose_pitches(f[5][len(steal_seen):], f[6], kind, bases, outs, moves)
                steal_seen = f[5] if kind == "RUN" else ""

                if kind == "RUN":
                    pending = f[5]
                else:
                    # A sequence repeats the pitches from earlier lines of the same at-bat.
                    count = self.count_pitches(f[5])
                    pending = ""
                    # Retrosheet also records the count before the last pitch, except on some plays ("??").
                    if f[5] and f[4].isdigit():
                        n["count_checked"] += 1
                        n["bad_counts"] += count != f"{f[4][0]}-{f[4][1]}"
                    n["pa"] += 1
                    n[kind] += 1
                    in_play = kind in ("S", "D", "T", "H", "E", "FC", "OUT")
                    n["bip"] += in_play
                    if in_play and re.search("[XY]", f[5]):
                        n["bip", count] += 1
                        n[kind, count] += 1
                    elif in_play:
                        n["no_pitch_data"] += 1
                    play_outs = sum(out for _, out in moves.values())
                    if kind in HITS:
                        self.count_extra_bases(kind, bases, moves)
                        n["batter_out_on_hit"] += moves["B"][1]
                    elif in_play:
                        n["not_hit"] += 1
                    if kind == "E":
                        self.count_error(bases, moves)
                        n["runs_on_error"] += sum(base == HOME and not out for base, out in moves.values())
                    elif in_play and kind not in HITS:
                        self.count_in_play_out(out_kind(f[6]), bases, outs, moves)
                        if outs == 0 and len(bases) >= 2:
                            n["tp_chance"] += 1
                            n["tp"] += play_outs == 3
                        if outs < 2 and 1 in bases and play_outs < 3:
                            n["dp_chance"] += 1
                            n["dp"] += play_outs == 2

                runs = sum(base == HOME and not out for base, out in moves.values())
                n["runs"] += runs
                n["runs_on_" + ("hit" if kind in HITS else "free" if kind in ("W", "IW", "HP")
                                else "running" if kind == "RUN" else "other")] += runs
                bad = [b for b in moves if b != "B" and b not in bases]
                n["bad_moves"] += len(bad)
                after = {b for b in bases if b not in moves}
                after |= {base for base, out in moves.values() if not out and base < HOME}
                outs += sum(out for _, out in moves.values())
                n["steals"] += len(re.findall(r"SB[23H]", f[6]))
                n["caught_stealing"] += len(re.findall(r"CS[23H]", f[6]))
                bases = after
        end_half(True)


def pct(a, b):
    return 100 * a / b


def rates(n):
    fair = n["in_play"]
    contact = fair + n["foul"]
    swings = contact + n["miss"]
    taken = n["called"] + n["ball"] + n["hbp_pitch"]
    hits = sum(n[k] for k in HITS)
    tries = sum(n[k + "_try"] for k in ("1to3", "2toH", "1toH"))
    thrown = sum(n[k + "_out"] for k in ("1to3", "2toH", "1toH"))
    team_games = 2 * n["games"]
    pa = n["pa"]
    walks = n["W"] + n["IW"]
    return [
        ("Swing / pitches", pct(swings, swings + taken), swings + taken),
        ("Contact / swings", pct(contact, swings), swings),
        ("Fair / contact", pct(fair, contact), contact),
        ("Hit / fair", pct(hits, n["bip"]), n["bip"]),
        ("HBP / taken", pct(n["hbp_pitch"], taken), taken),
        ("Called strike / taken, not HBP", pct(n["called"], taken - n["hbp_pitch"]), taken - n["hbp_pitch"]),
        ("Single / hits", pct(n["S"], hits), hits),
        ("Double / hits", pct(n["D"], hits), hits),
        ("Triple / hits", pct(n["T"], hits), hits),
        ("Home run / hits", pct(n["H"], hits), hits),
        ("1st to 3rd tries on single", pct(n["1to3_try"], n["1to3_open"]), n["1to3_open"]),
        ("2nd to home tries on single", pct(n["2toH_try"], n["2toH_open"]), n["2toH_open"]),
        ("1st to home tries on double", pct(n["1toH_try"], n["1toH_open"]), n["1toH_open"]),
        ("Thrown out / tries", pct(thrown, tries), tries),
        ("Double play / chances", pct(n["dp"], n["dp_chance"]), n["dp_chance"]),
        ("Triple play / chances", pct(n["tp"], n["tp_chance"]), n["tp_chance"]),
        *((name, pct(n[part], n[whole]), n[whole]) for name, part, whole in (
            ("Error / in play, not a hit", "E", "not_hit"),
            ("Error, runner moves up", "error_runner_up", "error_runner"),
            ("Error, 1st takes two bases", ("error_extra", 1), ("error_extra_open", 1)),
            ("Error, 2nd takes two bases", ("error_extra", 2), ("error_extra_open", 2)),
            ("Steal of 2nd tries / pitches", ("steal_try", 2), ("steal_chance", 2)),
            ("Steal of 3rd tries / pitches", ("steal_try", 3), ("steal_chance", 3)),
            ("Steal of 2nd, safe / tries", ("steal", 2), ("steal_try", 2)),
            ("Steal of 3rd, safe / tries", ("steal", 3), ("steal_try", 3)),
            ("Gets away / balls, 3rd empty", ("loose", "ball, no 3rd"), ("loose_chance", "ball, no 3rd")),
            ("Gets away / balls, runner on 3rd", ("loose", "ball, 3rd"), ("loose_chance", "ball, 3rd")),
            ("Gets away / unhit strikes", ("loose", "strike"), ("loose_chance", "strike")),
            ("Gets away, runner moves up", "loose_runner_up", "loose_runner"),
            ("Gets away, runner moves up two", "loose_runner_two", "loose_runner"),
            ("Balk / pitches, runner on", "balk", "balk_chance"),
            ("Balk, runner moves up", "balk_runner_up", "balk_runner"),
            ("In the air, DP possible", ("dp_possible", "air"), ("dp_possible", "kind")),
            ("In the air, otherwise", ("dp_impossible", "air"), ("dp_impossible", "kind")),
            ("Double play / air chances", ("dp", "air"), ("dp_chance", "air")),
            ("Double play / ground chances", ("dp", "ground"), ("dp_chance", "ground")),
            ("Force / groundouts, 0-1 outs", ("force", "0-1 outs"), ("force_chance", "0-1 outs")),
            ("Force / groundouts, 2 outs", ("force", "2 outs"), ("force_chance", "2 outs")),
            *((f"Force at {name}, {on}, {when}", ("force_base", on, when, base), ("force_base", on, when))
              for on, base, name in (("1st and 2nd", 3, "3rd"), ("loaded", 3, "3rd"), ("loaded", HOME, "home"))
              for when in ("0-1 outs", "2 outs")),
            ("Air out, 1st moves up", ("advance", "air", 1), ("advance_open", "air", 1)),
            ("Air out, 2nd moves up", ("advance", "air", 2), ("advance_open", "air", 2)),
            ("Air out, 3rd scores", ("advance", "air", 3), ("advance_open", "air", 3)),
            ("Groundout, forced moves up", ("advance", "ground", "forced"), ("advance_open", "ground", "forced")),
            ("Groundout, 2nd moves up", ("advance", "ground", 2), ("advance_open", "ground", 2)),
            ("Groundout, 3rd scores", ("advance", "ground", 3), ("advance_open", "ground", 3)))),
        None,
        ("Runs/game", n["runs"] / team_games, team_games),
        ("Hits/game", hits / team_games, team_games),
        ("K%", pct(n["K"], pa), pa),
        ("BB%", pct(walks, pa), pa),
        ("BB% without intentional walks", pct(n["W"], pa - n["IW"]), pa - n["IW"]),
        ("HBP%", pct(n["HP"], pa), pa),
        ("PA/game", pa / team_games, team_games),
        None,
        ("Reached on error / PA", pct(n["E"], pa), pa),
        ("Reached on error/game", n["E"] / team_games, team_games),
        ("Runs/game on errors", n["runs_on_error"] / team_games, team_games),
        ("Steals/game", n["steals"] / team_games, team_games),
        ("Caught stealing/game", n["caught_stealing"] / team_games, team_games),
        ("Steals of 2nd/game, as in sim", n["steal", 2] / team_games, team_games),
        ("Steals of 3rd/game, as in sim", n["steal", 3] / team_games, team_games),
        ("Caught/game, as in sim", sum(n["steal_try", b] - n["steal", b] for b in (2, 3)) / team_games, team_games),
        ("Wild pitches/game, as in sim", n["loose_type", "WP"] / team_games, team_games),
        ("Passed balls/game, as in sim", n["loose_type", "PB"] / team_games, team_games),
        ("Balks/game", n["balk"] / team_games, team_games),
        ("Runs/game on WP and PB", n["loose_runs"] / team_games, team_games),
        ("Runs/game on balks", n["balk_runs"] / team_games, team_games),
        ("Runs/game on hits", n["runs_on_hit"] / team_games, team_games),
        ("Runs/game on walks and HBP", n["runs_on_free"] / team_games, team_games),
        ("Runs/game on outs and errors", n["runs_on_other"] / team_games, team_games),
        ("Runs/game between at-bats", n["runs_on_running"] / team_games, team_games),
    ]


def count_rates(n, count):
    """The same rates as above, for pitches thrown on one count."""
    fair, foul, miss, called, ball, hbp = (
        n[name, count] for name in ("in_play", "foul", "miss", "called", "ball", "hbp_pitch"))
    contact = fair + foul
    swings = contact + miss
    taken = called + ball + hbp
    hits = sum(n[k, count] for k in HITS)
    return [pct(swings, swings + taken), pct(contact, swings), pct(fair, contact), pct(hbp, taken),
            pct(called, called + ball), pct(hits, n["bip", count])] + [pct(n[k, count], hits) for k in HITS]


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("seasons", nargs="*", type=int, default=[2023, 2024, 2025])
    parser.add_argument("--data", type=Path, default=Path("retrosheet-data"))
    args = parser.parse_args()

    columns = []
    for season in args.seasons:
        counts = Season()
        for path in fetch(season, args.data):
            counts.count_file(path)
        columns.append((str(season), counts.n))
    if len(columns) > 1:
        columns.append(("All", sum((n for _, n in columns), Counter())))

    print(f"{'':36}" + "".join(f"{name:>10}" for name, _ in columns) + f"{'Sample':>12}")
    for rows in zip(*(rates(n) for _, n in columns)):
        if rows[0] is None:
            print()
            continue
        print(f"{rows[0][0]:36}" + "".join(f"{r[1]:10.3f}" for r in rows) + f"{rows[-1][2]:12,}")

    totals = columns[-1][1]
    print("\nBy count, all seasons (HBP: of taken pitches; Called: of taken pitches that miss the batter;")
    print("1B to HR: of hits)")
    print(f"{'Count':6}" + "".join(f"{name:>8}" for name in (
        "Swing", "Contact", "Fair", "HBP", "Called", "Hit", "1B", "2B", "3B", "HR"))
        + f"{'Pitches':>11}{'In play':>10}")
    for count in COUNTS:
        pitches = sum(totals[name, count] for name in ("in_play", "foul", "miss", "called", "ball", "hbp_pitch"))
        print(f"{count:6}" + "".join(f"{rate:8.2f}" for rate in count_rates(totals, count))
              + f"{pitches:11,}{totals['in_play', count]:10,}")

    print("\nTotals and checks (bad_halves: ended without exactly 3 outs; bad_moves: runner not on base;")
    print("bad_counts: at-bats whose last pitch isn't on the count Retrosheet gives; bad_sequences: plays whose")
    print("pitches don't start with the ones already listed for that at-bat; loose_odd_pitch: wild pitches and passed")
    print("balls whose last pitch isn't a ball or an unhit strike)")
    for key in ("games", "pa", "runs", "S", "D", "T", "H", "K", "W", "IW", "HP", "E", "tp", "dp",
                "1to3_out", "2toH_out", "1toH_out", "1to3_try", "2toH_try", "1toH_try", "batter_out_on_hit",
                "automatic", "unknown", "no_pitch_data", "no_out_kind", "halves", "bad_halves", "bad_moves",
                "count_checked", "bad_counts", "bad_sequences", "loose_odd_pitch"):
        print(f"{key:32}" + "".join(f"{n[key]:10,}" for _, n in columns))


if __name__ == "__main__":
    main()
