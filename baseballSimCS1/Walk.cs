using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Walk
    {
        public Walk(AtBat ab)
        {
            ab.game.results.Add(new Result(ab.game, Result.Type.WALK));
            ab.game.ScoreRuns(ab.game.bases.AdvanceForced(ab.batter));
            ab.atBatOver = true;
        }
    }
}
