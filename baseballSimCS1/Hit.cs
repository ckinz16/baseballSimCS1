namespace baseballSimCS1
{
    internal class Hit
    {
        public Hit(AtBat ab)
        {
            HitType type = GetHitType();
            ab.game.results.Add(new Result(ab.game, hitTypeToResultTypeDict[type]));
            _ = new Runner(type, ab.game);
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
            WALK,
            HITBYPITCH,
        }

        public static Dictionary<HitType, int> hitTypeToNumBasesDict = new()
        {
            {HitType.SINGLE, 1},
            {HitType.DOUBLE, 2},
            {HitType.TRIPLE, 3},
            {HitType.HOMERUN, 4},
        };

        public static Dictionary<HitType, Result.Type> hitTypeToResultTypeDict = new()
        {
            {HitType.SINGLE, Result.Type.SINGLE},
            {HitType.DOUBLE, Result.Type.DOUBLE},
            {HitType.TRIPLE, Result.Type.TRIPLE},
            {HitType.HOMERUN, Result.Type.HOMERUN},
        };
    }
}
