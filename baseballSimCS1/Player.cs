namespace baseballSimCS1
{
    internal class Player
    {
        public int playerNumber;
        public bool homeTeam;
        public bool awayTeam;

        public Player(int playerNumber, bool homeTeam) 
        {
            this.playerNumber = playerNumber;
            this.homeTeam = homeTeam;
            this.awayTeam = !homeTeam;

        }

    }
}
