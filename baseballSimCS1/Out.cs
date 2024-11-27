namespace baseballSimCS1
{
    internal class Out
    {
        public Out(AtBat ab, Result.Type type)
        {
            ab.game.inning.outs++;
            ab.game.results.Add(new Result(ab.game, type));
            if (ab.game.inning.outs == 3)
            {
                if (ab.game.GameIsOver())
                {
                    ab.game.EndGame();
                } 
                else 
                {
                    ab.game.inning = new Inning(ab.game);
                }

            }
            ab.atBatOver = true;
        }
    }
}