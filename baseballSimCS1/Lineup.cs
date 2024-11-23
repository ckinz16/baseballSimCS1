namespace baseballSimCS1
{
    internal class Lineup
    {
        public readonly bool homeTeam;
        public readonly bool awayTeam;
        public readonly List<Batter> batters;
        private readonly Pitcher pitcher;
        public int batterNum;

        public Lineup(bool homeTeam)
        {
            this.homeTeam = homeTeam;
            awayTeam = !homeTeam;
            batters = new();
            pitcher = new();
            batterNum = 0;
        }

        public Lineup getDefault()
        {
            for (int i = 1; i <= 9; i++)
            {
                batters.Add(new Batter(i));
            }

            return this;
        }
    }
}