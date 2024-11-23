namespace baseballSimCS1
{
    internal class AtBat
    {
        private readonly Batter batter;

        readonly Game game;
        readonly Count count;

        public AtBat(Game game)
        {
            this.game = game;
            count = new Count();
            Console.WriteLine("new ab");
            Console.WriteLine($"{this.game.runners.Count} runners on base");
            batter = getBatter();
        }


        public void Pitch()
        {
            while (true)
            {
                // check if batter swung
                if (Probability.IsSwing())
                {
                    // if they swung, check if they got a hit
                    if (Probability.IsHit())
                    {
                        //they got a hit
                        _ = new Hit(game, count);
                        break;
                    }
                    else
                    {
                        //they got out
                        _ = new Out(game, count);
                        break;
                    }
                }
                else
                {
                    // if they didn't swing, check if called strike
                    if (Probability.IsCalledStrike())
                    {
                        // called strike
                        _ = new Strike(game, count);
                    }
                    else
                    {
                        // ball
                        _ = new Ball(game, count);
                    }
                }

            }
        }

        private Batter getBatter()
        {
            Lineup lu = game.topInning ? game.awayTeam : game.homeTeam;
            lu.batterNum++;

            if (lu.batterNum == 9)
            {
                lu.batterNum = 0;
            }

            return lu.batters[lu.batterNum];
        }
    }
}
