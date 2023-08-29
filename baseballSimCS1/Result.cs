using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Result
    {
        public bool @out;
        public bool doublePlay;
        public bool triplePlay;
        public bool hitByPitch;
        public bool strikeoutSwinging;
        public bool strikeoutLooking;
        public Type hitType;
        public Hit hit;
        public Walk walk;

        public Result(Type type)
        {
            hitType = type;
        }

        public Result(Hit hit) 
        {
            this.hit = hit;
        }

        public Result(Walk walk) 
        { 
            this.walk = walk;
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
