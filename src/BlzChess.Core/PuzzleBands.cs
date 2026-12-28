namespace BlzChess.Core;

/// <summary>
/// The rating range each level's puzzles come from. The names are the levels' own, because
/// the level list is the only difficulty control the page has: a second scale beside it would
/// be two answers to one question. A band is not a level: it chooses a puzzle, not an
/// opponent.
/// </summary>
public static class PuzzleBands
{
    /// <summary>The range for <paramref name="level"/>: ratings at least the first and under the second.</summary>
    public static (int AtLeast, int Below) Of(Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        return level.Index switch
        {
            1 => (0, 1000),
            2 => (1000, 1300),
            3 => (1300, 1600),
            4 => (1600, 1900),
            5 => (1900, 2200),
            6 => (2200, int.MaxValue),
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "A level with no band"),
        };
    }

    /// <summary>True when <paramref name="puzzle"/> is in <paramref name="level"/>'s band.</summary>
    public static bool Holds(Level level, Puzzle puzzle)
    {
        ArgumentNullException.ThrowIfNull(puzzle);
        var (atLeast, below) = Of(level);
        return puzzle.Rating >= atLeast && puzzle.Rating < below;
    }
}