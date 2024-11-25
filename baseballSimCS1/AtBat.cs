namespace baseballSimCS1
{
    internal class AtBat
    {
        private readonly Batter batter;

        readonly Game game;
        readonly Count count;
        public bool atBatOver;

        public AtBat(Game game)
        {
            this.atBatOver = false;
            this.game = game;
            this.batter = GetBatter();
            Console.WriteLine($"new ab - batter is {this.batter.spotInLineup} on {(this.batter.homeTeam ? "home" : "away")} team");
            this.count = new Count();
            Console.WriteLine($"{this.game.runners.Count} runners on base");
        }


        public void Pitch()
        {
            while (!atBatOver)
            {
                // check if batter swung
                if (Probability.IsSwing())
                {
                    // if they swung, check if they got a hit
                    if (Probability.IsHit())
                    {
                        //they got a hit
                        _ = new Hit(game, batter, count);
                    }
                    else
                    {
                        //they got out
                        _ = new Out(game, batter, count, Result.Type.OUT);
                    }
                }
                else
                {
                    // if they didn't swing, check if called strike
                    if (Probability.IsCalledStrike())
                    {
                        // called strike
                        _ = new Strike(game, batter, count);
                    }
                    else
                    {
                        // ball
                        _ = new Ball(game, batter, count);
                    }
                }

            }
        }

        private Batter GetBatter()
        {
            Lineup lu = game.topInning ? game.awayTeam : game.homeTeam;
            Batter currentBatter = lu.batters[lu.batterNum - 1];
            
            lu.batterNum++;
            if (lu.batterNum > 9)
            {
                lu.batterNum = 1;
            }

            return currentBatter;
        }
    }
}
