namespace baseballSimCS1
{
    internal class Runner
    {
        public int baseNum = 0;
        public Runner(Hit.HitType hitType, Game game)
        {
            game.runners.Add(this);
            List<Runner> runnersToRemove = new();

            foreach (Runner runner in game.runners)
            {
                runner.baseNum += Hit.hitTypeToNumBasesDict[hitType];

                if (runner.baseNum >= 4)
                {
                    if (game.topInning)
                    {
                        game.score.awayScore++;
                    } 
                    else 
                    { 
                        game.score.homeScore++;
                    }
                    runnersToRemove.Add(runner);
                }
            }

            foreach (Runner runner in runnersToRemove)
            {
                game.runners.Remove(runner);
            }

            game.ab = new AtBat(game);
        }
    }
}
