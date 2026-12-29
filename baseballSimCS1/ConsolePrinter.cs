namespace baseballSimCS1
{
    /// <summary>
    /// Turns one game's events into play-by-play text. Pass Print to a Game as its onEvent.
    /// </summary>
    internal class ConsolePrinter
    {
        private string awayName = "";
        private string homeName = "";

        // Outcome lines sit two spaces in, under the at-bat; pitches sit four spaces in.
        public void Print(GameEvent gameEvent)
        {
            switch (gameEvent)
            {
                case GameStarted e:
                    awayName = e.Away.Roster.TeamName;
                    homeName = e.Home.Roster.TeamName;
                    Console.WriteLine($"{awayName} at {homeName}");
                    Console.WriteLine(GetLineupStr(e.Away));
                    Console.WriteLine(GetLineupStr(e.Home));
                    break;

                case HalfInningStarted e:
                    Console.WriteLine();
                    Console.WriteLine($"--- {GetCurrentInningStr(e.InningNum, e.TopInning)} | {GetScoreStr(e.AwayScore, e.HomeScore)} ---");
                    break;

                case AutomaticRunnerPlaced e:
                    Console.WriteLine($"#{e.Runner.Player.PlayerNumber} starts the inning on 2nd");
                    break;

                case AtBatStarted e:
                    // e.g. "#4 SS vs. P #17 | Runner on 1st, 1 out"
                    Console.WriteLine($"{GetPlayerStr(e.Batter.Player)} vs. P #{e.Pitcher.Player.PlayerNumber} | {e.BasesDescription}, {GetOutsStr(e.Outs)}");
                    break;

                case PitchThrown e:
                    // The last pitch of an at-bat goes straight to the outcome line.
                    if (!e.EndedAtBat)
                    {
                        Console.WriteLine($"    {GetPitchStr(e.Type)}, {e.Balls}-{e.Strikes}");
                    }
                    break;

                case AtBatEnded e:
                    Console.WriteLine($"  {GetResultStr(e)}");
                    break;

                case RunScored e:
                    Console.WriteLine($"  * RUN: #{e.Runner.Player.PlayerNumber} scores. {GetScoreStr(e.AwayScore, e.HomeScore)}");
                    break;

                case RunnerThrownOut e:
                    Console.WriteLine($"  #{e.Runner.Player.PlayerNumber} thrown out at {GetBaseStr(e.Base)}, {GetOutsStr(e.Outs)}");
                    break;

                case StealAttempted e:
                    Console.WriteLine($"  #{e.Runner.Player.PlayerNumber} "
                        + (e.Safe ? $"steals {GetBaseStr(e.Base)}" : $"caught stealing {GetBaseStr(e.Base)}, {GetOutsStr(e.Outs)}"));
                    break;

                case RunnersMovedUp e:
                    // e.g. "Pitch gets away, runners move up: Runners on 2nd and 3rd"
                    Console.WriteLine($"  {(e.OnBalk ? "Balk" : "Pitch gets away")}, runners move up: {e.BasesDescription}");
                    break;

                case GameEnded e:
                    int away = e.BoxScore.Away.Runs;
                    int home = e.BoxScore.Home.Runs;
                    Console.WriteLine();
                    Console.WriteLine($"FINAL (seed {e.Seed}): {GetScoreStr(away, home)}. {(home > away ? homeName : awayName)} wins.");
                    Console.WriteLine();
                    Console.WriteLine(GetLineScore(e.BoxScore));
                    break;
            }
        }

        private string GetScoreStr(int awayScore, int homeScore)
        {
            return $"{awayName} {awayScore}, {homeName} {homeScore}";
        }

        /// <summary>
        /// Runs per inning plus R, H and E. X marks a half-inning the home team didn't need to bat.
        /// </summary>
        private string GetLineScore(BoxScore boxScore)
        {
            // The away team bats in every inning.
            int innings = boxScore.Away.RunsByInning.Count;
            int nameWidth = Math.Max(awayName.Length, homeName.Length);

            string Row(string name, TeamStats team)
            {
                string row = name.PadRight(nameWidth);
                for (int i = 0; i < innings; i++)
                {
                    string cell = i < team.RunsByInning.Count ? team.RunsByInning[i].ToString() : "X";
                    row += cell.PadLeft(3);
                }
                return row + "  " + team.Runs.ToString().PadLeft(3) + team.Hits.ToString().PadLeft(3)
                    + team.Errors.ToString().PadLeft(3);
            }

            string header = "".PadRight(nameWidth);
            for (int i = 1; i <= innings; i++)
            {
                header += i.ToString().PadLeft(3);
            }
            header += "  " + "R".PadLeft(3) + "H".PadLeft(3) + "E".PadLeft(3);

            return string.Join(Environment.NewLine, header, Row(awayName, boxScore.Away), Row(homeName, boxScore.Home));
        }

        /// <summary>One line, in batting order: "Away lineup: #4 SS, #31 1B, ...; P #81"</summary>
        private static string GetLineupStr(Lineup lineup)
        {
            string order = string.Join(", ", lineup.Batters.Select(b => GetPlayerStr(b.Player)));
            return $"{lineup.Roster.TeamName} lineup: {order}; P #{lineup.Pitcher.Player.PlayerNumber}";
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
