# Where the rates in `Probability.cs` come from

Every rate is counted from **MLB regular-season play-by-play, 2023-2025** (7,289 games, 549,479 plate
appearances). No minor league or NCAA data was needed. These are the three full seasons since the 2023 rule
changes (pitch clock, limits on the shift, larger bases).

- Source: [Retrosheet](https://www.retrosheet.org/) event files, from the
  [Chadwick Bureau mirror](https://github.com/chadwickbureau/retrosheet/tree/master/seasons):
  [2023](https://github.com/chadwickbureau/retrosheet/tree/master/seasons/2023),
  [2024](https://github.com/chadwickbureau/retrosheet/tree/master/seasons/2024),
  [2025](https://github.com/chadwickbureau/retrosheet/tree/master/seasons/2025).
  Format: [event file documentation](https://www.retrosheet.org/eventfile.htm).
- To reproduce: `python3 tools/real_rates.py` (standard library only; downloads the files the first time).

> The information used here was obtained free of charge from and is copyrighted by Retrosheet. Interested
> parties may contact Retrosheet at "www.retrosheet.org".

## Rates

| Rate | Old | 2023 | 2024 | 2025 | All | Sample | New |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Swing (of all pitches) | 48 | 47.5 | 48.0 | 47.8 | 47.76 | 2,137,533 | **47.8** |
| Contact (of swings) | 78 | 74.2 | 74.7 | 74.7 | 74.53 | 1,020,864 | **74.5** |
| Fair ball (of contact) | 54 | 49.1 | 48.9 | 49.3 | 49.10 | 760,889 | **49.1** |
| Hit (of fair balls) | 33 | 32.9 | 32.1 | 32.1 | 32.36 | 373,323 | **32.4** |
| Hit by pitch (of taken pitches) | 0.6 | 0.56 | 0.55 | 0.52 | 0.543 | 1,116,669 | **0.54** |
| Called strike (of taken pitches that miss the batter) | 32 | 31.5 | 31.7 | 31.3 | 31.49 | 1,110,609 | **31.5** |
| Single (of hits) | 65 | 63.7 | 65.0 | 65.1 | 64.61 | 120,800 | **64.6** |
| Double (of hits) | 20 | 20.1 | 19.5 | 19.3 | 19.66 | 120,800 | **19.7** |
| Triple (of hits) | 2 | 1.7 | 1.7 | 1.6 | 1.69 | 120,800 | **1.7** |
| Home run (of hits) | 13 | 14.4 | 13.7 | 14.1 | 14.05 | 120,800 | **14.0** |
| First to third on a single | 30 | 36.6 | 36.2 | 37.1 | 36.62 | 22,375 | **36.6** |
| Second to home on a single | 60 | 62.8 | 63.4 | 62.3 | 62.81 | 15,037 | **62.8** |
| First to home on a double | 40 | 42.8 | 40.6 | 42.3 | 41.92 | 7,462 | **41.9** |
| Thrown out (of those tries) | 5 | 3.6 | 3.2 | 3.7 | 3.54 | 20,766 | **3.5** |
| Double play (of chances) | 20 | 23.6 | 22.3 | 21.6 | 22.50 | 47,532 | **22.5** |
| Triple play (of chances) | 0.15 | 0.09 | 0.09 | 0.13 | 0.101 | 6,910 | **0.1** |

The triple play rate rests on only 7 plays, so it is a rough figure.

## How each is measured

The denominators match the sim's, which is why some differ from published figures with similar names.

- **Pitches** leave out intentional balls and automatic (pitch clock) balls and strikes; nobody threw those.
- **Contact**: a foul tip counts as a miss. It is strike three with two strikes, and in the sim a foul never is.
- **Fair ball** means put in play. A foul fly that is caught counts, because the sim's only other foul is a strike.
- **Hit** is hits over all balls in play, home runs, bunts and sacrifices included. Reaching on an error or a
  fielder's choice is not a hit. This is not BABIP, which leaves out home runs.
- **Extra bases**: a try is a runner who reached the extra base or was out there. First to third counts only when
  the runner ahead did not stop at third, as in `Bases.AdvanceOnHit`.
- **Thrown out** pools the three kinds of try, as the sim does. Separately they are 3.1% (first to third),
  3.1% (second to home) and 6.2% (first to home).
- **Double play**: balls in play that were not hits, with a runner on first and fewer than two outs, where exactly
  two outs were made. Most are grounders, but lineouts and flyouts that double off a runner count too.
- **Triple play**: balls in play that were not hits, with nobody out and at least two runners on.

## Checks on the counting

- Every half-inning except the last of each game (which a walk-off can cut short) ends on exactly three outs,
  out of 129,678 in all, and no play moves a runner who isn't on base.
- 2023 and 2024 strikeouts (8.61, 8.48) and walks (3.25, 3.07) per team per game match the
  [AP's published averages](https://ca.sports.yahoo.com/news/record-low-26-complete-games-173749514.html).

## Targets for `--averages`, and the gaps

Targets are per team, from the same games. Sim results are from `-- 1 5000 --averages`.

| Total | MLB 2023 | MLB 2024 | MLB 2025 | **Target** | Sim, old rates | Sim, real rates |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Runs/game | 4.62 | 4.39 | 4.45 | **4.49** | 3.82 | 3.46 |
| Hits/game | 8.40 | 8.20 | 8.26 | **8.29** | 8.64 | 7.70 |
| K% | 22.7 | 22.6 | 22.2 | **22.5** | 22.6 | 27.1 |
| BB% | 8.6 | 8.2 | 8.4 | **8.4** | 8.7 | 9.9 |
| HBP% | 1.15 | 1.11 | 1.05 | **1.1** | 1.1 | 1.0 |

BB% includes intentional walks, which the sim doesn't have; without them it is 8.1.

The real rates move most totals further from MLB. The old rates hit the K% and BB% targets only because contact
and fair balls were set too high.

**Strikeouts, walks and hits: the sim ignores the count.** Real players don't:

| Count | Swing | Contact | Called strike |
| --- | ---: | ---: | ---: |
| 0-0 | 31.8 | 73.3 | 44.5 |
| 3-0 | 9.3 | 83.1 | 62.9 |
| 0-2 | 50.6 | 71.8 | 7.2 |
| 3-2 | 70.4 | 80.3 | 22.1 |

Working out an at-bat from this same data gives 27.1% strikeouts and 10.1% walks with one set of rates for every
count, but **22.5% and 8.4% with separate rates for each count**, which are the MLB figures. (This check includes
automatic balls and strikes, so its walk rate is slightly above the sim's. It was a one-off calculation using the
parser in `tools/real_rates.py`; the script itself doesn't print rates by count.) More strikeouts and walks leave fewer
balls in play, which is why hits are low too.

**Runs** are low partly for the same reason, and partly because the sim leaves out ways to score. Of MLB's 4.49
runs a game, about 0.53 score on outs, errors and fielder's choices, and 0.07 between at-bats (steals, wild
pitches and so on). The sim scores on outs only during a double play, and has no errors, steals or wild pitches.
