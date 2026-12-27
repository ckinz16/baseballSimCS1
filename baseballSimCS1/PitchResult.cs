namespace baseballSimCS1
{
    /// <summary>What one pitch did. HitType is set only when Type is HIT.</summary>
    internal record PitchResult(PitchType Type, HitType? HitType = null);

    internal enum PitchType
    {
        BALL,
        CALLEDSTRIKE,
        SWINGINGSTRIKE,
        FOUL,
        HITBYPITCH,
        OUTINPLAY,
        ERROR,
        HIT,
    }
}
