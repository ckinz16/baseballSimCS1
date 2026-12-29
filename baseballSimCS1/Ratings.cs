namespace baseballSimCS1
{
    /// <summary>
    /// How good a batter is, from 20 to 80. 50 is the MLB average and 10 points is one standard
    /// deviation, so about two players in three are from 40 to 60.
    /// </summary>
    /// <param name="Contact">Swings and misses less.</param>
    /// <param name="Power">More home runs and other extra-base hits, and more hits on balls in play.</param>
    /// <param name="Eye">Swings less, so walks more.</param>
    internal record BattingRatings(int Contact, int Power, int Eye)
    {
        public static BattingRatings CreateRandom() => new(Rating.Roll(), Rating.Roll(), Rating.Roll());
    }

    /// <summary>How good a pitcher is, on the same scale as <see cref="BattingRatings"/>.</summary>
    /// <param name="Stuff">Harder to hit: more swings and misses, and weaker contact.</param>
    /// <param name="Control">More strikes, so fewer walks, and fewer batters hit.</param>
    internal record PitchingRatings(int Stuff, int Control)
    {
        public static PitchingRatings CreateRandom() => new(Rating.Roll(), Rating.Roll());
    }

    /// <summary>The ratings that decide an at-bat.</summary>
    internal record Matchup(BattingRatings Batting, PitchingRatings Pitching);

    /// <summary>The scale that every rating uses.</summary>
    internal static class Rating
    {
        public const int Average = 50;
        public const int StandardDeviation = 10;
        private const int Min = 20;
        private const int Max = 80;

        /// <summary>A random rating from a bell curve around the average.</summary>
        public static int Roll()
        {
            // Box-Muller: turns two even rolls into one from a bell curve. 1 - x avoids the log of 0.
            double radius = Math.Sqrt(-2 * Math.Log(1 - Rng.Random.NextDouble()));
            double deviations = radius * Math.Cos(2 * Math.PI * Rng.Random.NextDouble());
            return Math.Clamp((int)Math.Round(Average + StandardDeviation * deviations), Min, Max);
        }

        /// <summary>How many standard deviations a rating is above average.</summary>
        public static double Deviations(int rating) => (double)(rating - Average) / StandardDeviation;
    }
}
