using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Walk
    {
        public Walk(Game game)
        {
            game.results.Add(new Result(game, Result.Type.WALK));
            _ = new Runner(Hit.HitType.SINGLE, game);
            game.ab.atBatOver = true;
            game.ab = new AtBat(game);
        }
    }
}
