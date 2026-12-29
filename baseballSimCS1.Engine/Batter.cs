namespace baseballSimCS1
{
    public class Batter
    {
        public Player Player { get; }
        public int SpotInLineup { get; }
        public Side Side => Player.Side;
        public BattingRatings Ratings => Player.Batting;

        internal Batter(Player player, int spotInLineup)
        {
            Player = player;
            SpotInLineup = spotInLineup;
        }
    }
}
