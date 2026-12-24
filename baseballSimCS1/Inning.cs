using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Inning
    {
        public int outs = 0;

        public static string GetCurrentInningStr(int inningNum, bool topInning)
        {
            return (topInning ? "Top" : "Bottom") + " of the " + Ordinal(inningNum);
        }

        public static string Ordinal(int n)
        {
            string suffix = (n % 100) is 11 or 12 or 13 ? "th" : (n % 10) switch
            {
                1 => "st",
                2 => "nd",
                3 => "rd",
                _ => "th",
            };
            return n + suffix;
        }
    }
}
