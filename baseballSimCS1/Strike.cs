namespace baseballSimCS1
{
    internal class Strike
    {
        public Strike(Game game, Batter batter, Count count)
        {
            count.AddStrike();
            Console.WriteLine($"Strike, {count.GetCount()}");
            if (count.strikes == 3)
            {
                _ = new Out(game, batter, count, Result.Type.STRIKEOUTSWINGING);
            }
        }
    }
}