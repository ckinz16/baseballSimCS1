using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Walk
    {
        public Walk(Game game, Batter batter, Count count)
        {
            Console.WriteLine("ball four");
            game.results.Add(new Result(game, batter, Result.Type.WALK));
            _ = new Runner(Hit.HitType.SINGLE, game);
            game.ab.atBatOver = true;
            game.ab = new AtBat(game);
            count.ClearCount();

        }
    }
}
