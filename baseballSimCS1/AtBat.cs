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
            if (!Probability.IsSwing(count))
            {
                if (Probability.IsHitByPitch(count))
                {
                    return new(PitchType.HITBYPITCH);
                }

                return new(Probability.IsCalledStrike(count) ? PitchType.CALLEDSTRIKE : PitchType.BALL);
            }

            if (!Probability.MadeContact(count))
            {
                return new(PitchType.SWINGINGSTRIKE);
            }

            if (!Probability.IsFairBall(count))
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
