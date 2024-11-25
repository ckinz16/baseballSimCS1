namespace baseballSimCS1
{
    internal class Strike
    {
        public Strike(Game game, Count count)
        {
            count.AddStrike();
            Console.WriteLine($"Strike, {count.GetCount()}");
            if (count.strikes == 3)
            {
                _ = new Out(game, Result.Type.STRIKEOUTSWINGING);
            }
        }
    }
}