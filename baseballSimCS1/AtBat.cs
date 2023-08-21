namespace baseballSimCS1
{
    internal class AtBat
    {
        readonly private Random rand = new();
        readonly private int swingPct = 5;
        readonly private int hitPct = 4;
        readonly private int strikePct = 5;

        readonly Game gameContext;
        readonly Count count;
        readonly List<Pitch> pitches;

        public AtBat(Game game)
        {
            gameContext = game;
            count = new Count();
            pitches = new List<Pitch>();
        }

        public void Pitch()
        {
            while (true)
            {
                // check if batter swung
                if (IsSwing())
                {
                    // if they swung, check if they got a hit
                    if (IsHit())
                    {
                        //they got a hit
                        Console.WriteLine("Got a hit!!!");
                        Hit hit = new(Hit.HitType.SINGLE, gameContext);
                        count.ClearCount();
                        break;
                    }
                    else
                    {
                        //they got out
                        Console.WriteLine("You're out!!");
                        count.ClearCount();
                        gameContext.inning.outs++;
                        if (gameContext.inning.outs == 3)
                        {
                            gameContext.inning = new Inning(gameContext);
                        }
                        break;
                    }
                }
                else
                {
                    // if they didn't swing, check if called strike
                    if (IsCalledStrike())
                    {
                        // called strike
                        count.AddStrike();
                        if (count.strikes == 3)
                        {
                            Console.WriteLine("Strikeout");
                            count.ClearCount();
                            gameContext.inning.outs++;
                            if (gameContext.inning.outs == 3)
                            {
                                gameContext.inning = new Inning(gameContext);
                            }
                            break;
                        }
                    }
                    else
                    {
                        // ball
                        count.AddBall();
                        if (count.balls == 4)
                        {
                            Console.WriteLine("Ball four");
                            count.ClearCount();
                            break;
                        }
                    }
                }

            }

        }

        public bool IsSwing()
        {
            return swingPct > rand.Next(1, 11);
        }

        public bool IsHit()
        {
            return hitPct > rand.Next(1, 11);
        }

        public bool IsCalledStrike()
        {
            return strikePct > rand.Next(1, 11);
        }
    }
}
