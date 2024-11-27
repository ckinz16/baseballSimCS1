namespace baseballSimCS1
{
    internal class Game
    {
        public Inning inning;
        public int inningNum;
        public bool topInning;
        public List<Runner> runners;
        public List<Result> results;
        public AtBat ab;
        public Roster homeTeamRoster;
        public Roster awayTeamRoster;
        public Lineup homeTeam;
        public Lineup awayTeam;
        public bool gameIsOver = false;

        public Game()
        {
            homeTeamRoster = new Roster("HomeTeamName", true);
            awayTeamRoster = new Roster("AwayTeamName", false);
            homeTeam = new Lineup(homeTeamRoster);
            awayTeam = new Lineup(awayTeamRoster);

            inningNum = 0;
            topInning = false;
            inning = new(this);
  
            runners = new();
            results = new();
            ab = new(this);
        }

        public void PlayBall() 
        {
            while (!gameIsOver)
            {
                // All game logic happens here
                // This instance of ab is reset upon new at bats
                ab.Pitch();

            }
        }

        public bool GameIsOver()
        {
            return

                inningNum >= 9 &&

                // Home Team wins
                ( 
                    ((topInning && inning.outs == 3) || !topInning) && 
                    Score.homeScore > Score.awayScore
                ) 
                || 
                // Away Team wins
                (
                    inningNum >= 9 && !topInning && inning.outs == 3 && Score.awayScore > Score.homeScore
                );
        }

        public void EndGame()
        {
            gameIsOver = true;
            Console.WriteLine("Game Over");
            Console.WriteLine(Inning.GetCurrentInningStr(inningNum, topInning));
            Console.WriteLine("Home Team: " + Score.homeScore);
            Console.WriteLine("Away Team: " + Score.awayScore);
            Console.WriteLine(((Score.homeScore > Score.awayScore) ? "Home" : "Away") + " Team Wins");

            foreach (Result result in results)
            {
                int playerNumber = result.scoredRunner != null ? result.scoredRunner.player.playerNumber : result.batter.player.playerNumber;
                Console.WriteLine(result.topInning + " " + result.inningNum + " " + playerNumber + " " + result.resultType);
            }
        }
    }
}
