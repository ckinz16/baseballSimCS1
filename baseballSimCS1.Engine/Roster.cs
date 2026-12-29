namespace baseballSimCS1
{
    public class Roster
    {
        private readonly List<Player> players;
        private readonly List<int> takenPlayerNumbers = new();

        public string TeamName { get; }
        public Side Side { get; }

        internal Roster(string teamName, Side side)
        {
            TeamName = teamName;
            Side = side;
            players = CreatePlayers();
        }

        private List<Player> CreatePlayers()
        {
            List<Player> players = new();
            for (int i = 0; i < 25; i++)
            {
                players.Add(new Player(
                    GetPlayerNumber(), Side, BattingRatings.CreateRandom(), PitchingRatings.CreateRandom()));
            }
            return players;
        }

        /// <summary>A random number from 0 to 100 that nobody on this team has yet.</summary>
        private int GetPlayerNumber()
        {
            int number;
            do
            {
                number = Rng.Random.Next(0, 101);
            }
            while (takenPlayerNumbers.Contains(number));

            takenPlayerNumbers.Add(number);
            return number;
        }

        internal List<Player> GetStarters()
        {
            return players.Take(10).ToList();
        }
    }
}
