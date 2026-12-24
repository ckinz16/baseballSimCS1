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

        public static Result.Type GetResultType(this HitType type) => type switch
        {
            HitType.SINGLE => Result.Type.SINGLE,
            HitType.DOUBLE => Result.Type.DOUBLE,
            HitType.TRIPLE => Result.Type.TRIPLE,
            HitType.HOMERUN => Result.Type.HOMERUN,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };
    }
}
