using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Walk
    {
        public Walk(Game game, Count count)
        {
            Console.WriteLine("ball four");
            _ = new Runner(Hit.HitType.SINGLE, game);
            count.ClearCount();
        }
    }
}
