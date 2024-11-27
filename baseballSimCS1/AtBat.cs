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
            Console.WriteLine(GetAtBatState());
        }


        public void Pitch()
        {
            while (!atBatOver)
            {
                // check if batter swung
                if (Probability.IsSwing())
                {
                    // if they swung, check if they made contact
                    if (Probability.MadeContact())
                    {
                        // if contact was made, check if fair ball
                        if (Probability.IsFairBall())
                        {
                            // if fair ball, check if hit
                            if (Probability.IsHit())
                            {
                                _ = new Hit(this);
                            }
                            // if fair and not a hit, batter is out
                            else
                            {
                                _ = new Out(this, Result.Type.OUT);
                            }
                        } 
                        // foul ball
                        else
                        {
                            _ = new FoulBall(this);
                        }

                    }
                    // swing and miss
                    else
                    {
                        _ = new Strike(this, Strike.Type.SWINGING);
                    }

                }
                else
                {
                    // if they didn't swing, check if called strike
                    if (Probability.IsCalledStrike())
                    {
                        // called strike
                        _ = new Strike(this, Strike.Type.LOOKING);
                    }
                    else
                    {
                        // ball
                        _ = new Ball(this);
                    }
                }

            }

            if (atBatOver && !game.gameIsOver) {
                game.ab = new AtBat(game);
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
