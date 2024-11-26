namespace baseballSimCS1
{
    internal class Runner
    {
        public int baseNum = 0;
        public Batter batter;
        public Runner(Hit.HitType hitType, Game game)
        {
            this.batter = game.ab.batter;
            game.runners.Add(this);
            List<Runner> runnersWhoScored = new();

            foreach (Runner runner in game.runners)
            {
                runner.baseNum += Hit.hitTypeToNumBasesDict[hitType];

                if (runner.baseNum >= 4)
                {
                    _ = new Run(game, runner.batter);
                    runnersWhoScored.Add(runner);
                }
            }

            foreach (Runner runner in runnersWhoScored)
            {
                game.runners.Remove(runner);
            }
        }
    }
}
