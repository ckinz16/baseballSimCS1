namespace baseballSimCS1
{
    /// <summary>
    /// Single source of randomness for the sim. Seeding it makes a game fully replayable.
    /// </summary>
    internal static class Rng
    {
        public static int Seed { get; private set; }
        public static Random Random { get; private set; } = new();

        public static void Init(int seed)
        {
            Seed = seed;
            Random = new Random(seed);
        }
    }
}
