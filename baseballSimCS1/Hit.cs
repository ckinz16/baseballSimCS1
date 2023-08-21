using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Hit
    {
        Runner runner;
        Game gameContext;
        public Hit(HitType type, Game game) 
        {
            runner = new Runner(type);
            gameContext = game;


        }
        public enum HitType
        {
            SINGLE,
            DOUBLE,
            TRIPLE,
            HOMERUN
        }
    }
}
