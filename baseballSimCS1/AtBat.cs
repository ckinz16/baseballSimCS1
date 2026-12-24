namespace baseballSimCS1
{
    internal class AtBat
    {
        public readonly Batter batter;
        public readonly Pitcher pitcher;
        public readonly Count count = new();

        public AtBat(Batter batter, Pitcher pitcher)
        {
            this.batter = batter;
            this.pitcher = pitcher;
        }

        /// <summary>Throws one pitch and says what happened. Game applies the result.</summary>
        public PitchResult Pitch()
        {
            if (!Probability.IsSwing())
            {
                if (Probability.IsHitByPitch())
                {
                    return new(PitchType.HITBYPITCH);
                }

                return new(Probability.IsCalledStrike() ? PitchType.CALLEDSTRIKE : PitchType.BALL);
            }

            if (!Probability.MadeContact())
            {
                return new(PitchType.SWINGINGSTRIKE);
            }

            if (!Probability.IsFairBall())
            {
                return new(PitchType.FOUL);
            }

            return Probability.IsHit()
                ? new(PitchType.HIT, Probability.GetHitType())
                : new(PitchType.OUTINPLAY);
        }
    }
}
