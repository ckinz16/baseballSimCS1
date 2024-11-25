namespace baseballSimCS1
{
    internal class Out
    {
        public Out(Game game, Result.Type type)
        {
            game.inning.outs++;
            game.results.Add(new Result(game, type));
            if (game.inning.outs == 3)
            {
                game.inning = new Inning(game);
            }
            game.ab.atBatOver = true;
            game.ab = new AtBat(game);
        }
    }
}