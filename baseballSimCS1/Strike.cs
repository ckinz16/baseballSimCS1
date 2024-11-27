namespace baseballSimCS1
{
    internal class Strike
    {
        public Strike(AtBat ab, bool batterSwung)
        {
            ab.count.AddStrike();
            Console.WriteLine($"Strike, {ab.count.GetCount()}");
            if (ab.count.strikes == 3)
            {
                if (batterSwung)
                {
                    _ = new Out(ab, Result.Type.STRIKEOUTSWINGING);
                }
                else
                {
                    _ = new Out(ab, Result.Type.STRIKEOUTLOOKING);
                }
            }
        }
    }
}