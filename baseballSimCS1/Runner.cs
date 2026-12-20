namespace baseballSimCS1
{
    internal class Runner
    {
        public int baseNum = 0;
        public Batter batter;
        private Game game;
        public Runner(Hit.HitType hitType, Game game)
        {
            this.game = game;
            batter = game.ab.batter;
            game.runners.Add(this);

            AdvanceRunners(game.runners, hitType);
        }

        private void AdvanceRunners(List<Runner> runners, Hit.HitType type)
        {

            List<Runner> scoredRunners = new();

            if (type == Hit.HitType.WALK || type == Hit.HitType.HITBYPITCH)
            {
                AdvanceOnlyForcedRunners(runners);
            }
            else
            {
                foreach (Runner runner in runners)
                {
                    runner.baseNum += Hit.hitTypeToNumBasesDict[type];
                }
            }

            foreach (Runner runner in runners)
            {
                // runner scored, add run, remove from runners list
                if (runner.baseNum >= 4)
                {
                    _ = new Run(game, runner.batter);
                    scoredRunners.Add(runner);
                }
            }
            foreach (Runner runner in scoredRunners)
            {
                game.runners.Remove(runner);
            }

            // Walk-off: check once, after every run on the play has scored.
            if (scoredRunners.Count > 0 && game.GameIsOver())
            {
                game.EndGame();
            }
        }

        private void AdvanceOnlyForcedRunners(List<Runner> runners)
        {
            int frontRunner = 0;
            // make sure the runners list is sorted by basenum
            runners.Sort((x, y) => x.baseNum.CompareTo(y.baseNum));

            // for BB and HBP, only advance runners on force
            foreach (Runner runner in runners)
            {
                // advance the walked batter
                if (runner.baseNum == 0)
                {
                    runner.baseNum++;
                }
                // only advance next runner if force scenario
                else if (runner.baseNum == (frontRunner + 1))
                {
                    runner.baseNum++;
                    frontRunner++;
                }
            }
        }
    }
}
