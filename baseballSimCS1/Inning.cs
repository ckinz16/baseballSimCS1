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

            string inningStr = game.topInning ? "Top of the " : "Bottom of the " + inningStrDict[game.inningNum] + " | SCORE is " + Score.awayScore + "-" + Score.homeScore;
            Console.WriteLine(inningStr);
        }

        public static Dictionary<int, String> inningStrDict = new()
        {
            { 1, "first" },
            { 2, "second" },
            { 3, "third" },
            { 4, "fourth" },
            { 5, "fifth" },
            { 6, "sixth" },
            { 7, "seventh" },
            { 8, "eighth" },
            { 9, "ninth" },
            { 10, "tenth" },
        };
    }
}
