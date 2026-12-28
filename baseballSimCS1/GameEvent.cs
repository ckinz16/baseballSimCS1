namespace baseballSimCS1
{
    /// <summary>
    /// Something that happened in a game, in order. Each event carries the values as they were
    /// at that moment, so a listener can use them later without looking at the live Game.
    /// </summary>
    internal abstract record GameEvent;

    internal record GameStarted(Lineup Away, Lineup Home) : GameEvent;

    internal record HalfInningStarted(int InningNum, bool TopInning, int AwayScore, int HomeScore) : GameEvent;

    /// <summary>An extra half-inning started with Runner on 2nd.</summary>
    internal record AutomaticRunnerPlaced(Batter Runner) : GameEvent;

    internal record AtBatStarted(Batter Batter, Pitcher Pitcher, string BasesDescription, int Outs) : GameEvent;

    /// <summary>Balls and Strikes include this pitch, so they reach 4 or 3 on a walk or strikeout.</summary>
    internal record PitchThrown(PitchType Type, int Balls, int Strikes, bool EndedAtBat) : GameEvent;

    /// <summary>
    /// OutKind is set only for an out on a ball in play, and ForceBase (4 is home) only for a force out.
    /// </summary>
    internal record AtBatEnded(
        Batter Batter, AtBatResult Result, int Outs, OutKind? OutKind = null, int? ForceBase = null) : GameEvent;

    internal record RunScored(Batter Runner, int AwayScore, int HomeScore) : GameEvent;

    /// <summary>A runner was out trying for Base (4 is home). Outs includes this one.</summary>
    internal record RunnerThrownOut(Batter Runner, int Base, int Outs) : GameEvent;

    /// <summary>A runner tried to steal Base. Outs includes this one if they were caught.</summary>
    internal record StealAttempted(Batter Runner, int Base, bool Safe, int Outs) : GameEvent;

    /// <summary>
    /// Every runner moved up a base, on a balk or a pitch that got away (a wild pitch or passed ball).
    /// BasesDescription is from after the move, and includes the batter if the pitch was ball four.
    /// </summary>
    internal record RunnersMovedUp(bool OnBalk, string BasesDescription) : GameEvent;

    internal record GameEnded(int Seed, BoxScore BoxScore) : GameEvent;
}
