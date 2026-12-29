namespace baseballSimCS1
{
    public class Player
    {
        public int PlayerNumber { get; }
        public Side Side { get; }
        public Position Position { get; private set; }

        // Every player has both, because positions are assigned at random after the roster is made.
        public BattingRatings Batting { get; }
        public PitchingRatings Pitching { get; }

        internal Player(int playerNumber, Side side, BattingRatings batting, PitchingRatings pitching)
        {
            PlayerNumber = playerNumber;
            Side = side;
            Batting = batting;
            Pitching = pitching;
        }

        internal void AssignPosition(Position position)
        {
            Position = position;
        }

        public static string GetPositionAbbr(Position position) => position switch
        {
            Position.PITCHER => "P",
            Position.CATCHER => "C",
            Position.FIRSTBASE => "1B",
            Position.SECONDBASE => "2B",
            Position.THIRDBASE => "3B",
            Position.SHORTSTOP => "SS",
            Position.LEFTFIELD => "LF",
            Position.CENTERFIELD => "CF",
            Position.RIGHTFIELD => "RF",
            Position.DESIGNATEDHITTER => "DH",
            _ => position.ToString(),
        };

        internal static IReadOnlyDictionary<int, Position> PositionsByNumber { get; } = new Dictionary<int, Position>
        {
            {1, Position.PITCHER},
            {2, Position.CATCHER},
            {3, Position.FIRSTBASE},
            {4, Position.SECONDBASE},
            {5, Position.THIRDBASE},
            {6, Position.SHORTSTOP},
            {7, Position.LEFTFIELD},
            {8, Position.CENTERFIELD},
            {9, Position.RIGHTFIELD},
        };
    }
}
