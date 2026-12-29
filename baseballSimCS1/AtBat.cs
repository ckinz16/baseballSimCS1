namespace baseballSimCS1
{
    internal class AtBat
    {
        private readonly Matchup matchup;

        public Batter Batter { get; }
        public Pitcher Pitcher { get; }
        public Count Count { get; } = new();

        public AtBat(Batter batter, Pitcher pitcher)
        {
            Batter = batter;
            Pitcher = pitcher;
            matchup = new(batter.Ratings, pitcher.Ratings);
        }

        /// <summary>Throws one pitch and says what happened. Game applies the result.</summary>
        public PitchResult Pitch()
        {
            if (!Probability.IsSwing(Count, matchup))
            {
                if (Probability.IsHitByPitch(Count, matchup))
                {
                    return new(PitchType.HITBYPITCH);
                }

                return new(Probability.IsCalledStrike(Count, matchup) ? PitchType.CALLEDSTRIKE : PitchType.BALL);
            }

            if (!Probability.MadeContact(Count, matchup))
            {
                return new(PitchType.SWINGINGSTRIKE);
            }

            if (!Probability.IsFairBall(Count, matchup))
            {
                return new(PitchType.FOUL);
            }

            if (Probability.IsHit(matchup))
            {
                return new(PitchType.HIT, Probability.GetHitType(matchup));
            }

            return new(Probability.IsError() ? PitchType.ERROR : PitchType.OUTINPLAY);
        }
    }
}
