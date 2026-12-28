namespace BlzChess.Core;

/// <summary>
/// The slice of the published puzzle set the app carries, parsed once. Parsing is cheap on
/// purpose: a row's shape is checked here, and whether its line plays out is checked when the
/// puzzle is put on the board, because replaying eighteen hundred lines would freeze the page
/// for a moment the player did not ask for. The words for a theme are in
/// <see cref="PuzzleThemes"/>.
/// </summary>
public sealed class PuzzleBook
{
    private readonly IReadOnlyList<Puzzle> _puzzles;

    private PuzzleBook(IReadOnlyList<Puzzle> puzzles) => _puzzles = puzzles;

    public IReadOnlyList<Puzzle> All => _puzzles;

    /// <summary>The puzzles in <paramref name="level"/>'s band, in the order the slice gives them.</summary>
    public IReadOnlyList<Puzzle> InBand(Level level) =>
        [.. _puzzles.Where(puzzle => PuzzleBands.Holds(level, puzzle))];

    /// <summary>
    /// Reads the slice. One row is <c>Id,Fen,Moves,Rating,Themes</c>, moves in UCI, themes
    /// space separated, and a header line is skipped like any other row that is not a puzzle.
    /// A row the rules reject is dropped: the alternative is a board that stops working in
    /// front of the player.
    /// </summary>
    public static PuzzleBook FromCsv(string csv)
    {
        ArgumentNullException.ThrowIfNull(csv);

        var puzzles = new List<Puzzle>();
        foreach (var line in csv.Split('\n'))
        {
            if (TryRead(line.TrimEnd('\r'), out var puzzle))
            {
                puzzles.Add(puzzle);
            }
        }

        return new PuzzleBook(puzzles);
    }

    private static bool TryRead(string line, out Puzzle puzzle)
    {
        puzzle = default!;
        if (line.Length == 0)
        {
            return false;
        }

        var fields = line.Split(',');
        if (fields.Length != 5)
        {
            return false;
        }

        var id = fields[0];
        var themes = fields[4].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (id.Length == 0 || themes.Length == 0 || !int.TryParse(fields[3], out var rating))
        {
            return false;
        }

        Position position;
        List<Move> moves;
        try
        {
            position = Position.FromFen(fields[1]);
            moves = [];
        }
        catch (ArgumentException)
        {
            return false;
        }

        foreach (var text in fields[2].Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Move.TryParseUci(text, out var move))
            {
                return false;
            }

            moves.Add(move);
        }

        // Two moves at least: the other side's, then the solver's. A row whose solver is Black
        // is dropped too: this app has one board orientation and the player is always White.
        if (moves.Count < 2 || position.SideToMove != Color.Black)
        {
            return false;
        }

        puzzle = new Puzzle(id, fields[1], moves, rating, themes);
        return true;
    }
}