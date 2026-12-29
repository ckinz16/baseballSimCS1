namespace baseballSimCS1
{
    public class Pitcher
    {
        public Player Player { get; }
        public PitchingRatings Ratings => Player.Pitching;

        internal Pitcher(Player player)
        {
            Player = player;
        }
    }
}
