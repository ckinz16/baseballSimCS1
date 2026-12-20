namespace baseballSimCS1
{
    internal class Ball
    {
        public Ball(AtBat ab)
        {
            ab.count.AddBall();
            if (ab.count.balls == 4)
            {
                // Ball four goes straight to the walk line.
                _ = new Walk(ab);
            }
            else
            {
                Console.WriteLine($"    Ball, {ab.count.GetCount()}");
            }
        }
    }
}