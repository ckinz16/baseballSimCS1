using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Run
    {
        public Run(Game game, Batter batter) 
        {
            if (batter.homeTeam) 
            {
                Score.homeScore ++;
                if (game.GameIsOver())
                {
                    game.EndGame();
                }
            } 
            else
            {
                Score.awayScore ++;
            }
            game.results.Add(new Result(game, Result.Type.RUNSCORED, batter));
        }

    }


}
