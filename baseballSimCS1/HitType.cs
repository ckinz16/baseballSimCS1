namespace baseballSimCS1
{
    internal enum HitType
    {
        SINGLE,
        DOUBLE,
        TRIPLE,
        HOMERUN,
    }

    internal static class HitTypeExtensions
    {
        public static int GetNumBases(this HitType type) => type switch
        {
            HitType.SINGLE => 1,
            HitType.DOUBLE => 2,
            HitType.TRIPLE => 3,
            HitType.HOMERUN => 4,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };

        public static AtBatResult GetAtBatResult(this HitType type) => type switch
        {
            HitType.SINGLE => AtBatResult.SINGLE,
            HitType.DOUBLE => AtBatResult.DOUBLE,
            HitType.TRIPLE => AtBatResult.TRIPLE,
            HitType.HOMERUN => AtBatResult.HOMERUN,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };
    }
}
