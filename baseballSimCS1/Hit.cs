namespace baseballSimCS1
{
    internal class Hit
    {
        public Hit(Game game, Count count)
        {
            HitType type = getHitType();
            _ = new Runner(type, game);
            count.ClearCount();
            createResult(game, type);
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

        public void createResult(Game game, HitType type)
        {
            game.results.Add(new Result(Result.Type.SINGLE));
        }
    }
}
