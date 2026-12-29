namespace baseballSimCS1
{
    /// <summary>
    /// Every tunable rate in the sim. Each is the real MLB value, so don't change one to fix the
    /// totals. Runs still come out low because the sim leaves out some ways to score: see the gaps
    /// in docs/probability-sources.md.
    /// </summary>
    internal static class Probability
    {
        // Source for every rate: MLB regular seasons 2023-2025, counted from Retrosheet play-by-play
        // by tools/real_rates.py. See docs/probability-sources.md for samples and definitions.

        /// <summary>
        /// Percent chances for a pitch thrown on one count, each rolled only when the pitch gets that far.
        /// </summary>
        /// <param name="Swing">Of all pitches.</param>
        /// <param name="Contact">Of swings; a foul tip is a miss.</param>
        /// <param name="FairBall">Of contact: put in play, caught fouls included; the rest are fouls.</param>
        /// <param name="HitByPitch">Of taken pitches; about 1% of plate appearances.</param>
        /// <param name="CalledStrike">Of taken pitches that miss the batter.</param>
        private record PitchRates(double Swing, double Contact, double FairBall, double HitByPitch, double CalledStrike);

        // Indexed by balls, then strikes, before the pitch.
        private static readonly PitchRates[,] pitchRates =
        {
            {
                new(31.7, 73.3, 48.6, 0.37, 44.5),  // 0-0
                new(49.0, 72.1, 48.9, 0.58, 21.2),  // 0-1
                new(50.6, 71.8, 48.0, 0.83, 7.2),   // 0-2
            },
            {
                new(42.9, 74.0, 49.6, 0.35, 40.9),  // 1-0
                new(54.5, 73.8, 49.3, 0.61, 24.2),  // 1-1
                new(57.4, 73.4, 48.6, 0.93, 9.2),   // 1-2
            },
            {
                new(42.1, 77.5, 50.1, 0.30, 46.6),  // 2-0
                new(57.9, 76.6, 49.9, 0.55, 30.4),  // 2-1
                new(64.2, 76.3, 49.0, 1.01, 13.4),  // 2-2
            },
            {
                new(9.3, 83.1, 51.0, 0.09, 62.9),   // 3-0
                new(54.2, 80.4, 50.7, 0.34, 39.2),  // 3-1
                new(70.4, 80.3, 50.0, 0.91, 22.1),  // 3-2
            },
        };

        // Chance on each pitch that a runner tries to steal the next base, if it is open.
        private const double stealSecondTryPct = 2.40;
        private const double stealThirdTryPct = 0.54;

        // Of those tries, how many are safe. The rest are caught stealing.
        private const double stealSecondSafePct = 78.5;
        private const double stealThirdSafePct = 82.0;

        // With runners on: chance that a pitch the batter doesn't hit gets away, as a wild pitch or a
        // passed ball. Balls get away far more often than strikes. The catcher blocks more of them
        // with a runner on 3rd, and the pitcher risks fewer.
        private const double ballGetsAwayPct = 1.51;
        private const double ballGetsAwayWithRunnerOnThirdPct = 1.21;
        private const double strikeGetsAwayPct = 0.12;

        // With runners on: chance of a balk on each pitch.
        private const double balkPct = 0.064;

        // Of fair balls, home runs included. The same on every count, as are the hit types: they do
        // change with the count, but using that wouldn't move the totals (docs/probability-sources.md).
        private const double hitPct = 32.4;

        // Hit types, rolled in this order: home runs (of all hits), doubles and triples together (of the
        // other hits), then triples (of doubles and triples).
        private const double homeRunPct = 14.0;
        private const double extraBasesPct = 24.8;
        private const double triplePct = 7.9;

        // Chance that a runner tries for one base more than the batter took, if that base is open.
        private const double firstToThirdOnSinglePct = 36.6;
        private const double secondToHomeOnSinglePct = 62.8;
        private const double firstToHomeOnDoublePct = 41.9;

        // Of those tries, how many end with the runner thrown out.
        private const double thrownOutPct = 3.5;

        // Of balls in play that aren't hits: the batter is safe at 1st. The rest are outs.
        private const double errorPct = 1.27;

        // Chance that a runner takes two bases on an error instead of one, if the second is open.
        private const double firstToThirdOnErrorPct = 44.4;
        private const double secondToHomeOnErrorPct = 39.7;

        // Of outs on a ball in play, when the situation allows it (see GetInPlayOut).
        private const double triplePlayPct = 0.1; // rare: 7 in 6,858 chances

        // Of outs on a ball in play: how many are in the air. The rest are on the ground.
        private const double airOutPct = 53.1;
        private const double airOutWhenDoublePlayPossiblePct = 52.0;

        // Double plays by kind of out. With the air rate above, they add up to 22.6% of all chances.
        private const double doublePlayInAirPct = 3.4;
        private const double doublePlayOnGroundPct = 43.5;

        // Of groundouts with a runner on 1st that aren't double plays.
        private const double forceOutPct = 55.3;
        private const double forceOutWithTwoOutsPct = 28.2;

        // Of force outs, how many are at 3rd or home when runners there are forced too. The rest are at 2nd.
        private const double forceAtThirdPct = 14.2;             // runners on 1st and 2nd
        private const double forceAtThirdWithTwoOutsPct = 21.1;
        private const double loadedForceAtThirdPct = 5.4;        // bases loaded
        private const double loadedForceAtThirdWithTwoOutsPct = 17.3;
        private const double loadedForceAtHomePct = 39.9;
        private const double loadedForceAtHomeWithTwoOutsPct = 2.2;

        // Chance that a runner moves up a base when the batter makes the only out, if the next base is
        // open. On the ground these are for runners who aren't forced; forced runners always move up.
        private const double firstToSecondInAirPct = 3.6;
        private const double secondToThirdInAirPct = 27.2;
        private const double thirdToHomeInAirPct = 60.1;
        private const double secondToThirdOnGroundPct = 68.7;
        private const double thirdToHomeOnGroundPct = 58.4;

        // How far ratings move the rates above: the change in log odds for a rating one standard deviation
        // above average. Measured from how much real players differ (docs/probability-sources.md). Log odds
        // keep every rate between 0 and 100, and let the batter's and pitcher's changes simply add up.
        private const double contactOnContact = 0.309;
        private const double contactOnFairBall = 0.071;
        private const double powerOnHit = 0.058;
        private const double powerOnExtraBases = 0.109;
        private const double powerOnHomeRun = 0.486;
        private const double eyeOnSwing = -0.212;
        private const double eyeOnCalledStrike = 0.089;
        private const double stuffOnContact = -0.220;
        private const double stuffOnFairBall = -0.076;
        private const double stuffOnHit = -0.017;
        private const double controlOnSwing = 0.064;
        private const double controlOnCalledStrike = 0.086;
        private const double controlOnHitByPitch = -0.110;

        public static bool IsSwing(Count count, Matchup matchup) =>
            Chance(Adjust(RatesOn(count).Swing,
                (matchup.Batting.Eye, eyeOnSwing), (matchup.Pitching.Control, controlOnSwing)));

        public static bool MadeContact(Count count, Matchup matchup) =>
            Chance(Adjust(RatesOn(count).Contact,
                (matchup.Batting.Contact, contactOnContact), (matchup.Pitching.Stuff, stuffOnContact)));

        public static bool IsFairBall(Count count, Matchup matchup) =>
            Chance(Adjust(RatesOn(count).FairBall,
                (matchup.Batting.Contact, contactOnFairBall), (matchup.Pitching.Stuff, stuffOnFairBall)));

        /// <summary>Rolled before each pitch, for a runner whose next base is open.</summary>
        public static bool TriesToSteal(int targetBase) => targetBase switch
        {
            2 => Chance(stealSecondTryPct),
            3 => Chance(stealThirdTryPct),
            _ => throw new ArgumentOutOfRangeException(nameof(targetBase), targetBase, null),
        };

        public static bool IsStealSafe(int targetBase) => targetBase switch
        {
            2 => Chance(stealSecondSafePct),
            3 => Chance(stealThirdSafePct),
            _ => throw new ArgumentOutOfRangeException(nameof(targetBase), targetBase, null),
        };

        /// <summary>Rolled with runners on, for a ball or a strike the batter didn't hit.</summary>
        public static bool PitchGetsAway(PitchType type, bool runnerOnThird) => type switch
        {
            PitchType.BALL => Chance(runnerOnThird ? ballGetsAwayWithRunnerOnThirdPct : ballGetsAwayPct),
            PitchType.CALLEDSTRIKE or PitchType.SWINGINGSTRIKE => Chance(strikeGetsAwayPct),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };

        /// <summary>Rolled before each pitch with runners on.</summary>
        public static bool IsBalk() => Chance(balkPct);

        public static bool IsHit(Matchup matchup) =>
            Chance(Adjust(hitPct, (matchup.Batting.Power, powerOnHit), (matchup.Pitching.Stuff, stuffOnHit)));

        /// <summary>Whether a ball in play that isn't a hit is an error instead of an out.</summary>
        public static bool IsError() => Chance(errorPct);

        public static bool IsHitByPitch(Count count, Matchup matchup) =>
            Chance(Adjust(RatesOn(count).HitByPitch, (matchup.Pitching.Control, controlOnHitByPitch)));

        public static bool IsCalledStrike(Count count, Matchup matchup) =>
            Chance(Adjust(RatesOn(count).CalledStrike,
                (matchup.Batting.Eye, eyeOnCalledStrike), (matchup.Pitching.Control, controlOnCalledStrike)));

        /// <summary>Checks for a home run, then for extra bases, then for a triple.</summary>
        public static HitType GetHitType(Matchup matchup)
        {
            if (Chance(Adjust(homeRunPct, (matchup.Batting.Power, powerOnHomeRun))))
            {
                return HitType.HOMERUN;
            }

            if (!Chance(Adjust(extraBasesPct, (matchup.Batting.Power, powerOnExtraBases))))
            {
                return HitType.SINGLE;
            }

            return Chance(triplePct) ? HitType.TRIPLE : HitType.DOUBLE;
        }

        public static bool IsThrownOut() => Chance(thrownOutPct);

        /// <summary>Rolls only for the cases where an extra base is possible.</summary>
        public static bool TriesForExtraBase(HitType type, int startBase) => (type, startBase) switch
        {
            (HitType.SINGLE, 1) => Chance(firstToThirdOnSinglePct),
            (HitType.SINGLE, 2) => Chance(secondToHomeOnSinglePct),
            (HitType.DOUBLE, 1) => Chance(firstToHomeOnDoublePct),
            _ => false,
        };

        /// <summary>Whether a runner takes two bases on an error. Only runners on 1st and 2nd can.</summary>
        public static bool TakesExtraBaseOnError(int startBase) => startBase switch
        {
            1 => Chance(firstToThirdOnErrorPct),
            2 => Chance(secondToHomeOnErrorPct),
            _ => throw new ArgumentOutOfRangeException(nameof(startBase), startBase, null),
        };

        /// <summary>
        /// Whether an out on a ball in play is in the air or on the ground, and whether it is a single
        /// out, force out, double play or triple play. A double play needs a runner on 1st and fewer
        /// than 2 outs; a triple play needs two runners on and nobody out; a force out needs a ground
        /// ball and a runner on 1st.
        /// </summary>
        public static (AtBatResult Result, OutKind Kind) GetInPlayOut(int outs, int runnerCount, bool runnerOnFirst)
        {
            bool doublePlayIsPossible = outs < 2 && runnerOnFirst;
            OutKind kind = Chance(doublePlayIsPossible ? airOutWhenDoublePlayPossiblePct : airOutPct)
                ? OutKind.AIR
                : OutKind.GROUND;

            if (outs == 0 && runnerCount >= 2 && Chance(triplePlayPct))
            {
                return (AtBatResult.TRIPLEPLAY, kind);
            }

            if (doublePlayIsPossible && Chance(kind == OutKind.AIR ? doublePlayInAirPct : doublePlayOnGroundPct))
            {
                return (AtBatResult.DOUBLEPLAY, kind);
            }

            if (kind == OutKind.GROUND && runnerOnFirst && Chance(outs == 2 ? forceOutWithTwoOutsPct : forceOutPct))
            {
                return (AtBatResult.FORCEOUT, kind);
            }

            return (AtBatResult.OUT, kind);
        }

        /// <summary>The base where the runner is out on a force out. One roll, and only if there is a choice.</summary>
        public static int GetForceBase(int outs, int forcedRunnerCount)
        {
            if (forcedRunnerCount < 2)
            {
                return 2;
            }

            bool loaded = forcedRunnerCount == 3;
            (double third, double home) = (loaded, outs == 2) switch
            {
                (false, false) => (forceAtThirdPct, 0),
                (false, true) => (forceAtThirdWithTwoOutsPct, 0),
                (true, false) => (loadedForceAtThirdPct, loadedForceAtHomePct),
                (true, true) => (loadedForceAtThirdWithTwoOutsPct, loadedForceAtHomeWithTwoOutsPct),
            };

            double roll = Rng.Random.NextDouble() * 100;
            return roll < home ? Bases.Home : roll < home + third ? 3 : 2;
        }

        /// <summary>Whether a runner who isn't forced moves up a base when the batter makes the only out.</summary>
        public static bool AdvancesOnOut(OutKind kind, int startBase) => (kind, startBase) switch
        {
            (OutKind.AIR, 1) => Chance(firstToSecondInAirPct),
            (OutKind.AIR, 2) => Chance(secondToThirdInAirPct),
            (OutKind.AIR, 3) => Chance(thirdToHomeInAirPct),
            (OutKind.GROUND, 2) => Chance(secondToThirdOnGroundPct),
            (OutKind.GROUND, 3) => Chance(thirdToHomeOnGroundPct),
            _ => throw new ArgumentOutOfRangeException(nameof(startBase), (kind, startBase), null),
        };

        private static PitchRates RatesOn(Count count) => pitchRates[count.Balls, count.Strikes];

        /// <summary>
        /// Moves a base rate, in percent, by each rating's effect on its log odds. The base rate is the
        /// average over all players, not the rate for an average one, so it is first moved a little away
        /// from 50%: varied ratings pull the average back towards 50% by about as much.
        /// </summary>
        private static double Adjust(double basePct, params ReadOnlySpan<(int Rating, double Effect)> effects)
        {
            double rate = basePct / 100;
            double change = 0;
            double variance = 0;
            foreach ((int rating, double effect) in effects)
            {
                change += effect * Rating.Deviations(rating);
                variance += effect * effect;
            }
            change += variance * (rate - 0.5);

            double odds = rate / (1 - rate) * Math.Exp(change);
            return 100 * odds / (1 + odds);
        }

        private static bool Chance(double percent) => Rng.Random.NextDouble() * 100 < percent;
    }
}
