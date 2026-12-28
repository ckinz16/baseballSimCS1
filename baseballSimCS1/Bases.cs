namespace baseballSimCS1
{
    /// <summary>
    /// Who is on 1st, 2nd and 3rd, and how they move. Advancing returns the runners who scored.
    /// </summary>
    internal class Bases
    {
        public const int Home = 4;
        private static readonly string[] baseNames = { "1st", "2nd", "3rd" };

        // At most one runner per base. List order is the order runs are reported in
        // when several runners score on one play.
        private List<(Batter Batter, int Base)> runners = new();

        public int RunnerCount => runners.Count;
        public bool RunnerOnFirst => runners.Any(r => r.Base == 1);
        public bool RunnerOnThird => runners.Any(r => r.Base == 3);

        /// <summary>
        /// How many runners have to move when the batter reaches 1st: the unbroken chain from 1st.
        /// </summary>
        public int ForcedRunnerCount =>
            Enumerable.Range(1, 3).TakeWhile(b => runners.Any(r => r.Base == b)).Count();

        /// <summary>
        /// A hit: the batter and every runner move up the same number of bases, and a runner may
        /// try for one more if it isn't blocked by the runner ahead. At most one runner is thrown out
        /// trying, since the defense gets one throw; any runner who scores does so ahead of that out.
        /// </summary>
        public HitAdvance AdvanceOnHit(Batter batter, HitType type)
        {
            int bases = type.GetNumBases();
            List<(Batter Batter, int Base)> moved = new();
            (Batter Runner, int Base)? thrownOut = null;

            // Lead runner first, so each runner knows where the one ahead stopped.
            int baseAhead = Home;
            foreach ((Batter runner, int start) in runners.OrderByDescending(r => r.Base))
            {
                int end = start + bases;
                bool extraBaseIsOpen = end + 1 < baseAhead || end + 1 == Home;
                if (end < Home && extraBaseIsOpen && Probability.TriesForExtraBase(type, start))
                {
                    end++;
                    if (thrownOut == null && Probability.IsThrownOut())
                    {
                        // The base ends up empty, so it doesn't block the runner behind.
                        thrownOut = (runner, end);
                        continue;
                    }
                }
                moved.Add((runner, end));
                baseAhead = end;
            }

            moved.Add((batter, bases));
            runners = moved;
            return new HitAdvance(RemoveScored(), thrownOut);
        }

        /// <summary>
        /// A walk or hit by pitch: the batter takes 1st, and a runner moves up only if every base behind them is full.
        /// </summary>
        public List<Batter> AdvanceForced(Batter batter)
        {
            runners.Add((batter, 0));
            runners = runners.OrderBy(r => r.Base).ToList();

            // Sorted by base, the forced runners are the unbroken chain on 0 (the batter), 1, 2, ...
            for (int i = 0; i < runners.Count && runners[i].Base == i; i++)
            {
                runners[i] = (runners[i].Batter, i + 1);
            }
            return RemoveScored();
        }

        /// <summary>A pitch that gets away or a balk: every runner moves up one base.</summary>
        public List<Batter> AdvanceAll()
        {
            // Lead runner first, so runs are reported in the order they score.
            runners = runners.OrderByDescending(r => r.Base).Select(r => (r.Batter, r.Base + 1)).ToList();
            return RemoveScored();
        }

        /// <summary>
        /// The batter is safe at 1st on an error. Every runner moves up one base, and a runner on 1st
        /// or 2nd may take a second one if the runner ahead isn't on it.
        /// </summary>
        public List<Batter> AdvanceOnError(Batter batter)
        {
            List<(Batter Batter, int Base)> moved = new();

            // Lead runner first, so each runner knows where the one ahead stopped.
            int baseAhead = Home + 1;
            foreach ((Batter runner, int start) in runners.OrderByDescending(r => r.Base))
            {
                int end = start + 1;
                bool extraBaseIsOpen = end + 1 < baseAhead || end + 1 == Home;
                if (end < Home && extraBaseIsOpen && Probability.TakesExtraBaseOnError(start))
                {
                    end++;
                }
                moved.Add((runner, end));
                baseAhead = end;
            }

            moved.Add((batter, 1));
            runners = moved;
            return RemoveScored();
        }

        /// <summary>
        /// The batter makes the only out and the inning goes on. Each runner may move up one base if
        /// the runner ahead isn't still on it. On the ground, runners who are forced always move up.
        /// </summary>
        public List<Batter> AdvanceOnOut(OutKind kind)
        {
            List<(Batter Batter, int Base)> moved = new();
            int forced = kind == OutKind.GROUND ? ForcedRunnerCount : 0;

            // Lead runner first, so each runner knows where the one ahead stopped.
            int baseAhead = Home + 1;
            foreach ((Batter runner, int start) in runners.OrderByDescending(r => r.Base))
            {
                bool nextBaseIsOpen = start + 1 < baseAhead;
                bool movesUp = nextBaseIsOpen && (start <= forced || Probability.AdvancesOnOut(kind, start));
                int end = movesUp ? start + 1 : start;
                moved.Add((runner, end));
                baseAhead = end;
            }

            runners = moved;
            return RemoveScored();
        }

        /// <summary>
        /// A force out that leaves the inning going: the runner heading for forceBase is out, the
        /// batter is safe at 1st, and any other runners move up a base.
        /// </summary>
        public List<Batter> AdvanceOnForceOut(Batter batter, int forceBase)
        {
            runners = runners.Where(r => r.Base != forceBase - 1).Select(r => (r.Batter, r.Base + 1)).ToList();
            List<Batter> scored = RemoveScored();
            runners.Add((batter, 1));
            return scored;
        }

        /// <summary>
        /// A double play that leaves the inning going: the batter and the runner on 1st are out. Any
        /// other runners move up a base on the ground, and stay put on a ball in the air.
        /// </summary>
        public List<Batter> AdvanceOnDoublePlay(OutKind kind)
        {
            int bases = kind == OutKind.GROUND ? 1 : 0;
            runners = runners.Where(r => r.Base != 1).Select(r => (r.Batter, r.Base + bases)).ToList();
            return RemoveScored();
        }

        /// <summary>
        /// A runner on 1st or 2nd may try to steal the next base if it is open. Returns null if nobody
        /// tries. A runner who is caught leaves the bases. With runners on 1st and 3rd, only 1st can go.
        /// </summary>
        public StealAttempt? TrySteal()
        {
            // At most one runner qualifies: 1st needs 2nd to be empty.
            int index = runners.FindIndex(r => r.Base < 3 && !runners.Any(ahead => ahead.Base == r.Base + 1));
            if (index < 0)
            {
                return null;
            }

            (Batter runner, int start) = runners[index];
            int target = start + 1;
            if (!Probability.TriesToSteal(target))
            {
                return null;
            }

            bool safe = Probability.IsStealSafe(target);
            if (safe)
            {
                runners[index] = (runner, target);
            }
            else
            {
                runners.RemoveAt(index);
            }
            return new StealAttempt(runner, target, safe);
        }

        /// <summary>Puts the automatic runner on 2nd. The bases must be empty.</summary>
        public void PlaceOnSecond(Batter runner)
        {
            runners.Add((runner, 2));
        }

        public void Clear()
        {
            runners.Clear();
        }

        /// <summary>e.g. "Bases empty", "Runner on 2nd", "Runners on 1st and 3rd", "Bases loaded"</summary>
        public string GetDescription()
        {
            List<string> occupied = runners.OrderBy(r => r.Base).Select(r => baseNames[r.Base - 1]).ToList();
            return occupied.Count switch
            {
                0 => "Bases empty",
                1 => $"Runner on {occupied[0]}",
                2 => $"Runners on {occupied[0]} and {occupied[1]}",
                _ => "Bases loaded",
            };
        }

        private List<Batter> RemoveScored()
        {
            List<Batter> scored = runners.Where(r => r.Base >= Home).Select(r => r.Batter).ToList();
            runners.RemoveAll(r => r.Base >= Home);
            return scored;
        }
    }

    /// <summary>What happened to the runners on a hit. ThrownOut has the base the runner was trying for.</summary>
    internal record HitAdvance(List<Batter> Scored, (Batter Runner, int Base)? ThrownOut);

    /// <summary>Base is the one the runner tried to steal.</summary>
    internal record StealAttempt(Batter Runner, int Base, bool Safe);
}
