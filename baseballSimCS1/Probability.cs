using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Probability
    {
        private readonly static Random rand = new();
        private readonly static int swingPct = 5;
        private readonly static int contactPct = 7;
        private readonly static int fairBallPct = 7;
        private readonly static int hitPct = 5;
        private readonly static int strikePct = 6;
        private readonly static int singlePct = 6;
        private readonly static int doublePct = 2;
        private readonly static double triplePct = .5;
        private readonly static double homerunPct = 1.5;

        public static bool IsSwing()
        {
            return swingPct > rand.Next(1, 11);
        }

        public static bool MadeContact()
        {
            return contactPct > rand.Next(1, 11);
        }

        public static bool IsFairBall()
        {
            return fairBallPct > rand.Next(1, 11);
        }

        public static bool IsHit()
        {
            return hitPct > rand.Next(1, 11);
        }

        public static bool IsCalledStrike()
        {
            return strikePct > rand.Next(1, 11);
        }

        public static bool IsSingle()
        {
            return singlePct > rand.Next(1, 11);
        }

        public static bool IsDouble()
        {
            return doublePct > rand.Next(1, 11);
        }

        public static bool IsTriple()
        {
            return triplePct > rand.Next(1, 11);
        }

        public static bool IsHomerun()
        {
            return homerunPct > rand.Next(1, 11);
        }
    }
}
