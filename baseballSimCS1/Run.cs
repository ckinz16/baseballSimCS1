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
            // The game-over check happens in Runner once the whole play is resolved,
            // so every run on the play is recorded and the game ends only once.
            if (batter.homeTeam)
            {
                Score.homeScore++;
            }
            else
            {
                Score.awayScore++;
            }
            game.results.Add(new Result(game, Result.Type.RUNSCORED, batter));
        }

    }


}
