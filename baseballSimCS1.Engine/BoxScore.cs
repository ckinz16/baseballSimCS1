namespace baseballSimCS1
{
    public class BoxScore
    {
        public TeamStats Away { get; } = new();
        public TeamStats Home { get; } = new();
    }

    public class TeamStats
    {
        // One entry per half-inning this team has batted in.
        private readonly List<int> runsByInning = new();

        public IReadOnlyList<int> RunsByInning => runsByInning;
        public int Runs => runsByInning.Sum();
        public int Hits { get; private set; }
        public int Walks { get; private set; }
        public int HitByPitches { get; private set; }
        public int Strikeouts { get; private set; }
        public int PlateAppearances { get; private set; }

        /// <summary>Errors this team made in the field. The other stats are from its own at-bats.</summary>
        public int Errors { get; private set; }

        internal void StartInning()
        {
            runsByInning.Add(0);
        }

        internal void AddRun()
        {
            runsByInning[^1]++;
        }

        internal void AddError()
        {
            Errors++;
        }

        internal void AddAtBat(AtBatResult result)
        {
            PlateAppearances++;
            switch (result)
            {
                case AtBatResult.SINGLE:
                case AtBatResult.DOUBLE:
                case AtBatResult.TRIPLE:
                case AtBatResult.HOMERUN:
                    Hits++;
                    break;
                case AtBatResult.WALK:
                    Walks++;
                    break;
                case AtBatResult.HITBYPITCH:
                    HitByPitches++;
                    break;
                case AtBatResult.STRIKEOUTSWINGING:
                case AtBatResult.STRIKEOUTLOOKING:
                    Strikeouts++;
                    break;
            }
        }
    }
}
