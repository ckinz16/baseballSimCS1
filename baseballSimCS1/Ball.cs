namespace baseballSimCS1
{
    internal class Ball
    {
        public Ball(Game game, Batter batter, Count count)
        {
            count.AddBall();
            Console.WriteLine($"Ball, {count.GetCount()}");
            if (count.balls == 4)        
            {
                _ = new Walk(game, batter, count);
            }
        }
    }
}