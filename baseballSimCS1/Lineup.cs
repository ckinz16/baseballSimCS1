namespace baseballSimCS1
{
    internal class Lineup
    {
        public readonly Roster roster;
        public readonly bool homeTeam;
        public readonly bool awayTeam;
        public readonly List<Batter> batters;
        public readonly Pitcher pitcher;
        public int batterNum;

        public Lineup(Roster roster)
        {
            this.roster = roster;
            homeTeam = roster.homeTeam;
            awayTeam = roster.awayTeam;
            batters = new();
            pitcher = new();
            batterNum = 1;
            CreateLineup();
        }

        public Lineup CreateLineup()
        {

            List<Player> starters = roster.GetStarters();

            for (int i = 1; i <= 9; i++)
            {
                batters.Add(new Batter(starters[i - 1], i, homeTeam));
            }

            return this;
        }
    }
}