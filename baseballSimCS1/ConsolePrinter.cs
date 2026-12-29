namespace baseballSimCS1
{
    /// <summary>
    /// Prints one game's play-by-play to the console. Pass Print to a Game as its onEvent.
    /// The wording comes from PlayByPlayText; this class only lays it out.
    /// </summary>
    internal class ConsolePrinter
    {
        private readonly PlayByPlayText text = new();

        // Outcome lines sit two spaces in, under the at-bat; pitches sit four spaces in.
        public void Print(GameEvent gameEvent)
        {
            if (text.Describe(gameEvent) is not string line)
            {
                return;
            }

            switch (gameEvent)
            {
                case GameStarted e:
                    Console.WriteLine(line);
                    Console.WriteLine(PlayByPlayText.DescribeLineup(e.Away));
                    Console.WriteLine(PlayByPlayText.DescribeLineup(e.Home));
                    break;

                case HalfInningStarted:
                    Console.WriteLine();
                    Console.WriteLine($"--- {line} ---");
                    break;

                case AutomaticRunnerPlaced or AtBatStarted:
                    Console.WriteLine(line);
                    break;

                case PitchThrown:
                    Console.WriteLine($"    {line}");
                    break;

                case RunScored:
                    Console.WriteLine($"  * {line}");
                    break;

                case GameEnded e:
                    Console.WriteLine();
                    Console.WriteLine(line);
                    Console.WriteLine();
                    Console.WriteLine(GetLineScore(e.BoxScore));
                    break;

                default:
                    Console.WriteLine($"  {line}");
                    break;
            }
        }

        /// <summary>
        /// Runs per inning plus R, H and E. X marks a half-inning the home team didn't need to bat.
        /// </summary>
        private string GetLineScore(BoxScore boxScore)
        {
            // The away team bats in every inning.
            int innings = boxScore.Away.RunsByInning.Count;
            int nameWidth = Math.Max(text.AwayName.Length, text.HomeName.Length);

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

            return string.Join(Environment.NewLine, header, Row(text.AwayName, boxScore.Away), Row(text.HomeName, boxScore.Home));
        }
    }
}
