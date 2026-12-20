using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal static class Score
    {
        public static int homeScore = 0;
        public static int awayScore = 0;

        public static void Reset()
        {
            homeScore = 0;
            awayScore = 0;
        }

        public static string GetScore()
        {
            return $"{awayScore}-{homeScore}";
        }

        public static string GetScoreStr()
        {
            return $"Away Team: {awayScore} - Home Team: {homeScore}";
        }
    }
}
