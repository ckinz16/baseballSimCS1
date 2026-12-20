namespace baseballSimCS1
{
    internal class Strike
    {
        public Strike(AtBat ab, Type type)
        {
            ab.count.AddStrike();
            if (ab.count.strikes < 3)
            {
                string pitch = type switch
                {
                    Type.FOUL => "Foul",
                    Type.SWINGING => "Swinging strike",
                    _ => "Called strike",
                };
                Console.WriteLine($"    {pitch}, {ab.count.GetCount()}");
            }
            // Strike three goes straight to the strikeout line.
            else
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