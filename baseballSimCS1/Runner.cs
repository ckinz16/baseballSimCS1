namespace baseballSimCS1
{
    internal class Runner
    {
        public int baseNum = 0;
        public Runner(Hit.HitType hitType, Game gameContext)
        {
            gameContext.runners.Add(this);

            foreach (Runner runner in gameContext.runners)
            {
                runner.baseNum += Hit.hitTypeDict[hitType];

                if (runner.baseNum >= 4)
                {
                    if (gameContext.topInning)
                    {
                        gameContext.score.awayScore++;
                    } 
                    else 
                    { 
                        gameContext.score.homeScore++;
                    }
                }
            }

        }
    }
}
