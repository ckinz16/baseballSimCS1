namespace baseballSimCS1
{
    internal class Pitcher
    {
        public Player Player { get; }
        public PitchingRatings Ratings => Player.Pitching;

        public Pitcher(Player player)
        {
            Player = player;
        }
    }
}
