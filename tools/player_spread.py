#!/usr/bin/env python3
"""Measures how much real MLB batters and pitchers differ on each rate that player ratings change.

Usage: python3 tools/player_spread.py [--data DIR] [season ...]      (default: 2023 2024 2025)

Prints the standard deviation between players of each rate, in log odds and with luck taken out, and how
the rates go together. docs/probability-sources.md explains the method. Uses the same event files as
real_rates.py.

The information used here was obtained free of charge from and is copyrighted by Retrosheet.
Interested parties may contact Retrosheet at "www.retrosheet.org".
"""
import argparse
from collections import Counter, defaultdict
from concurrent.futures import ProcessPoolExecutor
from math import sqrt
from pathlib import Path

from real_rates import BALL, CALLED, FOUL, HIT_BATTER, HITS, IN_PLAY, MISS, fetch, parse

RATES = ("swing", "contact", "fair", "hbp", "called", "hit", "homer", "extra")
# Per plate appearance. The sim doesn't roll these; they check that the ratings add up to realistic players.
RESULTS = ("K/PA", "BB/PA", "HR/PA")


def pitch_trials(sequence):
    """Yields (rate, count, happened) for every roll the sim would make on these pitches."""
    balls = strikes = 0
    for pitch in sequence:
        count = (balls, strikes)
        if pitch in IN_PLAY + FOUL + MISS:
            yield "swing", count, True
            yield "contact", count, pitch not in MISS
            if pitch not in MISS:
                yield "fair", count, pitch in IN_PLAY
        elif pitch in CALLED + BALL + HIT_BATTER:
            yield "swing", count, False
            yield "hbp", count, pitch in HIT_BATTER
            if pitch not in HIT_BATTER:
                yield "called", count, pitch in CALLED
        # The same count changes as Season.count_pitches in real_rates.py.
        if pitch in BALL + "VI":
            balls = min(balls + 1, 3)
        elif pitch in FOUL + MISS + CALLED + "AK":
            strikes = min(strikes + 1, 2)


def count_file(path):
    """Returns a Counter of (role, player, half, rate, count, happened). Plate appearances alternate halves."""
    n = Counter()
    half = 0
    pitchers = {}
    for line in path.read_text(encoding="latin-1").splitlines():
        f = line.split(",")
        if f[0] in ("start", "sub") and f[-1].strip() == "1":
            pitchers[f[-3]] = f[1]
        elif f[0] == "play":
            kind, _ = parse(f[6])
            # The next line of the same at-bat repeats these pitches.
            if kind in ("NP", "FL", "RUN"):
                continue
            trials = list(pitch_trials(f[5]))
            # The sim uses one set of these for every count.
            if kind in ("S", "D", "T", "H", "E", "FC", "OUT"):
                trials.append(("hit", None, kind in HITS))
            if kind in HITS:
                trials.append(("homer", None, kind == "H"))
                if kind != "H":
                    trials.append(("extra", None, kind != "S"))
            if kind != "IW":
                trials += (("K/PA", None, kind == "K"), ("BB/PA", None, kind == "W"), ("HR/PA", None, kind == "H"))
            pitcher = pitchers["1" if f[2] == "0" else "0"]
            for trial in trials:
                n["batter", f[3], half, *trial] += 1
                n["pitcher", pitcher, half, *trial] += 1
            half = 1 - half
    return n


def season_spread(files, pool):
    """Returns {(role, rate): {player: [first half, second half]}}, each half as [extra successes, weight]."""
    n = sum(pool.map(count_file, files), Counter())
    league = Counter()
    for (role, _, _, rate, count, happened), k in n.items():
        if role == "batter":
            league[rate, count, happened] += k

    # Compared with the league on the same counts, so a player isn't credited for the counts they reach.
    result = defaultdict(lambda: defaultdict(lambda: [[0.0, 0.0], [0.0, 0.0]]))
    for (role, player, half, rate, count, happened), k in n.items():
        p = league[rate, count, True] / (league[rate, count, True] + league[rate, count, False])
        entry = result[role, rate][player][half]
        entry[0] += k * (happened - p)
        entry[1] += k * p * (1 - p)
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("seasons", nargs="*", type=int, default=[2023, 2024, 2025])
    parser.add_argument("--data", type=Path, default=Path("retrosheet-data"))
    args = parser.parse_args()

    with ProcessPoolExecutor() as pool:
        seasons = [season_spread(fetch(season, args.data), pool) for season in args.seasons]

    def covariance(role, a, b, chosen):
        """Between players, of the log odds of two rates. Players count by how much they played."""
        top = bottom = 0.0
        for season in chosen:
            for player, a_halves in season[role, a].items():
                b_halves = season[role, b].get(player)
                if b_halves is None:
                    continue
                # Extra successes are about weight * (the player's log odds minus the league's). Luck in one
                # half has nothing to do with luck in the other, so multiplying across halves cancels it out.
                for half in (0, 1):
                    (extra_a, weight_a), (extra_b, weight_b) = a_halves[half], b_halves[1 - half]
                    top += extra_a * extra_b
                    bottom += weight_a * weight_b
        return top / bottom

    for role in ("batter", "pitcher"):
        spread = {rate: sqrt(max(covariance(role, rate, rate, seasons), 0)) for rate in RATES + RESULTS}
        print(f"{role}s: standard deviation in log odds, then correlations over all seasons")
        print(f"{'':9}" + "".join(f"{s:>8}" for s in args.seasons) + f"{'All':>8} |"
              + "".join(f"{rate:>8}" for rate in RATES))
        for rate in RATES + RESULTS:
            by_season = [sqrt(max(covariance(role, rate, rate, [s]), 0)) for s in seasons]
            print(f"{rate:9}" + "".join(f"{sd:8.3f}" for sd in by_season + [spread[rate]]) + " |"
                  + "".join(f"{covariance(role, rate, b, seasons) / (spread[rate] * spread[b]):8.2f}"
                            if spread[rate] * spread[b] else f"{'-':>8}" for b in RATES))
        print()


if __name__ == "__main__":
    main()
