namespace baseballSimCS1
{
    /// <summary>
    /// Every tunable rate in the sim. The rates work together, so after changing one, check the
    /// totals with --averages. They give MLB-like results per team: about 9 hits a game, 22.6%
    /// strikeouts, 8.7% walks and 1% hit by pitch. Runs come out at about 3.6 a game, below MLB's
    /// 4.5 or so, because runners never take an extra base on a hit (see Bases.AdvanceAll).
    /// </summary>
    internal static class Probability
    {
        // Percent chances, each rolled only when a pitch gets that far.
        private const double swingPct = 48;        // of all pitches
        private const double contactPct = 78;      // of swings
        private const double fairBallPct = 54;     // of contact; the rest are fouls
        private const double hitPct = 33;          // of fair balls, home runs included
        private const double hitByPitchPct = 0.6;  // of taken pitches; about 1% of plate appearances
        private const double calledStrikePct = 32; // of taken pitches that miss the batter

        // Relative weights: they don't have to add up to 100.
        private static readonly (HitType Type, double Weight)[] hitTypeWeights =
        {
            (HitType.SINGLE, 65),
            (HitType.DOUBLE, 20),
            (HitType.TRIPLE, 2),
            (HitType.HOMERUN, 13),
        };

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

        private static bool Chance(double percent) => Rng.Random.NextDouble() * 100 < percent;
    }
}
