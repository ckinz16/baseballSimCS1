namespace baseballSimCS1
{
    internal class Strike
    {
        public Strike(AtBat ab)
        {
            ab.count.AddStrike();
            Console.WriteLine($"Strike, {ab.count.GetCount()}");
            if (ab.count.strikes == 3)
            {
                _ = new Out(ab, Result.Type.STRIKEOUTSWINGING);
            }
        }
    }
}