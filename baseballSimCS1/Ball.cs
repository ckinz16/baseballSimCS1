namespace baseballSimCS1
{
    internal class Ball
    {
        public Ball(AtBat ab)
        {
            ab.count.AddBall();
            Console.WriteLine($"Ball, {ab.count.GetCount()}");
            if (ab.count.balls == 4)        
            {
                _ = new Walk(ab);
            }
        }
    }
}