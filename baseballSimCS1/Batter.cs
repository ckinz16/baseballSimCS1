namespace baseballSimCS1
{
    internal class Batter
    {
        public int spotInLineup;
        public bool homeTeam;
        public bool awayTeam;

        public Batter(int spotInLineup, bool homeTeam)
        {
            this.spotInLineup = spotInLineup;
            this.homeTeam = homeTeam;
            this.awayTeam = !homeTeam;
        }
    }
}