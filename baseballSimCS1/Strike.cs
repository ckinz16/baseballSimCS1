namespace baseballSimCS1
{
    internal class Strike
    {
        public Strike(AtBat ab, Type type)
        {
            ab.count.AddStrike();
            Console.WriteLine($"{(type == Type.FOUL ? "Foul ball" : (type == Type.SWINGING ? "Swinging" : "Taken") + " Strike")}, {ab.count.GetCount()}");
            if (ab.count.strikes == 3)
            {
                if (type == Type.SWINGING)
                {
                    _ = new Out(ab, Result.Type.STRIKEOUTSWINGING);
                }
                else
                {
                    _ = new Out(ab, Result.Type.STRIKEOUTLOOKING);
                }
            }
        }

        public enum Type
        {
            LOOKING,
            SWINGING,
            FOUL,
        }
    }
}