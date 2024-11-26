namespace baseballSimCS1
{
    internal class Batter
    {
        public int spotInLineup;
        public bool homeTeam;
        public bool awayTeam;
        public Player player;

        public Batter(Player player, int spotInLineup, bool homeTeam)
        {
            this.player = player;
            this.spotInLineup = spotInLineup;
            this.homeTeam = homeTeam;
            this.awayTeam = !homeTeam;
        }
    }
}