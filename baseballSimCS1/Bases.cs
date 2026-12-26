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

        /// <summary>
        /// A double play that leaves the inning going: the runner on 1st is out at 2nd and the batter
        /// is out at 1st, while any other runners move up a base.
        /// </summary>
        public List<Batter> AdvanceOnDoublePlay()
        {
            runners = runners.Where(r => r.Base != 1).Select(r => (r.Batter, r.Base + 1)).ToList();
            return RemoveScored();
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
}
