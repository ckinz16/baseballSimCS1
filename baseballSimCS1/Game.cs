namespace baseballSimCS1
{
    internal class Game
    {
        public Inning inning;
        public int inningNum;
        public bool topInning;
        public readonly Bases bases;
        public List<Result> results;
        public AtBat ab;
        public Roster homeTeamRoster;
        public Roster awayTeamRoster;
        public Lineup homeTeam;
        public Lineup awayTeam;
        public bool gameIsOver = false;

        public int HomeScore => homeTeam.runs;
        public int AwayScore => awayTeam.runs;

        public Game()
        {
            // Team names are shown in every score line and the line score.
            homeTeamRoster = new Roster("Home", true);
            awayTeamRoster = new Roster("Away", false);
            homeTeam = new Lineup(homeTeamRoster);
            awayTeam = new Lineup(awayTeamRoster);

            Console.WriteLine($"{awayTeamRoster.teamName} at {homeTeamRoster.teamName}");
            Console.WriteLine(awayTeam.GetLineupStr());
            Console.WriteLine(homeTeam.GetLineupStr());

            inningNum = 1;
            topInning = true;
            inning = new();
            bases = new();
            results = new();

            AnnounceHalfInning();
            ab = new(this);
        }

        public void PlayBall()
        {
            while (!gameIsOver)
            {
                // All game logic happens here
                // This instance of ab is reset upon new at bats
                ab.Pitch();

            }
        }

        /// <summary>Flips top/bottom (moving to the next inning after a bottom half) and clears outs and bases.</summary>
        public void StartNextHalfInning()
        {
            if (!topInning)
            {
                inningNum++;
            }
            topInning = !topInning;

            inning = new();
            bases.Clear();

            AnnounceHalfInning();
        }

        /// <summary>Scores every runner who came home on a play, then checks once for a walk-off.</summary>
        public void ScoreRuns(List<Batter> scoredRunners)
        {
            foreach (Batter runner in scoredRunners)
            {
                ScoreRun(runner);
            }

            if (scoredRunners.Count > 0 && GameIsOver())
            {
                EndGame();
            }
        }

        private void ScoreRun(Batter runner)
        {
            Lineup team = runner.homeTeam ? homeTeam : awayTeam;
            team.runs++;
            results.Add(new Result(this, Result.Type.RUNSCORED, runner));
        }

        private void AnnounceHalfInning()
        {
            Console.WriteLine();
            Console.WriteLine($"--- {Inning.GetCurrentInningStr(inningNum, topInning)} | {GetScoreStr()} ---");
        }

        public bool GameIsOver()
        {
            return

                inningNum >= 9 &&

                // Home Team wins
                (
                    ((topInning && inning.outs == 3) || !topInning) &&
                    HomeScore > AwayScore
                )
                ||
                // Away Team wins
                (
                    inningNum >= 9 && !topInning && inning.outs == 3 && AwayScore > HomeScore
                );
        }

        public string GetScoreStr()
        {
            return $"{awayTeamRoster.teamName} {AwayScore}, {homeTeamRoster.teamName} {HomeScore}";
        }

        public void EndGame()
        {
            if (gameIsOver)
            {
                return;
            }
            gameIsOver = true;

            string winner = HomeScore > AwayScore ? homeTeamRoster.teamName : awayTeamRoster.teamName;
            Console.WriteLine();
            Console.WriteLine($"FINAL (seed {Rng.Seed}): {GetScoreStr()}. {winner} wins.");
            Console.WriteLine();
            Console.WriteLine(GetLineScore());
        }

        /// <summary>
        /// Runs per inning plus R and H. X marks a half-inning the home team didn't need to bat.
        /// </summary>
        public string GetLineScore()
        {
            bool homeBattedLast = !topInning;
            int nameWidth = Math.Max(awayTeamRoster.teamName.Length, homeTeamRoster.teamName.Length);

            string Row(string name, bool home)
            {
                string row = name.PadRight(nameWidth);
                for (int i = 1; i <= inningNum; i++)
                {
                    bool batted = !home || i < inningNum || homeBattedLast;
                    string cell = batted
                        ? results.Count(r => r.resultType == Result.Type.RUNSCORED && r.inningNum == i && r.batter.homeTeam == home).ToString()
                        : "X";
                    row += cell.PadLeft(3);
                }
                int runs = home ? HomeScore : AwayScore;
                int hits = results.Count(r => r.IsHit() && r.batter.homeTeam == home);
                return row + "  " + runs.ToString().PadLeft(3) + hits.ToString().PadLeft(3);
            }

            string header = "".PadRight(nameWidth);
            for (int i = 1; i <= inningNum; i++)
            {
                header += i.ToString().PadLeft(3);
            }
            header += "  " + "R".PadLeft(3) + "H".PadLeft(3);

            return string.Join(Environment.NewLine, header, Row(awayTeamRoster.teamName, false), Row(homeTeamRoster.teamName, true));
        }
    }
}
