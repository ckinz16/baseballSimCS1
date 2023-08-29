namespace baseballSimCS1
{
    internal class AtBat
    {
        readonly private Random rand = new();
        readonly private int swingPct = 4;
        readonly private int hitPct = 4;
        readonly private int strikePct = 5;

        readonly Game game;
        readonly Count count;
        readonly List<Pitch> pitches;

        public AtBat(Game game)
        {
            this.game = game;
            count = new Count();
            pitches = new List<Pitch>();
            Console.WriteLine("new ab");
            Console.WriteLine($"{this.game.runners.Count()} runners on base");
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
                        _ = new Hit(Hit.HitType.SINGLE, game, count);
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
                    if (IsCalledStrike())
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
