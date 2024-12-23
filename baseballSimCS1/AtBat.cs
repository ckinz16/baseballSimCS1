namespace baseballSimCS1
{
    internal class AtBat
    {
        public readonly Batter batter;
        public readonly Game game;
        public readonly Count count;
        public readonly Pitcher pitcher;
        public bool atBatOver;

        public AtBat(Game game)
        {
            atBatOver = false;
            this.game = game;
            batter = GetBatter();
            pitcher = GetPitcher();
            count = new();
            Console.WriteLine(AnnounceAtBat());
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

            if (atBatOver && !game.gameIsOver)
            {
                game.ab = new AtBat(game);
            }
        }

        private Batter GetBatter()
        {
            Lineup lu = game.topInning ? game.awayTeam : game.homeTeam;
            Batter currentBatter = lu.batters[lu.currentBatter - 1];

            lu.currentBatter++;
            if (lu.currentBatter > 9)
            {
                lu.currentBatter = 1;
            }

            return currentBatter;
        }

        private Pitcher GetPitcher()
        {
            return game.topInning ? game.homeTeam.pitcher : game.awayTeam.pitcher;
        }

        private string AnnounceAtBat()
        {
            string state = "Player #" + batter.player.playerNumber;
            state += " batting " + batter.spotInLineup;
            state += " on the " + (batter.homeTeam ? "home" : "away") + " team";
            state += " is facing pitcher #" + pitcher.player.playerNumber + ". ";
            state += GetRunnersStr();
            state += ". " + game.inning.outs + " outs";
            return state;
        }

        private string GetRunnersStr()
        {
            string runnerStr;
            List<string> lstRunnersOnBase;
            if (game.runners.Count == 0)
            {
                runnerStr = "No runners on";
            }
            else if (game.runners.Count == 3)
            {
                runnerStr = "Bases are loaded";
            }
            else
            {
                runnerStr = ((game.runners.Count == 1) ? "Runner " : "Runners ") + "on ";
                lstRunnersOnBase = new();
                List<Runner> orderedRunners = (List<Runner>)game.runners.OrderBy(x => x.baseNum).ToList();
                foreach (Runner runner in orderedRunners)
                {
                    switch (runner.baseNum)
                    {
                        case 1:
                            lstRunnersOnBase.Add("1st");
                            break;
                        case 2:
                            lstRunnersOnBase.Add("2nd");
                            break;
                        case 3:
                            lstRunnersOnBase.Add("3rd");
                            break;
                    }
                }

                if (lstRunnersOnBase.Count > 1)
                {
                    lstRunnersOnBase[0] += " and";
                }

                runnerStr += String.Join(" ", lstRunnersOnBase);
            }

            return runnerStr;
        }
    }
}
