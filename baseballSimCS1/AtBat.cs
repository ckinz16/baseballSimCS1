namespace baseballSimCS1
{
    internal class AtBat
    {
        public Batter Batter { get; }
        public Pitcher Pitcher { get; }
        public Count Count { get; } = new();

        public AtBat(Batter batter, Pitcher pitcher)
        {
            Batter = batter;
            Pitcher = pitcher;
        }

        /// <summary>Throws one pitch and says what happened. Game applies the result.</summary>
        public PitchResult Pitch()
        {
            if (!Probability.IsSwing(Count))
            {
                if (Probability.IsHitByPitch(Count))
                {
                    return new(PitchType.HITBYPITCH);
                }

                return new(Probability.IsCalledStrike(Count) ? PitchType.CALLEDSTRIKE : PitchType.BALL);
            }

            if (!Probability.MadeContact(Count))
            {
                return new(PitchType.SWINGINGSTRIKE);
            }

            if (!Probability.IsFairBall(Count))
            {
                return new(PitchType.FOUL);
            }

            if (Probability.IsHit())
            {
                return new(PitchType.HIT, Probability.GetHitType());
            }

            return new(Probability.IsError() ? PitchType.ERROR : PitchType.OUTINPLAY);
        }
    }
}
