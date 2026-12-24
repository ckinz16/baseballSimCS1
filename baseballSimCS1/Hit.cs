namespace baseballSimCS1
{
    internal class Hit
    {
        public Hit(AtBat ab)
        {
            HitType type = GetHitType();
            ab.game.results.Add(new Result(ab.game, GetResultType(type)));
            ab.game.ScoreRuns(ab.game.bases.AdvanceAll(ab.batter, GetNumBases(type)));
            ab.atBatOver = true;
        }

        private static HitType GetHitType()
        {
            if (Probability.IsHomerun())
            {
                return HitType.HOMERUN;
            }
            else if (Probability.IsTriple())
            {
                return HitType.TRIPLE;
            }
            else if (Probability.IsDouble())
            {
                return HitType.DOUBLE;
            }
            else
            {
                return HitType.SINGLE;
            }
        }
        public enum HitType
        {
            SINGLE,
            DOUBLE,
            TRIPLE,
            HOMERUN,
        }

        private static int GetNumBases(HitType type) => type switch
        {
            HitType.SINGLE => 1,
            HitType.DOUBLE => 2,
            HitType.TRIPLE => 3,
            HitType.HOMERUN => 4,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };

        private static Result.Type GetResultType(HitType type) => type switch
        {
            HitType.SINGLE => Result.Type.SINGLE,
            HitType.DOUBLE => Result.Type.DOUBLE,
            HitType.TRIPLE => Result.Type.TRIPLE,
            HitType.HOMERUN => Result.Type.HOMERUN,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };
    }
}
