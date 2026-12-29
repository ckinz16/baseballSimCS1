namespace baseballSimCS1
{
    internal class Batter
    {
        public Player Player { get; }
        public int SpotInLineup { get; }
        public Side Side => Player.Side;
        public BattingRatings Ratings => Player.Batting;

        public Batter(Player player, int spotInLineup)
        {
            Player = player;
            SpotInLineup = spotInLineup;
        }
    }
}
