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
        private int numOuts;

        public Result(Game game, Batter batter, Type type)
        {
            this.inningNum = game.inningNum;
            this.topInning = game.topInning;
            this.batter = batter;
            this.resultType = type;
            this.numOuts = game.inning.outs;
            Console.WriteLine(this.GetResultStr());
        }

        private string GetResultStr()
        {
            string resStr = "Batter #";
            resStr += this.batter.spotInLineup;
            resStr += " on the ";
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
            STRIKEOUTLOOKING
        }






    }
}
