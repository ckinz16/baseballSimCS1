namespace baseballSimCS1
{
    internal class Out
    {
        public Out(Game game, Count count)
        {
            game.inning.outs++;
            Console.WriteLine($"Batter out, {game.inning.outs} outs");
            if (game.inning.outs == 3)
            {
                game.inning = new Inning(game);
            }
            count.ClearCount();
            game.ab = new AtBat(game);
        }
    }
}