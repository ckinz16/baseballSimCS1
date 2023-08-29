namespace baseballSimCS1
{
    internal class Hit
    {
        public Hit(HitType type, Game game, Count count) 
        {
            Console.WriteLine($"Got a {type}");
            _ = new Runner(type, game);
            count.ClearCount();
            createResult(game, type);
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
