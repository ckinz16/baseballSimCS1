using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Inning
    {
        public int outs;
        public Inning(Game game)
        {
            outs = 0;

            if (!game.topInning)
            {
                game.inningNum++;
            }

            game.topInning = !game.topInning;

            // Clear the bases
            game.runners = new();

            Console.WriteLine();
            Console.WriteLine($"--- {GetCurrentInningStr(game.inningNum, game.topInning)} | {game.GetScoreStr()} ---");
        }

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
