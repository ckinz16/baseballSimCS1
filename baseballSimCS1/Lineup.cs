namespace baseballSimCS1
{
    internal class Lineup
    {
        public readonly Roster roster;
        public readonly bool homeTeam;
        public readonly bool awayTeam;
        private readonly List<Player> starters;
        public readonly List<Batter> batters;
        public readonly Pitcher pitcher;
        public int currentBatter;

        public Lineup(Roster roster)
        {
            this.roster = roster;
            homeTeam = roster.homeTeam;
            awayTeam = roster.awayTeam;
            starters = AssignPositions(roster.GetStarters());
            batters = AssignBattingOrder();
            pitcher = GetPitcher();
            currentBatter = 1;
        }

        public Batter BatterDueUp => batters[currentBatter - 1];

        /// <summary>The player one spot ahead in the order; the 9th batter if the 1st is due up.</summary>
        public Batter BatterBeforeDueUp => batters[(currentBatter + 7) % 9];

        /// <summary>Moves the order along, once the batter due up has finished an at-bat.</summary>
        public void MoveToNextBatter()
        {
            currentBatter++;
            if (currentBatter > 9)
            {
                currentBatter = 1;
            }
        }

        private List<Player> AssignPositions(List<Player> players)
        {
            List<int> randomNumbers = Enumerable.Range(1, 9).OrderBy(_ => Rng.Random.Next()).ToList();
            // Randomly assign 9 positions to first 9 players
            for (int i = 0; i < 9; i++)
            {
                players[i].position = Player.posNumToPosTypeDict[randomNumbers[i]];
            }

            // Assign last player as DH
            players[9].position = Player.Position.DESIGNATEDHITTER;

            return players;
        }

        private List<Batter> AssignBattingOrder()
        {
            List<Batter> batters = new();

            List<Player> playersWhoHit =
                starters.Where(p => p.position != Player.Position.PITCHER).ToList();

            for (int i = 1; i <= 9; i++)
            {
                batters.Add(new Batter(playersWhoHit[i - 1], i, homeTeam));
            }

            return batters;
        }

        private Pitcher GetPitcher()
        {
            Player pitcherPlayer = starters.Where(p => p.position == Player.Position.PITCHER).ToList()[0];
            return new Pitcher(pitcherPlayer);
        }
    }
}