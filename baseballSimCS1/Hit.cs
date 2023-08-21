namespace baseballSimCS1
{
    internal class Hit
    {
        public Hit(HitType type, Game game, Count count) 
        {
            _ = new Runner(type, game);
            count.ClearCount();
        }
        public enum HitType
        {
            SINGLE,
            DOUBLE,
            TRIPLE,
            HOMERUN
        }

        public static Dictionary<HitType, int> hitTypeDict = new()
        {
            {HitType.SINGLE, 1},
            {HitType.DOUBLE, 2},
            {HitType.TRIPLE, 3},
            {HitType.HOMERUN, 4}
        };
    }
}
