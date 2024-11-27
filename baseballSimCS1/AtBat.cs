namespace baseballSimCS1
{
    internal class AtBat
    {
        public readonly Batter batter;
        public readonly Game game;
        public readonly Count count;
        public bool atBatOver;

        public AtBat(Game game)
        {
            atBatOver = false;
            this.game = game;
            batter = GetBatter();
            count = new Count();
            Console.WriteLine(this.GetAtBatState());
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
                        _ = new Hit(this);
                    }
                    else
                    {
                        //they got out
                        _ = new Out(this, Result.Type.OUT);
                    }
                }
                else
                {
                    // if they didn't swing, check if called strike
                    if (Probability.IsCalledStrike())
                    {
                        // called strike
                        _ = new Strike(this, false);
                    }
                    else
                    {
                        // ball
                        _ = new Ball(this);
                    }
                }

            }

            if (atBatOver) {
                this.game.ab = new AtBat(this.game);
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

        private string GetAtBatState() 
        {
            string state = "Player #" + batter.player.playerNumber;
            state += ", batting " + batter.spotInLineup;
            state += " on the " + (batter.homeTeam ? "home" : "away") + " team ";
            state += "is up with ";
            state += game.runners.Count + " runners on and ";
            state += game.inning.outs + " outs";
            return state;
        }
    }
}
