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

            string inningStr = (game.topInning ? "Top of the " : "Bottom of the ") + game.inningNum + " inning | SCORE is " + Score.awayScore + "-" + Score.homeScore;
            Console.WriteLine(inningStr);
        }

        public static string GetCurrentInningStr(int inningNum, bool topInning)
        {
            return (topInning ? "Top" : "Bottom") + " of the " + inningNum + " inning";
        }
    }
}
