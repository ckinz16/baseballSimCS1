using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class FoulBall
    {
        public FoulBall(AtBat ab) 
        {
            if (ab.count.strikes < 2)
            {
                _ = new Strike(ab, Strike.Type.FOUL);
            }
            else
            {
                Console.WriteLine($"Foul ball, count remains {ab.count.GetCount()}");
            }
        }
    }
}
