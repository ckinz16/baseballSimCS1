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

        public Result(Game game, Batter batter, Type type)
        {
            this.inningNum = game.inningNum;
            this.topInning = game.topInning;
            this.batter = batter;
            this.resultType = type;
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
