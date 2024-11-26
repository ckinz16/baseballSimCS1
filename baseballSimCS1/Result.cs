using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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
            Console.WriteLine(this.GetResultStr());
        }

        private string GetResultStr()
        {
            int playerNumer = scoredRunner != null ? scoredRunner.player.playerNumber : batter.player.playerNumber;
            string resStr = "Player #" + playerNumer + " on the ";
            resStr += (batter.homeTeam ? "home" : "away") + " team ";

            switch (this.resultType)
            {
                case Type.SINGLE:
                    resStr += "hit a SINGLE";
                    break;
                case Type.DOUBLE:
                    resStr += "hit a DOUBLE";
                    break;
                case Type.TRIPLE:
                    resStr += "hit a TRIPLE";
                    break;
                case Type.HOMERUN:
                    resStr += "hit a HOMERUN";
                    break;
                case Type.OUT:
                    resStr += "got OUT";
                    break;
                case Type.DOUBLEPLAY:
                    resStr += "hit into a DOUBLE PLAY";
                    break;
                case Type.TRIPLEPLAY:
                    resStr += "hit into a TRIPLE PLAY";
                    break;
                case Type.WALK:
                    resStr += "WALKED";
                    break;
                case Type.HITBYPITCH:
                    resStr += "was HIT BY PITCH";
                    break;
                case Type.STRIKEOUTSWINGING:
                    resStr += "STRUCK OUT SWINGING";
                    break;
                case Type.STRIKEOUTLOOKING:
                    resStr += "STRUCK OUT LOOKING";
                    break;
                case Type.RUNSCORED:
                    resStr += "has SCORED \n";
                    resStr += "Score is now " + Score.GetScoreStr();
                    break;
                default:
                    break;
            }

            if (this.numOuts == 3)
            {
                resStr += " - 3 OUTS";
            }

            return resStr;
        }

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
