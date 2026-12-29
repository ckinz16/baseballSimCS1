namespace baseballSimCS1
{
    /// <summary>
    /// Simulates one game. It prints nothing: pass onEvent to follow the play-by-play,
    /// or leave it out and use the box score that Simulate returns.
    /// </summary>
    internal class Game
    {
        private const int RegulationInnings = 9;

        private readonly Action<GameEvent>? onEvent;
        private readonly int seed;
        private readonly BoxScore boxScore = new();
        private readonly Bases bases = new();
        private readonly Lineup homeTeam;
        private readonly Lineup awayTeam;
        private Inning inning = new();
        private int inningNum = 1;
        private bool topInning = true;
        private bool gameIsOver = false;

        private int HomeScore => boxScore.Home.Runs;
        private int AwayScore => boxScore.Away.Runs;
        private TeamStats BattingStats => topInning ? boxScore.Away : boxScore.Home;
        private TeamStats FieldingStats => topInning ? boxScore.Home : boxScore.Away;

        public Game(Action<GameEvent>? onEvent = null)
        {
            this.onEvent = onEvent;
            seed = Rng.Seed;

            // Team names are shown in every score line and the line score.
            Roster homeTeamRoster = new("Home", Side.HOME);
            Roster awayTeamRoster = new("Away", Side.AWAY);
            homeTeam = new Lineup(homeTeamRoster);
            awayTeam = new Lineup(awayTeamRoster);
        }

        /// <summary>Plays the game to the end. Calling it again returns the same box score.</summary>
        public BoxScore Simulate()
        {
            if (gameIsOver)
            {
                return boxScore;
            }

            Emit(new GameStarted(awayTeam, homeTeam));
            StartHalfInning();

            while (!gameIsOver)
            {
                PlayAtBat();
            }

            return boxScore;
        }

        private void Emit(GameEvent gameEvent)
        {
            onEvent?.Invoke(gameEvent);
        }

        private void PlayAtBat()
        {
            Lineup batting = topInning ? awayTeam : homeTeam;
            Lineup fielding = topInning ? homeTeam : awayTeam;
            AtBat ab = new(batting.BatterDueUp, fielding.Pitcher);
            Emit(new AtBatStarted(ab.Batter, ab.Pitcher, bases.GetDescription(), inning.Outs));

            bool atBatOver = false;
            while (!atBatOver)
            {
                if (bases.TrySteal() is StealAttempt steal)
                {
                    RecordSteal(steal);
                    if (inning.Outs == 3)
                    {
                        // Not a finished at-bat: the same batter leads off the team's next inning.
                        EndHalfInning();
                        return;
                    }
                }
                if (bases.RunnerCount > 0 && Probability.IsBalk())
                {
                    MoveRunnersUp(onBalk: true);
                    if (gameIsOver)
                    {
                        return;
                    }
                }
                atBatOver = ApplyPitch(ab, ab.Pitch());
            }
            batting.MoveToNextBatter();
        }

        /// <summary>The one place a pitch changes the game. Returns true if it ended the at-bat or the game.</summary>
        private bool ApplyPitch(AtBat ab, PitchResult pitch)
        {
            AtBatResult? result = null;
            OutKind? outKind = null;
            switch (pitch.Type)
            {
                case PitchType.BALL:
                    if (ab.Count.AddBall()) result = AtBatResult.WALK;
                    break;
                case PitchType.CALLEDSTRIKE:
                    if (ab.Count.AddStrike()) result = AtBatResult.STRIKEOUTLOOKING;
                    break;
                case PitchType.SWINGINGSTRIKE:
                    if (ab.Count.AddStrike()) result = AtBatResult.STRIKEOUTSWINGING;
                    break;
                case PitchType.FOUL:
                    ab.Count.AddFoul();
                    break;
                case PitchType.HITBYPITCH:
                    result = AtBatResult.HITBYPITCH;
                    break;
                case PitchType.OUTINPLAY:
                    (result, outKind) = Probability.GetInPlayOut(inning.Outs, bases.RunnerCount, bases.RunnerOnFirst);
                    break;
                case PitchType.ERROR:
                    result = AtBatResult.REACHEDONERROR;
                    break;
                case PitchType.HIT:
                    result = pitch.HitType!.Value.GetAtBatResult();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(pitch), pitch, null);
            }

            Emit(new PitchThrown(pitch.Type, ab.Count.Balls, ab.Count.Strikes, result != null));

            bool gotAway = PitchGetsAway(pitch.Type, result);

            if (result == null)
            {
                if (gotAway)
                {
                    MoveRunnersUp(onBalk: false);
                }
                return gameIsOver;
            }

            if (pitch.HitType is HitType hitType)
            {
                RecordHit(ab.Batter, hitType);
            }
            else if (result is AtBatResult.WALK or AtBatResult.HITBYPITCH)
            {
                RecordFreeBase(ab.Batter, result.Value, gotAway);
            }
            else if (result == AtBatResult.REACHEDONERROR)
            {
                RecordError(ab.Batter);
            }
            else
            {
                RecordOut(ab.Batter, result.Value, outKind, gotAway);
            }
            return true;
        }

        /// <summary>
        /// Only a ball or an unhit strike can get away, and it only matters with runners on. On a
        /// strikeout that ends the inning nobody can move up.
        /// </summary>
        private bool PitchGetsAway(PitchType type, AtBatResult? result)
        {
            bool isUnhit = type is PitchType.BALL or PitchType.CALLEDSTRIKE or PitchType.SWINGINGSTRIKE;
            bool isThirdOut = inning.Outs == 2
                && result is AtBatResult.STRIKEOUTLOOKING or AtBatResult.STRIKEOUTSWINGING;
            return isUnhit && !isThirdOut && bases.RunnerCount > 0
                && Probability.PitchGetsAway(type, bases.RunnerOnThird);
        }

        private void MoveRunnersUp(bool onBalk)
        {
            List<Batter> scored = bases.AdvanceAll();
            Emit(new RunnersMovedUp(onBalk, bases.GetDescription()));
            ScoreRuns(scored);
        }

        private void RecordHit(Batter batter, HitType type)
        {
            RecordAtBat(batter, type.GetAtBatResult());
            HitAdvance advance = bases.AdvanceOnHit(batter, type);
            ScoreRuns(advance.Scored);

            // A walk-off run ends the game before the throw matters.
            if (!gameIsOver && advance.ThrownOut is (Batter runner, int targetBase))
            {
                inning.AddOuts(1);
                Emit(new RunnerThrownOut(runner, targetBase, inning.Outs));
                if (inning.Outs == 3)
                {
                    EndHalfInning();
                }
            }
        }

        /// <summary>
        /// A walk or hit by pitch: the batter is awarded 1st. If ball four got away, every runner
        /// moves up a base, not only the forced ones.
        /// </summary>
        private void RecordFreeBase(Batter batter, AtBatResult result, bool gotAway)
        {
            RecordAtBat(batter, result);
            if (!gotAway)
            {
                ScoreRuns(bases.AdvanceForced(batter));
                return;
            }

            // 1st is empty once the runners have moved, so the batter forces nobody.
            List<Batter> scored = bases.AdvanceAll();
            bases.AdvanceForced(batter);
            Emit(new RunnersMovedUp(OnBalk: false, bases.GetDescription()));
            ScoreRuns(scored);
        }

        /// <summary>The batter is safe at 1st on an error by the fielding team, and nobody is out.</summary>
        private void RecordError(Batter batter)
        {
            FieldingStats.AddError();
            RecordAtBat(batter, AtBatResult.REACHEDONERROR);
            ScoreRuns(bases.AdvanceOnError(batter));
        }

        /// <summary>OutKind is null for a strikeout, the only out where the pitch can get away.</summary>
        private void RecordOut(Batter batter, AtBatResult result, OutKind? outKind, bool gotAway)
        {
            int? forceBase = result == AtBatResult.FORCEOUT
                ? Probability.GetForceBase(inning.Outs, bases.ForcedRunnerCount)
                : null;

            inning.AddOuts(result switch
            {
                AtBatResult.DOUBLEPLAY => 2,
                AtBatResult.TRIPLEPLAY => 3,
                _ => 1,
            });
            RecordAtBat(batter, result, outKind, forceBase);

            // Runners move only when the inning goes on: the third out here is always the batter
            // before reaching 1st, a force out or a double play, so no run scores on it.
            if (inning.Outs == 3)
            {
                EndHalfInning();
            }
            else if (outKind is OutKind kind)
            {
                ScoreRuns(result switch
                {
                    AtBatResult.DOUBLEPLAY => bases.AdvanceOnDoublePlay(kind),
                    AtBatResult.FORCEOUT => bases.AdvanceOnForceOut(batter, forceBase!.Value),
                    _ => bases.AdvanceOnOut(kind),
                });
            }
            else if (gotAway)
            {
                MoveRunnersUp(onBalk: false);
            }
        }

        private void RecordSteal(StealAttempt steal)
        {
            if (!steal.Safe)
            {
                inning.AddOuts(1);
            }
            Emit(new StealAttempted(steal.Runner, steal.Base, steal.Safe, inning.Outs));
        }

        private void RecordAtBat(Batter batter, AtBatResult result, OutKind? outKind = null, int? forceBase = null)
        {
            BattingStats.AddAtBat(result);
            Emit(new AtBatEnded(batter, result, inning.Outs, outKind, forceBase));
        }

        /// <summary>Scores every runner who came home on a play, then checks once for a walk-off.</summary>
        private void ScoreRuns(List<Batter> scoredRunners)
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
            BattingStats.AddRun();
            Emit(new RunScored(runner, AwayScore, HomeScore));
        }

        /// <summary>After the third out: ends the game if it is decided, otherwise plays on.</summary>
        private void EndHalfInning()
        {
            if (GameIsOver())
            {
                EndGame();
            }
            else
            {
                StartNextHalfInning();
            }
        }

        /// <summary>Flips top/bottom, moving to the next inning after a bottom half.</summary>
        private void StartNextHalfInning()
        {
            if (!topInning)
            {
                inningNum++;
            }
            topInning = !topInning;

            StartHalfInning();
        }

        /// <summary>
        /// Clears the outs and bases for the current half-inning. Extra innings start with a runner on 2nd.
        /// </summary>
        private void StartHalfInning()
        {
            inning = new();
            bases.Clear();
            BattingStats.StartInning();
            Emit(new HalfInningStarted(inningNum, topInning, AwayScore, HomeScore));

            if (inningNum > RegulationInnings)
            {
                PlaceAutomaticRunner();
            }
        }

        /// <summary>The automatic runner is the player just before the half-inning's first batter in the order.</summary>
        private void PlaceAutomaticRunner()
        {
            Batter runner = (topInning ? awayTeam : homeTeam).BatterBeforeDueUp;
            bases.PlaceOnSecond(runner);
            Emit(new AutomaticRunnerPlaced(runner));
        }

        private bool GameIsOver()
        {
            return

                inningNum >= RegulationInnings &&

                // Home Team wins
                (
                    ((topInning && inning.Outs == 3) || !topInning) &&
                    HomeScore > AwayScore
                )
                ||
                // Away Team wins
                (
                    inningNum >= RegulationInnings && !topInning && inning.Outs == 3 && AwayScore > HomeScore
                );
        }

        private void EndGame()
        {
            gameIsOver = true;
            Emit(new GameEnded(seed, boxScore));
        }
    }
}
