namespace baseballSimCS1
{
    public class Lineup
    {
        private readonly List<Player> starters;
        private readonly List<Batter> batters;
        private int currentBatter = 0; // index in batters

        public Roster Roster { get; }
        public Pitcher Pitcher { get; }
        public Side Side => Roster.Side;
        public IReadOnlyList<Batter> Batters => batters;

        internal Lineup(Roster roster)
        {
            Roster = roster;
            starters = AssignPositions(roster.GetStarters());
            batters = AssignBattingOrder();
            Pitcher = GetPitcher();
        }

        internal Batter BatterDueUp => batters[currentBatter];

        /// <summary>The player one spot ahead in the order; the 9th batter if the 1st is due up.</summary>
        internal Batter BatterBeforeDueUp => batters[(currentBatter + batters.Count - 1) % batters.Count];

        /// <summary>Moves the order along, once the batter due up has finished an at-bat.</summary>
        internal void MoveToNextBatter()
        {
            currentBatter = (currentBatter + 1) % batters.Count;
        }

        private List<Player> AssignPositions(List<Player> players)
        {
            List<int> randomNumbers = Enumerable.Range(1, 9).OrderBy(_ => Rng.Random.Next()).ToList();
            // Randomly assign 9 positions to first 9 players
            for (int i = 0; i < 9; i++)
            {
                players[i].AssignPosition(Player.PositionsByNumber[randomNumbers[i]]);
            }

            // Assign last player as DH
            players[9].AssignPosition(Position.DESIGNATEDHITTER);

            return players;
        }

        private List<Batter> AssignBattingOrder()
        {
            List<Batter> batters = new();

            List<Player> playersWhoHit =
                starters.Where(p => p.Position != Position.PITCHER).ToList();

            for (int i = 1; i <= 9; i++)
            {
                batters.Add(new Batter(playersWhoHit[i - 1], i));
            }

            return batters;
        }

        private Pitcher GetPitcher()
        {
            Player pitcherPlayer = starters.Where(p => p.Position == Position.PITCHER).ToList()[0];
            return new Pitcher(pitcherPlayer);
        }
    }
}