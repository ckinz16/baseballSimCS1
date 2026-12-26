namespace baseballSimCS1
{
    /// <summary>
    /// Every tunable rate in the sim. Each is the real MLB value, so don't change one to fix the
    /// totals. The sim uses the same rates on every count, which gives too many strikeouts and
    /// walks and too few hits and runs: see the gaps in docs/probability-sources.md.
    /// </summary>
    internal static class Probability
    {
        // Source for every rate: MLB regular seasons 2023-2025, counted from Retrosheet play-by-play
        // by tools/real_rates.py. See docs/probability-sources.md for samples and definitions.

        // Percent chances, each rolled only when a pitch gets that far.
        private const double swingPct = 47.8;        // of all pitches
        private const double contactPct = 74.5;      // of swings; a foul tip is a miss
        private const double fairBallPct = 49.1;     // of contact: put in play, caught fouls included; the rest are fouls
        private const double hitPct = 32.4;          // of fair balls, home runs included
        private const double hitByPitchPct = 0.54;   // of taken pitches; about 1% of plate appearances
        private const double calledStrikePct = 31.5; // of taken pitches that miss the batter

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

        public static bool IsSwing() => Chance(swingPct);

        public static bool MadeContact() => Chance(contactPct);

        public static bool IsFairBall() => Chance(fairBallPct);

        public static bool IsHit() => Chance(hitPct);

        public static bool IsHitByPitch() => Chance(hitByPitchPct);

        public static bool IsCalledStrike() => Chance(calledStrikePct);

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

        private static bool Chance(double percent) => Rng.Random.NextDouble() * 100 < percent;
    }
}
