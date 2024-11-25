namespace baseballSimCS1
{
    internal class Out
    {
        public Out(Game game, Batter batter, Count count, Result.Type type)
        {
            game.inning.outs++;
            game.results.Add(new Result(game, batter, type));
            Console.WriteLine($"Batter out, {game.inning.outs} outs");
            if (game.inning.outs == 3)
            {
                game.inning = new Inning(game);
            }
            count.ClearCount();
            game.ab.atBatOver = true;
            game.ab = new AtBat(game);
        }
    }
}