namespace baseballSimCS1
{
    internal static class Probability
    {
        private static Random rand => Rng.Random;
        private readonly static int swingPct = 50;
        private readonly static int contactPct = 80;
        private readonly static int fairBallPct = 70;
        private readonly static int hitPct = 45;
        private readonly static int strikePct = 60;
        private readonly static double doublePct = 5;
        private readonly static double triplePct = 1;
        private readonly static double homerunPct = 10;

        public static bool IsSwing()
        {
            return swingPct > rand.Next(0, 100);
        }

        public static bool MadeContact()
        {
            return contactPct > rand.Next(0, 100);
        }

        public static bool IsFairBall()
        {
            return fairBallPct > rand.Next(0, 100);
        }

        public static bool IsHit()
        {
            return hitPct > rand.Next(0, 100);
        }

        public static bool IsCalledStrike()
        {
            return strikePct > rand.Next(0, 100);
        }

        public static bool IsDouble()
        {
            return doublePct > rand.Next(0, 100);
        }

        public static bool IsTriple()
        {
            return triplePct > rand.Next(0, 100);
        }

        public static bool IsHomerun()
        {
            return homerunPct > rand.Next(0, 100);
        }

        public static HitType GetHitType()
        {
            if (IsHomerun())
            {
                return HitType.HOMERUN;
            }
            else if (IsTriple())
            {
                return HitType.TRIPLE;
            }
            else if (IsDouble())
            {
                return HitType.DOUBLE;
            }
            else
            {
                return HitType.SINGLE;
            }
        }
    }
}
