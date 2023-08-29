namespace baseballSimCS1
{
    internal class Game
    {
        public Inning inning;
        public readonly Score score;
        public int inningNum = 0;
        public bool topInning;
        public List<Runner> runners;
        public List<Result> results;
        public AtBat ab;

        public Game()
        {
            score = new();
            inning = new Inning(this);
            runners = new();
            results = new();
            ab = new(this);
        }

        public void PlayBall() 
        {
            while (true)
            {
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
            return inningNum == 10;
        }

        public void EndGame()
        {
            Console.WriteLine("Game Over");
            Console.WriteLine("Home Team: " + score.homeScore);
            Console.WriteLine("Away Team: " + score.awayScore);
            Console.WriteLine((score.homeScore > score.awayScore) ? "Home Team Wins" : "Away Team Wins");
        }
    }
}
