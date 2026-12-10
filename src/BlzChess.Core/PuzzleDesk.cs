namespace BlzChess.Core;

/// <summary>
/// The puzzle side of the page's state, kept out of the component so it can be tested: which
/// band is being solved, which sets the band holds, which puzzle is on the board, and which one
/// comes next. It owns no game and no engine, because a puzzle needs neither, and it asks the
/// address the page came from for nothing itself: the page hands back whatever a request
/// returned, so the rules stay testable and the network stays on the page.
/// </summary>
public sealed class PuzzleDesk
{
    private readonly PuzzleBook _book;
    private readonly Func<int, int> _pick;
    private readonly HashSet<string> _solved;
    private readonly List<Puzzle> _pool = [];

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

    /// <summary>True when every puzzle the band holds, carried or brought in, has been solved.</summary>
    public bool BandFinished { get; private set; }

    /// <summary>
    /// The number of the last set the band holds: 1 while only the carried slice is in hand, and
    /// the number of the last set brought in after that. Asking for another set starts past it.
    /// </summary>
    public int SetsInHand { get; private set; } = PuzzleSets.First;

    /// <summary>True when the address the page came from has answered that this band has no more sets.</summary>
    public bool NothingMore { get; private set; }

    /// <summary>
    /// True when asking the address for another set is the right thing to do: the band holds
    /// nothing unsolved, and the address has not already said it has nothing more for it. A band
    /// that is finished and has been answered asks no further: its own puzzles are still offered.
    /// </summary>
    public bool WantsAnotherSet => BandFinished && !NothingMore;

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
        Take();
        return Next();
    }

    /// <summary>Chooses a band and shows the first puzzle from it.</summary>
    public PuzzleRun? Choose(Level band)
    {
        ArgumentNullException.ThrowIfNull(band);

        // A band that is already on the desk keeps the sets it has brought in: choosing the name
        // again is not a reason to ask for them a second time.
        if (Band != band)
        {
            Band = band;
            Take();
        }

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

    /// <summary>
    /// Another puzzle from the band. Never the one already on the board when the band holds
    /// more than one, so the action cannot look like it did nothing. The pool is ordered easiest
    /// first inside a band and the pick is random across it, because a player who always started
    /// at the easiest puzzle of a band would learn the first six and nothing else.
    /// </summary>
    public PuzzleRun? Next()
    {
        if (_pool.Count == 0)
        {
            Run = null;
            BandFinished = false;
            return null;
        }

        // An unsolved puzzle is not passed over while the band has one. A band whose every puzzle
        // is solved keeps offering them rather than becoming a dead end, and the page says so.
        var unsolved = _pool.Where(puzzle => !_solved.Contains(puzzle.Id)).ToList();
        BandFinished = unsolved.Count == 0;
        return Run = Pick(unsolved.Count > 0 ? unsolved : _pool);
    }

    /// <summary>
    /// Asks the page for the band's next sets, one at a time, until one holds a puzzle the player
    /// has not solved. <paramref name="load"/> is the page's request, and it is called only here:
    /// a set the player has already finished is passed over rather than offered again, which is
    /// what makes a renewal work without keeping a count between visits.
    /// </summary>
    public async Task<PuzzleSets.Renewal> RenewAsync(
        Func<Level, int, Task<PuzzleSets.Answer>> load,
        CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(load);

        for (var set = SetsInHand + 1; set <= PuzzleSets.Most; set++)
        {
            var answer = await load(Band, set).ConfigureAwait(false);
            cancellation.ThrowIfCancellationRequested();

            if (!answer.Reached)
            {
                return PuzzleSets.Renewal.Unreachable;
            }

            if (answer.Book is not { } book)
            {
                NothingMore = true;
                return PuzzleSets.Renewal.NothingMore;
            }

            Take(book);
            SetsInHand = set;

            if (_pool.Any(puzzle => !_solved.Contains(puzzle.Id)))
            {
                NothingMore = false;
                Next();
                return PuzzleSets.Renewal.Brought;
            }
        }

        NothingMore = true;
        return PuzzleSets.Renewal.NothingMore;
    }

    /// <summary>Leaves the puzzles: there is nothing on the desk any more.</summary>
    public void Close()
    {
        Run = null;
        BandFinished = false;
    }

    /// <summary>The band at the level given: the carried slice's puzzles in that band.</summary>
    private void Take()
    {
        _pool.Clear();
        _pool.AddRange(_book.InBand(Band));
        SetsInHand = PuzzleSets.First;
        NothingMore = false;
        Run = null;
        BandFinished = false;
    }

    /// <summary>Adds a set brought in to the band, keeping one copy of a puzzle the band already has.</summary>
    private void Take(PuzzleBook book)
    {
        var known = new HashSet<string>(_pool.Select(puzzle => puzzle.Id), StringComparer.Ordinal);
        foreach (var puzzle in book.InBand(Band))
        {
            if (known.Add(puzzle.Id))
            {
                _pool.Add(puzzle);
            }
        }
    }

    /// <summary>
    /// Puts one puzzle from <paramref name="pool"/> on the board. The book checks a row's shape,
    /// not whether its line plays out: that is checked here, where it costs one puzzle instead of
    /// a whole set. A bad row is stepped over, so a slice edited by hand cannot leave a player
    /// with a board that refuses every move.
    /// </summary>
    private PuzzleRun? Pick(IReadOnlyList<Puzzle> pool)
    {
        var start = Math.Clamp(_pick(pool.Count), 0, pool.Count - 1);
        if (pool.Count > 1 && pool[start].Id == Run?.Puzzle.Id)
        {
            start = (start + 1) % pool.Count;
        }

        for (var step = 0; step < pool.Count; step++)
        {
            var puzzle = pool[(start + step) % pool.Count];
            try
            {
                return new PuzzleRun(puzzle);
            }
            catch (ArgumentException)
            {
                // Try the next one.
            }
        }

        return null;
    }

    /// <summary>True when the band on the desk has no unsolved puzzles left.</summary>
    private void RefreshFinished() =>
        BandFinished = _pool.Count > 0 && _pool.All(puzzle => _solved.Contains(puzzle.Id));
}