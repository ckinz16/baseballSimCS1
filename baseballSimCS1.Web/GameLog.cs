namespace baseballSimCS1.Web
{
    /// <summary>
    /// Collects one game's play-by-play for the page. Pass Add to a Game as its onEvent.
    /// The wording comes from PlayByPlayText; this class only groups it and picks a style for each line.
    /// </summary>
    internal class GameLog
    {
        private readonly PlayByPlayText text = new();
        private readonly List<HalfInning> halfInnings = new();

        public string AwayName => text.AwayName;
        public string HomeName => text.HomeName;

        public IReadOnlyList<string> Lineups { get; private set; } = [];
        public IReadOnlyList<HalfInning> HalfInnings => halfInnings;

        /// <summary>The final score, set when the game ends.</summary>
        public string Result { get; private set; } = "";

        public void Add(GameEvent gameEvent)
        {
            if (text.Describe(gameEvent) is not string line)
            {
                return;
            }

            switch (gameEvent)
            {
                case GameStarted e:
                    Lineups = [PlayByPlayText.DescribeLineup(e.Away), PlayByPlayText.DescribeLineup(e.Home)];
                    break;

                case HalfInningStarted:
                    halfInnings.Add(new HalfInning(line, new List<LogLine>()));
                    break;

                case GameEnded:
                    Result = line;
                    break;

                default:
                    halfInnings[^1].Lines.Add(new LogLine(line, GetCssClass(gameEvent)));
                    break;
            }
        }

        private static string GetCssClass(GameEvent gameEvent) => gameEvent switch
        {
            AutomaticRunnerPlaced or AtBatStarted => "at-bat",
            PitchThrown => "pitch",
            RunScored => "run",
            _ => "outcome",
        };
    }

    internal record HalfInning(string Title, List<LogLine> Lines);

    internal record LogLine(string Text, string CssClass);
}
