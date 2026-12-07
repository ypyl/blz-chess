namespace BlzChess.Core;

/// <summary>
/// The puzzle side of the page's state, kept out of the component so it can be tested: which
/// band is being solved, which puzzle is on the board, and which one comes next. It owns no
/// game and no engine, because a puzzle needs neither.
/// </summary>
public sealed class PuzzleDesk
{
    private readonly PuzzleBook _book;
    private readonly Func<int, int> _pick;

    public PuzzleDesk(PuzzleBook book, Func<int, int>? pick = null)
    {
        _book = book ?? throw new ArgumentNullException(nameof(book));
        _pick = pick ?? Random.Shared.Next;
    }

    /// <summary>The band the puzzles come from. The level's own name, because the page has one difficulty list.</summary>
    public Level Band { get; private set; } = Level.Weakest;

    /// <summary>The puzzle on the board, or nothing when the desk is closed or has no puzzles.</summary>
    public PuzzleRun? Run { get; private set; }

    /// <summary>
    /// Opens the puzzles at the band the level in play stands for, and puts one on the board.
    /// The band is a way of choosing a puzzle, not a choice that outlives the visit: nothing
    /// here is stored, so the browser still keeps the level and nothing else.
    /// </summary>
    public PuzzleRun? Open(Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        Band = level;
        return Next();
    }

    /// <summary>Chooses a band and shows the first puzzle from it.</summary>
    public PuzzleRun? Choose(Level band)
    {
        ArgumentNullException.ThrowIfNull(band);
        Band = band;
        return Next();
    }

    /// <summary>
    /// Another puzzle from the band. Never the one already on the board when the band holds
    /// more than one, so the action cannot look like it did nothing. The slice is ordered
    /// easiest first inside a band and the pick is random across it, because a player who
    /// always started at the easiest puzzle of a band would learn the first six and nothing
    /// else.
    /// </summary>
    public PuzzleRun? Next()
    {
        var puzzles = _book.InBand(Band);
        if (puzzles.Count == 0)
        {
            Run = null;
            return null;
        }

        var start = Math.Clamp(_pick(puzzles.Count), 0, puzzles.Count - 1);
        if (puzzles.Count > 1 && puzzles[start].Id == Run?.Puzzle.Id)
        {
            start = (start + 1) % puzzles.Count;
        }

        // The book checks a row's shape, not whether its line plays out: that is checked here,
        // where it costs one puzzle instead of eighteen hundred. A bad row is stepped over, so
        // a slice edited by hand cannot leave a player with a board that refuses every move.
        for (var step = 0; step < puzzles.Count; step++)
        {
            var puzzle = puzzles[(start + step) % puzzles.Count];
            try
            {
                Run = new PuzzleRun(puzzle);
                return Run;
            }
            catch (ArgumentException)
            {
                // Try the next one.
            }
        }

        Run = null;
        return null;
    }

    /// <summary>Leaves the puzzles: there is nothing on the desk any more.</summary>
    public void Close() => Run = null;
}