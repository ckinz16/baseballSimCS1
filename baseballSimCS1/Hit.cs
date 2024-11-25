namespace baseballSimCS1
{
    internal class Hit
    {
        public Hit(Game game, Batter batter, Count count)
        {
            HitType type = getHitType();
            Console.WriteLine(type);
            _ = new Runner(type, game);
            game.results.Add(new Result(game, batter, Result.Type.SINGLE));
            game.ab.atBatOver = true;
            game.ab = new AtBat(game);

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
