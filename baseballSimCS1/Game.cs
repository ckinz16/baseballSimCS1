namespace baseballSimCS1
{
    internal class Game
    {
        public Inning inning;
        public readonly Score score;
        public int inningNum;
        public bool topInning;
        public List<Runner> runners;

        public Game()
        {
            score = new();
            inningNum = 0;
            inning = new Inning(this);
            runners = new();
        }

        public void PlayBall() 
        {
            while (true)
            {
                AtBat ab = new(this);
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
            return (inningNum == 10);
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
