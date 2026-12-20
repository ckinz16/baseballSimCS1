namespace baseballSimCS1
{
    internal class Player
    {
        public int playerNumber;
        public bool homeTeam;
        public bool awayTeam;
        public Position position;

        public Player(int playerNumber, bool homeTeam)
        {
            this.playerNumber = playerNumber;
            this.homeTeam = homeTeam;
            awayTeam = !homeTeam;
        }


        public enum Position
        {
            PITCHER,
            CATCHER,
            FIRSTBASE,
            SECONDBASE,
            THIRDBASE,
            SHORTSTOP,
            LEFTFIELD,
            CENTERFIELD,
            RIGHTFIELD,
            DESIGNATEDHITTER,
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

        public static Dictionary<int, Position> posNumToPosTypeDict = new()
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
