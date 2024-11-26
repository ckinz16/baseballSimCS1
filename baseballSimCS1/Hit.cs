namespace baseballSimCS1
{
    internal class Hit
    {
        public Hit(AtBat ab)
        {
            HitType type = getHitType();
            _ = new Runner(type, ab.game);
            ab.game.results.Add(new Result(ab.game, Result.Type.SINGLE));
            ab.atBatOver = true;
        }

        private HitType getHitType()
        {
            return HitType.SINGLE;
        }
        public enum HitType
        {
            SINGLE,
            DOUBLE,
            TRIPLE,
            HOMERUN
        }

        public static Dictionary<HitType, int> hitTypeToNumBasesDict = new()
        {
            {HitType.SINGLE, 1},
            {HitType.DOUBLE, 2},
            {HitType.TRIPLE, 3},
            {HitType.HOMERUN, 4},
        };

    }
}
