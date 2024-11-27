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
        private readonly static int swingPct = 50;
        private readonly static int contactPct = 80;
        private readonly static int fairBallPct = 70;
        private readonly static int hitPct = 30;
        private readonly static int strikePct = 60;
        private readonly static int singlePct = 60;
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

        public static bool IsSingle()
        {
            return singlePct > rand.Next(0, 100);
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
    }
}
