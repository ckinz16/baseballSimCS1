namespace baseballSimCS1
{
    internal class Roster
    {
        public string teamName;
        public bool homeTeam;
        public bool awayTeam;
        public List<Player> players;
        private readonly List<int> takenPlayerNumbers;

        public Roster(string teamName, bool homeTeam)
        {
            this.teamName = teamName;
            this.homeTeam = homeTeam;
            awayTeam = !homeTeam;
            takenPlayerNumbers = new();
            players = CreatePlayers();
        }

        public List<Player> CreatePlayers()
        {
            List<Player> players = new();
            for (int i = 0; i < 25; i++)
            {
                players.Add(new Player(GetPlayerNumber(), homeTeam));
            }
            return players;
        }

        /// <summary>A random number from 0 to 100 that nobody on this team has yet.</summary>
        public int GetPlayerNumber()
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

        public List<Player> GetStarters()
        {
            return players.Take(10).ToList();
        }
    }
}
