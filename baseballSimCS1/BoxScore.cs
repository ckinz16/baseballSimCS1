namespace baseballSimCS1
{
    internal class BoxScore
    {
        public TeamStats Away { get; } = new();
        public TeamStats Home { get; } = new();
    }

    internal class TeamStats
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

        public void StartInning()
        {
            runsByInning.Add(0);
        }

        public void AddRun()
        {
            runsByInning[^1]++;
        }

        public void AddError()
        {
            Errors++;
        }

        public void AddAtBat(AtBatResult result)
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
