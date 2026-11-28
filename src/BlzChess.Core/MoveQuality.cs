namespace BlzChess.Core;

/// <summary>
/// How good a move was, in the four words the board shows. Ordered, worst last, so a
/// caller that has to pick the worse of two can compare them.
/// </summary>
public enum MoveQuality
{
    /// <summary>The move the engine would have played in that position.</summary>
    Best,

    /// <summary>A move that left nearly all of the position intact.</summary>
    Good,

    /// <summary>A move that gave away something.</summary>
    Dubious,

    /// <summary>A move that gave away a lot.</summary>
    Bad,
}