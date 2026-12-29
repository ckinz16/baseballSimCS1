namespace baseballSimCS1
{
    /// <summary>
    /// Something that happened in a game, in order. Each event carries the values as they were
    /// at that moment, so a listener can use them later without looking at the live Game.
    /// </summary>
    public abstract record GameEvent;

    public record GameStarted(Lineup Away, Lineup Home) : GameEvent;

    public record HalfInningStarted(int InningNum, bool TopInning, int AwayScore, int HomeScore) : GameEvent;

    /// <summary>An extra half-inning started with Runner on 2nd.</summary>
    public record AutomaticRunnerPlaced(Batter Runner) : GameEvent;

    public record AtBatStarted(Batter Batter, Pitcher Pitcher, string BasesDescription, int Outs) : GameEvent;

    /// <summary>Balls and Strikes include this pitch, so they reach 4 or 3 on a walk or strikeout.</summary>
    public record PitchThrown(PitchType Type, int Balls, int Strikes, bool EndedAtBat) : GameEvent;

    /// <summary>
    /// OutKind is set only for an out on a ball in play, and ForceBase (4 is home) only for a force out.
    /// </summary>
    public record AtBatEnded(
        Batter Batter, AtBatResult Result, int Outs, OutKind? OutKind = null, int? ForceBase = null) : GameEvent;

    public record RunScored(Batter Runner, int AwayScore, int HomeScore) : GameEvent;

    /// <summary>A runner was out trying for Base (4 is home). Outs includes this one.</summary>
    public record RunnerThrownOut(Batter Runner, int Base, int Outs) : GameEvent;

    /// <summary>A runner tried to steal Base. Outs includes this one if they were caught.</summary>
    public record StealAttempted(Batter Runner, int Base, bool Safe, int Outs) : GameEvent;

    /// <summary>
    /// Every runner moved up a base, on a balk or a pitch that got away (a wild pitch or passed ball).
    /// BasesDescription is from after the move, and includes the batter if the pitch was ball four.
    /// </summary>
    public record RunnersMovedUp(bool OnBalk, string BasesDescription) : GameEvent;

    public record GameEnded(int Seed, BoxScore BoxScore) : GameEvent;
}
