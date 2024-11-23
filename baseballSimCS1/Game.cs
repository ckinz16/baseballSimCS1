namespace baseballSimCS1
{
    internal class Game
    {
        public Inning inning;
        public int inningNum = 0;
        public bool topInning;
        public List<Runner> runners;
        public List<Result> results;
        public AtBat ab;
        public Lineup homeTeam;
        public Lineup awayTeam;

        public Game()
        {
            inning = new(this);
            runners = new();
            results = new();
            homeTeam = new Lineup(true).getDefault();
            awayTeam = new Lineup(false).getDefault();
            ab = new(this);
        }

        public void PlayBall() 
        {
            while (true)
            {
                // All game logic happens here
                // This instance of ab is reset upon new at bats
                ab.Pitch();

                if (GameIsOver())
                {
                    EndGame();
                    break;
                }
            }
        }

        public bool GameIsOver()
        {
            return
                inningNum >= 9 && 
                (
                    (!topInning && Score.homeScore > Score.awayScore) || 
                    Score.awayScore > Score.homeScore
                );
        }

        public void EndGame()
        {
            Console.WriteLine("Game Over");
            Console.WriteLine("inning num " + inningNum + " top? = " + topInning);
            Console.WriteLine("Home Team: " + Score.homeScore);
            Console.WriteLine("Away Team: " + Score.awayScore);
            Console.WriteLine((Score.homeScore > Score.awayScore) ? "Home Team Wins" : "Away Team Wins");
        }
    }
}
