using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Result
    {
        public int inningNum;
        public bool topInning;
        public Type resultType;
        public Batter batter;
        private readonly int numOuts;
        public Batter? scoredRunner;

        public Result(Game game, Type type) : this(game, type, null)
        {
        }

        public Result(Game game, Type type, Batter? scoredRunner)
        {
            inningNum = game.inningNum;
            topInning = game.topInning;
            batter = game.ab.batter;
            resultType = type;
            numOuts = game.inning.outs;
            this.scoredRunner = scoredRunner;
            Console.WriteLine(GetResultStr(game));
        }

        // Outcome lines sit two spaces in, under the at-bat; pitches sit four spaces in.
        private string GetResultStr(Game game)
        {
            string outs = $", {OutsStr(numOuts)}";
            return resultType switch
            {
                Type.SINGLE => "  Single",
                Type.DOUBLE => "  Double",
                Type.TRIPLE => "  Triple",
                Type.HOMERUN => "  HOME RUN",
                Type.WALK => "  Walk",
                Type.HITBYPITCH => "  Hit by pitch",
                Type.OUT => "  Out on a ball in play" + outs,
                Type.DOUBLEPLAY => "  Double play" + outs,
                Type.TRIPLEPLAY => "  Triple play" + outs,
                Type.STRIKEOUTSWINGING => "  Strikeout swinging" + outs,
                Type.STRIKEOUTLOOKING => "  Strikeout looking" + outs,
                Type.RUNSCORED => $"  * RUN: #{scoredRunner?.player.playerNumber} scores. {game.GetScoreStr()}",
                _ => "  " + resultType,
            };
        }

        public static string OutsStr(int outs) => outs == 1 ? "1 out" : $"{outs} outs";

        public bool IsHit() => resultType is Type.SINGLE or Type.DOUBLE or Type.TRIPLE or Type.HOMERUN;

        public enum Type
        {
            SINGLE,
            DOUBLE,
            TRIPLE,
            HOMERUN,
            OUT,
            DOUBLEPLAY,
            TRIPLEPLAY,
            WALK,
            HITBYPITCH,
            STRIKEOUTSWINGING,
            STRIKEOUTLOOKING,
            RUNSCORED,
        }






    }
}
