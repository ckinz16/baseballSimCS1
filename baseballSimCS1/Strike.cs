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
                Console.WriteLine("strikeout");
                _ = new Out(game, count);
            }
        }
    }
}