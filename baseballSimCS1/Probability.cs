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

        // Of fair balls, home runs included. The same on every count, as are the hit types: they do
        // change with the count, but using that wouldn't move the totals (docs/probability-sources.md).
        private const double hitPct = 32.4;

        // Relative weights: they don't have to add up to 100.
        private static readonly (HitType Type, double Weight)[] hitTypeWeights =
        {
            (HitType.SINGLE, 64.6),
            (HitType.DOUBLE, 19.7),
            (HitType.TRIPLE, 1.7),
            (HitType.HOMERUN, 14.0),
        };

        // Chance that a runner tries for one base more than the batter took, if that base is open.
        private const double firstToThirdOnSinglePct = 36.6;
        private const double secondToHomeOnSinglePct = 62.8;
        private const double firstToHomeOnDoublePct = 41.9;

        // Of those tries, how many end with the runner thrown out.
        private const double thrownOutPct = 3.5;

        // Of outs on a ball in play, when the situation allows it (see GetInPlayOut).
        private const double doublePlayPct = 22.5;
        private const double triplePlayPct = 0.1; // rare: 7 in 6,910 chances

        public static bool IsSwing(Count count) => Chance(RatesOn(count).Swing);

        public static bool MadeContact(Count count) => Chance(RatesOn(count).Contact);

        public static bool IsFairBall(Count count) => Chance(RatesOn(count).FairBall);

        public static bool IsHit() => Chance(hitPct);

        public static bool IsHitByPitch(Count count) => Chance(RatesOn(count).HitByPitch);

        public static bool IsCalledStrike(Count count) => Chance(RatesOn(count).CalledStrike);

        /// <summary>One roll against the cumulative weights.</summary>
        public static HitType GetHitType()
        {
            double roll = Rng.Random.NextDouble() * hitTypeWeights.Sum(w => w.Weight);
            foreach ((HitType type, double weight) in hitTypeWeights)
            {
                if (roll < weight)
                {
                    return type;
                }
                roll -= weight;
            }

            // Only reachable if rounding leaves the roll a hair past the last weight.
            return hitTypeWeights[^1].Type;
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

        /// <summary>
        /// Whether an out on a ball in play is a single, double or triple play. A double play needs
        /// a runner on 1st and fewer than 2 outs; a triple play needs two runners on and nobody out.
        /// </summary>
        public static AtBatResult GetInPlayOut(int outs, int runnerCount, bool runnerOnFirst)
        {
            if (outs == 0 && runnerCount >= 2 && Chance(triplePlayPct))
            {
                return AtBatResult.TRIPLEPLAY;
            }

            if (outs < 2 && runnerOnFirst && Chance(doublePlayPct))
            {
                return AtBatResult.DOUBLEPLAY;
            }

            return AtBatResult.OUT;
        }

        private static PitchRates RatesOn(Count count) => pitchRates[count.balls, count.strikes];

        private static bool Chance(double percent) => Rng.Random.NextDouble() * 100 < percent;
    }
}
