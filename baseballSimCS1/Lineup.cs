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
        // Runs this team has scored in its game. Each Game builds new lineups, so this starts at 0.
        public int runs;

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

        /// <summary>Returns the batter who is due up and moves the order along.</summary>
        public Batter NextBatter()
        {
            Batter batter = batters[currentBatter - 1];

            currentBatter++;
            if (currentBatter > 9)
            {
                currentBatter = 1;
            }

            return batter;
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

        /// <summary>One line, in batting order: "Away lineup: #4 SS, #31 1B, ...; P #81"</summary>
        public string GetLineupStr()
        {
            string order = string.Join(", ", batters.Select(b => $"#{b.player.playerNumber} {Player.GetPositionAbbr(b.player.position)}"));
            return $"{roster.teamName} lineup: {order}; P #{pitcher.player.playerNumber}";
        }

        private Pitcher GetPitcher()
        {
            Player pitcherPlayer = starters.Where(p => p.position == Player.Position.PITCHER).ToList()[0];
            return new Pitcher(pitcherPlayer);
        }
    }
}