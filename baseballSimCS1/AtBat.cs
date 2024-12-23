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
            if (game.runners.Count == 0)
            {
                return "No runners on";
            }

            if (game.runners.Count == 3)
            {
                return "Bases are loaded";
            }

            List<string> baseNames = new(){ "1st", "2nd", "3rd" };
            List<string> runnersOnBase = game.runners
                .OrderBy(r => r.baseNum)
                .Select(r => baseNames[r.baseNum - 1])
                .ToList();

            string prefix = game.runners.Count == 1 ? "Runner on " : "Runners on ";
            string joinedRunners = runnersOnBase.Count > 1
                ? runnersOnBase.First() + " and " + runnersOnBase.Last()
                : runnersOnBase.First();

            return prefix + joinedRunners;
        }

    }


}
