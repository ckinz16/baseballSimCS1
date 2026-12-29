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

"Old" is the value before BBCS-20 and "New" is the overall MLB rate. The sim uses the overall rate for every row
except the first three, hit by pitch and called strike, which it [looks up by count](#pitch-rates-by-count).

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
| Double play (of chances) | 20 | 23.8 | 22.4 | 21.7 | 22.63 | 47,252 | **22.6** |
| Triple play (of chances) | 0.15 | 0.09 | 0.09 | 0.13 | 0.102 | 6,858 | **0.1** |

The triple play rate rests on only 7 plays, so it is a rough figure.

The sim doesn't use the overall double play rate directly. It gets there from the rates by kind of out, below.

## Outs on a ball in play

Added in BBCS-22. Before it, runners moved on an out only during a double play. BBCS-23 took errors out of these
samples, and out of the double and triple play rates above, because the sim now rolls for an error first.

| Rate | 2023 | 2024 | 2025 | All | Sample | Sim |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| In the air, double play possible | 51.6 | 52.0 | 52.3 | 51.99 | 47,250 | **52.0** |
| In the air, otherwise | 52.3 | 53.4 | 53.7 | 53.13 | 202,063 | **53.1** |
| Double play (of chances in the air) | 3.5 | 3.2 | 3.5 | 3.39 | 24,565 | **3.4** |
| Double play (of chances on the ground) | 45.3 | 43.3 | 41.7 | 43.47 | 22,685 | **43.5** |
| Force out (of groundouts), 0-1 outs | 57.5 | 56.1 | 52.5 | 55.31 | 11,743 | **55.3** |
| Force out (of groundouts), 2 outs | 28.9 | 28.6 | 27.2 | 28.24 | 13,449 | **28.2** |
| Force out is at 3rd, runners on 1st and 2nd, 0-1 outs | 15.3 | 13.6 | 13.7 | 14.23 | 1,434 | **14.2** |
| Force out is at 3rd, runners on 1st and 2nd, 2 outs | 21.1 | 22.9 | 19.2 | 21.09 | 958 | **21.1** |
| Force out is at 3rd, bases loaded, 0-1 outs | 9.2 | 4.6 | 1.6 | 5.39 | 594 | **5.4** |
| Force out is at 3rd, bases loaded, 2 outs | 21.3 | 11.9 | 17.0 | 17.30 | 370 | **17.3** |
| Force out is at home, bases loaded, 0-1 outs | 35.5 | 39.7 | 45.4 | 39.90 | 594 | **39.9** |
| Force out is at home, bases loaded, 2 outs | 1.9 | 3.7 | 0.9 | 2.16 | 370 | **2.2** |
| In the air: 1st to 2nd | 3.7 | 3.6 | 3.4 | 3.56 | 18,805 | **3.6** |
| In the air: 2nd to 3rd | 27.7 | 26.5 | 27.3 | 27.17 | 12,371 | **27.2** |
| In the air: 3rd to home | 57.7 | 61.0 | 61.6 | 60.07 | 6,233 | **60.1** |
| Groundout: forced runner moves up | 99.6 | 99.7 | 99.8 | 99.72 | 7,016 | **always** |
| Groundout: 2nd to 3rd, not forced | 66.4 | 69.8 | 70.0 | 68.75 | 6,246 | **68.7** |
| Groundout: 3rd to home, not forced | 56.4 | 60.9 | 57.8 | 58.36 | 2,286 | **58.4** |

**Double plays depend on the kind of out**, because they are 13 times as likely on the ground. The two rates and the
air rate for those chances add up to the overall 22.6%.

These differ from the starting numbers in BBCS-22, which counted every runner. Here a runner counts only when the
next base is open, because the sim rolls only then, and forced runners on groundouts are counted separately.

The sim simplifies three things:

- On a force out, every other runner moves up a base.
- A double play in the air always doubles off the runner on 1st, and any other runner stays put.
- Runners move up one base at most.

## Errors

Added in BBCS-23. A ball in play that isn't a hit is first checked for an error; otherwise it is an out.

| Rate | 2023 | 2024 | 2025 | All | Sample | Sim |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Error (of balls in play that aren't hits) | 1.29 | 1.32 | 1.20 | 1.27 | 252,523 | **1.27** |
| Runner moves up at least one base | 95.8 | 94.9 | 93.0 | 94.65 | 1,439 | **always** |
| 1st to 3rd, if 3rd is open | 46.1 | 47.3 | 39.2 | 44.38 | 489 | **44.4** |
| 2nd to home | 36.8 | 41.7 | 40.8 | 39.69 | 572 | **39.7** |

The batter is safe at 1st and nobody is out. Every runner moves up one base, and a runner on 1st or 2nd may take a
second one. The result is close to MLB, per team per game: 0.22 errors in both, and 0.035 runs scoring on them
against 0.036.

The sim simplifies three things:

- The batter always stops at 1st. In MLB 17% go further.
- Runners never hold, and nobody is thrown out. In MLB an out is made on 0.6% of these plays.
- No runner scores from 1st.

Errors that only give a runner an extra base, such as a bad throw after a hit, are not in the sim.

## Steals

Added in BBCS-24. Before each pitch, a runner on 1st or 2nd may try to steal the next base if it is open.

| Rate | 2023 | 2024 | 2025 | All | Sample | Sim |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Tries to steal 2nd (of pitches with a runner on 1st, 2nd open) | 2.28 | 2.50 | 2.43 | 2.40 | 461,441 | **2.40** |
| Tries to steal 3rd (of pitches with a runner on 2nd, 3rd open) | 0.57 | 0.55 | 0.51 | 0.54 | 312,725 | **0.54** |
| Safe at 2nd (of tries) | 79.4 | 78.8 | 77.5 | 78.54 | 11,078 | **78.5** |
| Safe at 3rd (of tries) | 84.4 | 82.7 | 78.5 | 82.02 | 1,702 | **82.0** |

Results per team per game, counting only the steals the sim has (sim: 20,000 games from seed 1):

| | MLB | Sim |
| --- | ---: | ---: |
| Steals of 2nd | 0.60 | 0.65 |
| Steals of 3rd | 0.10 | 0.10 |
| Caught stealing | 0.18 | 0.20 |

MLB's full totals are 0.72 and 0.19, with steals of home and the second runner of a double steal included.

Steals of 2nd are high because the sim has more chances, not a higher rate: 33.8 pitches per team per game with a
runner on 1st and 2nd open, against MLB's 31.7. It was 34.9 before BBCS-25 added wild pitches, passed balls and balks,
and 34.3 before BBCS-26 shortened extra innings. Part of the rest is probably that the sim has no pickoffs.

The sim simplifies two things:

- The chance is the same whatever the count, outs and score.
- A runner who steals a base stops there, and an error on the throw never gives them another.

## Wild pitches, passed balls and balks

Added in BBCS-25. With runners on, a pitch the batter doesn't hit may get away, and before each pitch there may be a
balk. Either way every runner moves up one base.

| Rate | 2023 | 2024 | 2025 | All | Sample | Sim |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Gets away (of balls), 3rd empty | 1.59 | 1.50 | 1.46 | 1.51 | 255,328 | **1.51** |
| Gets away (of balls), runner on 3rd | 1.22 | 1.21 | 1.18 | 1.21 | 71,674 | **1.21** |
| Gets away (of called and swinging strikes) | 0.12 | 0.12 | 0.11 | 0.12 | 230,605 | **0.12** |
| Runner moves up when it gets away | 96.6 | 96.0 | 96.4 | 96.33 | 6,730 | **always** |
| Balk (of pitches) | 0.067 | 0.065 | 0.060 | 0.064 | 915,453 | **0.064** |
| Runner moves up on a balk | 100 | 100 | 100 | 100 | 765 | **always** |

Wild pitches and passed balls share these rates, because they do the same thing in the sim. Balls and strikes don't:
a ball is about 13 times as likely to get away.

Results per team per game, counting only the plays the sim has (sim: 20,000 games from seed 1):

| | MLB | Sim |
| --- | ---: | ---: |
| Wild pitches and passed balls | 0.34 | 0.35 |
| Runs scoring on them | 0.054 | 0.065 |
| Balks | 0.040 | 0.040 |
| Runs scoring on balks | 0.007 | 0.009 |

The sim simplifies two things:

- Runners always move up exactly one base. In MLB 3.7% stay put or are thrown out, and 1.3% take two bases.
- The batter never reaches 1st on a third strike that gets away. Nothing is rolled on a strikeout that ends the inning.

## Extra innings

Added in BBCS-26. Every half-inning from the 10th on starts with a runner on 2nd: the player just before its first
batter in the order. This is a rule, not a rate, so nothing is rolled for it.

Sim results are from 20,000 games from seed 1:

| | MLB | Sim before | Sim |
| --- | ---: | ---: | ---: |
| Extra innings per tied game | 1.4 | 2.27 | 1.40 |
| Games tied after nine innings | 8.6% | 10.4% | 10.4% |
| Half-innings per game | 17.8 | 18.1 | 17.9 |

The length of extra innings now matches MLB. The gap that remains is that more games are tied after nine innings,
which the runner can't change.

## Player ratings

Added in BBCS-13. Batters have contact, power and eye; pitchers have stuff and control. Each is from 20 to 80, rolled
from a bell curve with an average of 50 and a standard deviation (SD) of 10. Ratings move the rates in this file, which
stay the averages over all players.

The effects come from how much real players differ, 2023-2025, counted by `python3 tools/player_spread.py`. "Spread" is
the SD between players, in log odds. "Effect" is what one SD of the rating (10 points) does in the sim.

| Rate | Batters' spread | Batter effect | Pitchers' spread | Pitcher effect |
| --- | ---: | ---: | ---: | ---: |
| Swing | 0.212 | eye **-0.212** | 0.107 | control **+0.064** |
| Contact | 0.309 | contact **+0.309** | 0.220 | stuff **-0.220** |
| Fair ball | 0.131 | contact **+0.071** | 0.129 | stuff **-0.076** |
| Hit by pitch | 0.620 | none | 0.406 | control **-0.110** |
| Called strike | 0.164 | eye **+0.089** | 0.136 | control **+0.086** |
| Hit (of fair balls) | 0.109 | power **+0.058** | 0.064 | stuff **-0.017** |
| Home run (of hits) | 0.486 | power **+0.486** | 0.205 | none |
| Double or triple (of other hits) | 0.168 | power **+0.109** | 0.138 | none |

- **Contact, power, eye and stuff** each have one main rate (contact, home run, swing and contact) and get its full
  spread. On another rate they get its spread times its correlation with the main one. For example, batters' hit rate
  and home run rate correlate at 0.53, and 0.53 x 0.109 = 0.058.
- **Control** is about walks, which no single rate decides, so it uses each rate's correlation with walks per plate
  appearance: -0.60 for swings, -0.63 for called strikes and 0.27 for hit by pitch.
- **Log odds** keep every rate between 0 and 100%, and let the batter's and pitcher's effects add up.
- **Averages**: varied players pull an average towards 50%, so `Probability.Adjust` first moves the base rate away
  from 50% by about as much.

How the spread is measured: each player is compared with the league on the same counts, one season at a time, and
players count by how much they played. Every player's plate appearances are split into two halves, and only what shows
up in both counts, so luck cancels out. A plate appearance with two pitchers goes to the last one.

What one rating does with the others at 50 (250,000 plate appearances each, so the last digit is rough):

| | K% at 40 / 50 / 60 | BB% at 40 / 50 / 60 | HR% at 40 / 50 / 60 |
| --- | ---: | ---: | ---: |
| Contact | 27.9 / 22.0 / 17.3 | 8.5 / 8.2 / 7.8 | 2.6 / 2.9 / 3.1 |
| Power | 22.0 / 22.1 / 22.0 | 8.1 / 8.0 / 8.2 | 1.8 / 2.9 / 4.5 |
| Eye | 21.4 / 21.9 / 23.0 | 6.0 / 8.2 / 10.6 | 3.0 / 2.9 / 2.7 |
| Stuff | 18.4 / 22.0 / 26.4 | 7.8 / 8.2 / 8.3 | 3.1 / 2.9 / 2.7 |
| Control | 21.3 / 22.1 / 22.7 | 9.6 / 8.0 / 6.8 | 2.9 / 2.9 / 2.9 |

Nothing sets the spread of results per plate appearance directly, so it is a check on the whole. In log odds:

| | Batters, MLB | Batters, sim | Pitchers, MLB | Pitchers, sim |
| --- | ---: | ---: | ---: | ---: |
| Strikeouts | 0.323 | 0.30 | 0.248 | 0.24 |
| Walks | 0.338 | 0.30 | 0.250 | 0.20 |
| Home runs | 0.434 | 0.48 | 0.196 | 0.08 |

The sim simplifies three things:

- Ratings are independent. In MLB power hitters make less contact (their correlation is -0.58).
- Pitchers barely differ in home runs. Neither stuff nor control goes with them, so it would take a third rating.
- Ratings change only the pitch and the hit. Steals, errors, extra bases and kinds of out are the same for everyone.

## Pitch rates by count

The sim uses these five rates, rounded, for a pitch thrown on each count. The denominators are the same as in the
table above; "HBP" is hit by pitch.

| Count | Swing | Contact | Fair ball | HBP | Called strike | Pitches |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 0-0 | 31.74 | 73.31 | 48.58 | 0.37 | 44.54 | 548,453 |
| 0-1 | 49.01 | 72.07 | 48.93 | 0.58 | 21.24 | 278,268 |
| 0-2 | 50.60 | 71.82 | 47.97 | 0.83 | 7.17 | 145,487 |
| 1-0 | 42.90 | 73.98 | 49.58 | 0.35 | 40.90 | 207,311 |
| 1-1 | 54.45 | 73.78 | 49.26 | 0.61 | 24.16 | 215,468 |
| 1-2 | 57.39 | 73.37 | 48.61 | 0.93 | 9.22 | 209,478 |
| 2-0 | 42.13 | 77.51 | 50.07 | 0.30 | 46.63 | 69,554 |
| 2-1 | 57.92 | 76.56 | 49.86 | 0.55 | 30.37 | 110,516 |
| 2-2 | 64.18 | 76.34 | 49.02 | 1.01 | 13.44 | 178,289 |
| 3-0 | 9.29 | 83.11 | 51.03 | 0.09 | 62.94 | 21,302 |
| 3-1 | 54.25 | 80.38 | 50.69 | 0.34 | 39.25 | 45,458 |
| 3-2 | 70.36 | 80.34 | 50.00 | 0.91 | 22.08 | 107,949 |

### Hit rate and hit types by count

These change with the count too, but the sim uses one set for every count.

| Count | Hit (of fair balls) | Single | Double | Triple | Home run | In play |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 0-0 | 33.10 | 62.64 | 20.11 | 1.64 | 15.61 | 61,989 |
| 0-1 | 31.74 | 67.13 | 19.15 | 1.51 | 12.21 | 48,095 |
| 0-2 | 31.04 | 70.63 | 18.44 | 1.80 | 9.13 | 25,363 |
| 1-0 | 33.61 | 60.30 | 21.07 | 1.67 | 16.97 | 32,620 |
| 1-1 | 32.36 | 64.35 | 20.35 | 1.63 | 13.67 | 42,645 |
| 1-2 | 31.35 | 70.47 | 17.27 | 1.58 | 10.68 | 42,872 |
| 2-0 | 33.58 | 56.12 | 22.24 | 1.89 | 19.75 | 11,372 |
| 2-1 | 32.70 | 62.36 | 20.10 | 1.83 | 15.71 | 24,434 |
| 2-2 | 31.51 | 66.89 | 19.36 | 1.80 | 11.94 | 42,821 |
| 3-0 | 38.66 | 46.30 | 20.06 | 1.85 | 31.79 | 839 |
| 3-1 | 34.00 | 57.59 | 20.47 | 1.73 | 20.21 | 10,047 |
| 3-2 | 32.74 | 62.22 | 19.92 | 1.82 | 16.04 | 30,506 |

Batters hit for more power when ahead: home runs are 9% of hits on 0-2 and 20% on 3-1. (3-0 is higher still, but
rests on only 839 balls in play.) The hit rate itself mostly stays between 31% and 34%.

**It doesn't matter for the totals.** The sim now puts balls in play on about the same mix of counts as MLB, so the
differences average out. A trial that looked these up by count as well gave the same runs (3.74) and nearly the same
hits (8.45 against 8.46) over 100,000 games. It would only matter for something that looks at single counts, or that
changes how often players reach each count. Player ratings do that a little, but this trial was before they were added.

## How each is measured

The denominators match the sim's, which is why some differ from published figures with similar names.

- **Pitches** leave out intentional balls and automatic (pitch clock) balls and strikes; nobody threw those.
- **Count** is the count before the pitch. Automatic and intentional balls and strikes change it, though they are
  not pitches.
- **Contact**: a foul tip counts as a miss. It is strike three with two strikes, and in the sim a foul never is.
- **Fair ball** means put in play. A foul fly that is caught counts, because the sim's only other foul is a strike.
- **Hit** is hits over all balls in play, home runs, bunts and sacrifices included. Reaching on an error or a
  fielder's choice is not a hit. This is not BABIP, which leaves out home runs.
- **Extra bases**: a try is a runner who reached the extra base or was out there. First to third counts only when
  the runner ahead did not stop at third, as in `Bases.AdvanceOnHit`.
- **Thrown out** pools the three kinds of try, as the sim does. Separately they are 3.1% (first to third),
  3.1% (second to home) and 6.2% (first to home).
- **Double play**: balls in play that were not hits or errors, with a runner on first and fewer than two outs, where exactly
  two outs were made. Most are grounders, but lineouts and flyouts that double off a runner count too.
- **Triple play**: balls in play that were not hits or errors, with nobody out and at least two runners on.
- **In the air** covers fly balls, line drives and popups, bunts included; the rest are on the ground. It is out of
  balls in play that were not hits or errors, fielder's choices included, because the sim makes them all outs. Six
  plays with no recorded kind are left out.
- **Error**: plays Retrosheet scores as the batter reaching on an error. A dropped third strike, or an error on a
  hit or after an out, doesn't count.
- **Two bases on an error**: a runner who was safe at least two bases on. 3rd is open unless the runner ahead
  stopped there.
- **Steal tries** are per pitch, because the sim rolls before each one. Tries include runners picked off while
  heading for the next base, which are scored as caught stealing; other pickoffs don't count. In a double steal only
  the lead runner counts, since the other's next base wasn't open.
- **Safe on a steal** includes the few runners who were safe on an error, though they are scored as caught stealing.
- **Gets away**: plays scored as a wild pitch or passed ball, alone or along with a walk or strikeout, out of balls,
  called strikes and swinging strikes with a runner on. The last pitch before the play decides whether it was a ball or
  a strike. Third strikes with two outs are left out of both sides, because the sim doesn't roll on them, and so are the
  few wild pitches scored as part of a steal.
- **Balk** is per pitch with a runner on, because the sim rolls before each one.
- **Force out**: with a runner on 1st, plays on the ground with exactly one out, made by either the batter or a
  forced runner. The rate is how many were the runner. The rest are at 2nd when they aren't at 3rd or home.
- **Moving up on an out**: the batter made the only out, with fewer than two outs before it. The next base is open
  unless the runner ahead stopped there.

## Checks on the counting

- Every half-inning except the last of each game (which a walk-off can cut short) ends on exactly three outs,
  out of 129,678 in all, and no play moves a runner who isn't on base.
- 2023 and 2024 strikeouts (8.61, 8.48) and walks (3.25, 3.07) per team per game match the
  [AP's published averages](https://ca.sports.yahoo.com/news/record-low-26-complete-games-173749514.html).

- For all 549,479 plate appearances, the count worked out from the pitches matches the one Retrosheet records.

## Targets for `--averages`, and the gaps

Targets are per team, from the same games. Sim results are from `-- 1 5000 --averages`.

| Total | MLB 2023 | MLB 2024 | MLB 2025 | **Target** | Sim, old rates | Sim, one set of real rates | Sim, real rates by count | Sim, runners advance on outs | Sim, errors | Sim, steals | Sim, wild pitches and balks | Sim, automatic runner | Sim, player ratings |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Runs/game | 4.62 | 4.39 | 4.45 | **4.49** | 3.82 | 3.46 | 3.73 | 4.06 | 4.23 | 4.25 | 4.37 | 4.41 | 4.40 |
| Hits/game | 8.40 | 8.20 | 8.26 | **8.29** | 8.64 | 7.70 | 8.46 | 8.46 | 8.55 | 8.47 | 8.45 | 8.37 | 8.34 |
| K% | 22.7 | 22.6 | 22.2 | **22.5** | 22.6 | 27.1 | 22.6 | 22.5 | 22.6 | 22.5 | 22.6 | 22.7 | 22.7 |
| BB% | 8.6 | 8.2 | 8.4 | **8.4** | 8.7 | 9.9 | 8.2 | 8.2 | 8.1 | 8.1 | 8.2 | 8.2 | 8.4 |
| HBP% | 1.15 | 1.11 | 1.05 | **1.1** | 1.1 | 1.0 | 1.1 | 1.1 | 1.1 | 1.1 | 1.1 | 1.1 | 1.1 |

**Strikeouts and walks** match. BB% includes intentional walks, which the sim doesn't have; without them the target
is 8.1, and the sim gave 8.1 over 100,000 games before player ratings and gives 8.4 with them. With one set of rates for every count (BBCS-20) strikeouts and
walks were both too high, because real batters swing more, and pitchers throw fewer called strikes, with two strikes.

**Hits** are slightly high because the sim's games are longer, not because batters hit better: hits per plate
appearance are 22.1% against MLB's 22.0%. The sim plays 17.9 half-innings a game against MLB's 17.8, because 10.4% of
its games are tied after nine innings against 8.6%. Before BBCS-26 it was 18.1, with no automatic runner to end
[extra innings](#extra-innings) sooner.

**Runs** are low because the sim leaves out ways to score. Of MLB's 4.49 runs a game, about 0.53 score on outs,
errors and fielder's choices, and 0.07 between at-bats (steals, wild pitches and so on). The sim now scores 0.41 on
outs (BBCS-22), 0.03 on errors (BBCS-23) and 0.07 on wild pitches, passed balls and balks (BBCS-25). Errors add 0.15 runs a game in all
(4.06 to 4.21 over 100,000 games), mostly from the extra baserunner and the lost out.

Steals (BBCS-24) leave runs unchanged at 4.21 over 100,000 games: the extra bases and the outs from being caught
roughly cancel out. Hits drop from 8.51 to 8.45, because an out on the bases ends some innings sooner.

Wild pitches, passed balls and balks (BBCS-25) add 0.11 runs a game over 100,000 games, from 4.21 to 4.32. About 0.07
score directly, and the rest comes from runners being in better positions. Hits stay at 8.45.

The automatic runner (BBCS-26) adds 0.05 runs a game over 100,000 games, from 4.32 to 4.37. Extra half-innings score
more, 0.99 runs against 0.43, but there are fewer of them. Hits drop from 8.45 to 8.37, because games are shorter.

Player ratings (BBCS-13) barely move the totals over 100,000 games: runs go from 4.37 to 4.39, hits from 8.37 to 8.33,
K% from 22.6 to 22.8 and BB% from 8.1 to 8.4. The base rates by count already include real players' differences, such as
two-strike counts having more hitters who strike out, and ratings add some of that a second time.
