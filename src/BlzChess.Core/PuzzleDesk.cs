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
    private readonly HashSet<string> _solved;

    public PuzzleDesk(PuzzleBook book, IEnumerable<string>? solved = null, Func<int, int>? pick = null)
    {
        _book = book ?? throw new ArgumentNullException(nameof(book));
        _pick = pick ?? Random.Shared.Next;
        _solved = solved is null ? [] : new HashSet<string>(solved, StringComparer.Ordinal);
    }

    /// <summary>The band the puzzles come from. The level's own name, because the page has one difficulty list.</summary>
    public Level Band { get; private set; } = Level.Weakest;

    /// <summary>The puzzle on the board, or nothing when the desk is closed or has no puzzles.</summary>
    public PuzzleRun? Run { get; private set; }

    /// <summary>True when every puzzle in the band on the desk has been solved.</summary>
    public bool BandFinished { get; private set; }

    /// <summary>The ids the desk counts as solved. Ids only: there is nothing about the player in here.</summary>
    public IReadOnlyCollection<string> SolvedIds => _solved;

    /// <summary>True when the puzzle on the board has been solved before this visit.</summary>
    public bool RunWasSolved => Run is { } run && _solved.Contains(run.Puzzle.Id);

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

    /// <summary>
    /// Marks a puzzle solved, for this desk and for the picking rule. The page keeps the id in
    /// the browser too; this is the half that decides what comes next.
    /// </summary>
    public void MarkSolved(string id)
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        _solved.Add(id);
        RefreshFinished();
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
            BandFinished = false;
            return null;
        }

        // A solved puzzle is not offered again while the band has unsolved ones left. A band
        // that is finished keeps offering its puzzles rather than becoming a dead end, and the
        // page says it is finished.
        var unsolved = puzzles.Where(puzzle => !_solved.Contains(puzzle.Id)).ToList();
        var pool = unsolved.Count > 0 ? unsolved : puzzles;
        BandFinished = unsolved.Count == 0;

        var start = Math.Clamp(_pick(pool.Count), 0, pool.Count - 1);
        if (pool.Count > 1 && pool[start].Id == Run?.Puzzle.Id)
        {
            start = (start + 1) % pool.Count;
        }

        // The book checks a row's shape, not whether its line plays out: that is checked here,
        // where it costs one puzzle instead of eighteen hundred. A bad row is stepped over, so
        // a slice edited by hand cannot leave a player with a board that refuses every move.
        for (var step = 0; step < pool.Count; step++)
        {
            var puzzle = pool[(start + step) % pool.Count];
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
    public void Close()
    {
        Run = null;
        BandFinished = false;
    }

    /// <summary>True when the band on the desk has no unsolved puzzles left.</summary>
    private void RefreshFinished()
    {
        var puzzles = _book.InBand(Band);
        BandFinished = puzzles.Count > 0 && puzzles.All(puzzle => _solved.Contains(puzzle.Id));
    }
}