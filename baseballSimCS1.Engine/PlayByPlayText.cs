namespace baseballSimCS1
{
    /// <summary>
    /// The play-by-play wording for one game, shared by every app that shows it. Pass it the game's
    /// events in order, starting with GameStarted. Layout, such as indenting, is up to the app.
    /// </summary>
    public class PlayByPlayText
    {
        public string AwayName { get; private set; } = "";
        public string HomeName { get; private set; } = "";

        /// <summary>
        /// One line of text for the event. Null for the last pitch of an at-bat, because the
        /// AtBatEnded event that follows says what happened.
        /// </summary>
        public string? Describe(GameEvent gameEvent)
        {
            switch (gameEvent)
            {
                case GameStarted e:
                    AwayName = e.Away.Roster.TeamName;
                    HomeName = e.Home.Roster.TeamName;
                    return $"{AwayName} at {HomeName}";

                case HalfInningStarted e:
                    return $"{GetCurrentInningStr(e.InningNum, e.TopInning)} | {GetScoreStr(e.AwayScore, e.HomeScore)}";

                case AutomaticRunnerPlaced e:
                    return $"#{e.Runner.Player.PlayerNumber} starts the inning on 2nd";

                case AtBatStarted e:
                    // e.g. "#4 SS vs. P #17 | Runner on 1st, 1 out"
                    return $"{GetPlayerStr(e.Batter.Player)} vs. P #{e.Pitcher.Player.PlayerNumber} | {e.BasesDescription}, {GetOutsStr(e.Outs)}";

                case PitchThrown e:
                    return e.EndedAtBat ? null : $"{GetPitchStr(e.Type)}, {e.Balls}-{e.Strikes}";

                case AtBatEnded e:
                    return GetResultStr(e);

                case RunScored e:
                    return $"RUN: #{e.Runner.Player.PlayerNumber} scores. {GetScoreStr(e.AwayScore, e.HomeScore)}";

                case RunnerThrownOut e:
                    return $"#{e.Runner.Player.PlayerNumber} thrown out at {GetBaseStr(e.Base)}, {GetOutsStr(e.Outs)}";

                case StealAttempted e:
                    return $"#{e.Runner.Player.PlayerNumber} "
                        + (e.Safe ? $"steals {GetBaseStr(e.Base)}" : $"caught stealing {GetBaseStr(e.Base)}, {GetOutsStr(e.Outs)}");

                case RunnersMovedUp e:
                    // e.g. "Pitch gets away, runners move up: Runners on 2nd and 3rd"
                    return $"{(e.OnBalk ? "Balk" : "Pitch gets away")}, runners move up: {e.BasesDescription}";

                case GameEnded e:
                    int away = e.BoxScore.Away.Runs;
                    int home = e.BoxScore.Home.Runs;
                    return $"FINAL (seed {e.Seed}): {GetScoreStr(away, home)}. {(home > away ? HomeName : AwayName)} wins.";

                default:
                    throw new ArgumentOutOfRangeException(nameof(gameEvent), gameEvent, null);
            }
        }

        /// <summary>One line, in batting order: "Away lineup: #4 SS, #31 1B, ...; P #81"</summary>
        public static string DescribeLineup(Lineup lineup)
        {
            string order = string.Join(", ", lineup.Batters.Select(b => GetPlayerStr(b.Player)));
            return $"{lineup.Roster.TeamName} lineup: {order}; P #{lineup.Pitcher.Player.PlayerNumber}";
        }

        private string GetScoreStr(int awayScore, int homeScore)
        {
            return $"{AwayName} {awayScore}, {HomeName} {homeScore}";
        }

        private static string GetPlayerStr(Player player)
        {
            return $"#{player.PlayerNumber} {Player.GetPositionAbbr(player.Position)}";
        }

        private static string GetPitchStr(PitchType type) => type switch
        {
            PitchType.BALL => "Ball",
            PitchType.CALLEDSTRIKE => "Called strike",
            PitchType.SWINGINGSTRIKE => "Swinging strike",
            PitchType.FOUL => "Foul",
            _ => type.ToString(),
        };

        private static string GetResultStr(AtBatEnded e) => e.Result switch
        {
            AtBatResult.SINGLE => "Single",
            AtBatResult.DOUBLE => "Double",
            AtBatResult.TRIPLE => "Triple",
            AtBatResult.HOMERUN => "HOME RUN",
            AtBatResult.REACHEDONERROR => "Reached on error",
            AtBatResult.WALK => "Walk",
            AtBatResult.HITBYPITCH => "Hit by pitch",
            AtBatResult.OUT => $"{(e.OutKind == OutKind.AIR ? "Caught in the air" : "Groundout")}, {GetOutsStr(e.Outs)}",
            AtBatResult.FORCEOUT => $"Groundout, runner forced out at {GetBaseStr(e.ForceBase!.Value)} and batter safe at 1st, {GetOutsStr(e.Outs)}",
            AtBatResult.DOUBLEPLAY => $"Double play {GetOutKindStr(e.OutKind)}, {GetOutsStr(e.Outs)}",
            AtBatResult.TRIPLEPLAY => $"Triple play {GetOutKindStr(e.OutKind)}, {GetOutsStr(e.Outs)}",
            AtBatResult.STRIKEOUTSWINGING => $"Strikeout swinging, {GetOutsStr(e.Outs)}",
            AtBatResult.STRIKEOUTLOOKING => $"Strikeout looking, {GetOutsStr(e.Outs)}",
            _ => e.Result.ToString(),
        };

        private static string GetBaseStr(int baseNum) => baseNum == Bases.Home ? "home" : Ordinal(baseNum);

        private static string GetOutKindStr(OutKind? outKind) =>
            outKind == OutKind.AIR ? "on a ball in the air" : "on a ground ball";

        private static string GetOutsStr(int outs) => outs == 1 ? "1 out" : $"{outs} outs";

        private static string GetCurrentInningStr(int inningNum, bool topInning)
        {
            return (topInning ? "Top" : "Bottom") + " of the " + Ordinal(inningNum);
        }

        private static string Ordinal(int n)
        {
            string suffix = (n % 100) is 11 or 12 or 13 ? "th" : (n % 10) switch
            {
                1 => "st",
                2 => "nd",
                3 => "rd",
                _ => "th",
            };
            return n + suffix;
        }
    }
}
