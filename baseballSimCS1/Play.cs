using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{

    internal class Play
    {
        readonly private Random rand = new();
        readonly private int swingPct = 5;
        readonly private int hitPct = 4;
        readonly private int strikePct = 5;

        Game gameContext;
        readonly Count count;

        public Play(Game gameContext, Count count)
        {
            this.gameContext = gameContext;
            this.count = count;
        }

        public void pitch()
        {
            // check if batter swung
            if (swingPct > rand.Next(1, 11))
            {
                // if they swung, check if they got a hit
                if (hitPct > rand.Next(1, 11))
                {
                    //they got a hit
                    Console.WriteLine("Got a hit!!!");
                    count.ClearCount();
                }
                else
                {
                    //they got out
                    Console.WriteLine("You're out!!");
                    count.ClearCount();
                    gameContext.inning.outs++;
                    if (gameContext.inning.outs == 3)
                    {
                        gameContext.inning = new Inning(gameContext);
                    }
                }
            }
            else
            {
                // if they didn't swing, check if called strike
                if (strikePct > rand.Next(1, 11))
                {
                    // called strike
                    count.AddStrike();
                    if (count.strikes == 3)
                    {
                        Console.WriteLine("Strikeout");
                        count.ClearCount();
                        gameContext.inning.outs++;
                        if (gameContext.inning.outs == 3) 
                        {
                            gameContext.inning = new Inning(gameContext);
                        }
                    }
                }
                else
                {
                    // ball
                    count.AddBall();
                    if (count.balls == 4)
                    {
                        Console.WriteLine("Ball four");
                        count.ClearCount();
                    }
                }
            }
        }
    }
}