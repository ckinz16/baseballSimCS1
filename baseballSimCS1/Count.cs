using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Count
    {
        public int balls;
        public int strikes;
        public Count()
        {
            balls = 0;
            strikes = 0;
        }

        public void AddStrike()
        {
            strikes++;
        }

        public void AddBall()
        {
            balls++;
        }

        public void ClearCount()
        {
            balls = 0;
            strikes = 0;
        }

        public string GetCount()
        {
            return $"Count is {balls}-{strikes}";
        }
    }
}
