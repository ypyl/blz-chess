namespace BlzChess.Core;

/// <summary>What a move did to a puzzle.</summary>
public enum PuzzleOutcome
{
    /// <summary>The move was not the solution's, and it was taken back.</summary>
    NotTheMove,

    /// <summary>The move was right, and there are more moves to find.</summary>
    Advancing,

    /// <summary>The move was the last one.</summary>
    Solved,
}

/// <summary>
/// One puzzle being solved: the position after the other side's move, and what is left of the
/// line. It takes no engine, because the other side's moves come from the line: a puzzle cannot
/// contradict itself, cannot be slow, and works when the engine does not.
/// </summary>
public sealed class PuzzleRun
{
    private readonly Game _game;
    private readonly IReadOnlyList<Move> _line;
    private int _next;

    public PuzzleRun(Puzzle puzzle)
    {
        ArgumentNullException.ThrowIfNull(puzzle);
        if (puzzle.Moves.Count < 2)
        {
            throw new ArgumentException("A puzzle needs the other side's move and one of the player's.", nameof(puzzle));
        }

        Puzzle = puzzle;
        _line = puzzle.Moves;

        Position position;
        try
        {
            position = Position.FromFen(puzzle.Fen);
        }
        catch (ArgumentException)
        {
            throw new ArgumentException("The puzzle's position is not a position.", nameof(puzzle));
        }

        // The whole line is replayed once here, on a throwaway game, so a row edited by hand
        // cannot leave a player with a board that refuses the move the puzzle is about. The
        // book does not do this: it would be eighteen hundred lines on the first click.
        var check = new Game(position.Clone());
        foreach (var move in _line)
        {
            if (!check.TryMove(move, out _))
            {
                throw new ArgumentException($"The line for puzzle {puzzle.Id} does not play out.", nameof(puzzle));
            }
        }

        // The puzzle is shown after the other side's first move, which is the position it is
        // about. The game starts there, so a take-back inside it cannot reach the setup move.
        _game = new Game(position);
        if (!_game.TryMove(_line[0], out var setup))
        {
            throw new ArgumentException("The puzzle's first move is not legal in its position.", nameof(puzzle));
        }

        LastMove = setup;
        _next = 1;
    }

    public Puzzle Puzzle { get; }

    public Position Position => _game.Position;

    /// <summary>The other side's last move, which the board draws as an arrow. Nothing once the puzzle is solved.</summary>
    public Move? LastMove { get; private set; }

    public bool Solved => _next >= _line.Count;

    /// <summary>The moves played on the board, the other side's replies included.</summary>
    public IReadOnlyList<Move> Moves => _game.Moves;

    public List<Move> LegalMovesFrom(int square) => _game.LegalMovesFrom(square);

    /// <summary>
    /// Plays the player's move. A move that is not the solution's is taken back, so the
    /// position, the moves played, and the side to move are exactly what they were. A mating
    /// move on the last move of the line is accepted whatever the line says, because the
    /// published set allows any mate in one.
    /// </summary>
    public PuzzleOutcome Play(Move move)
    {
        if (Solved)
        {
            throw new InvalidOperationException("The puzzle is solved.");
        }

        if (!_game.TryMove(move, out var applied))
        {
            return PuzzleOutcome.NotTheMove;
        }

        if (applied != _line[_next])
        {
            if (IsLastPlayerMove && _game.Result is { Kind: ResultKind.Checkmate, Winner: Color.White })
            {
                LastMove = applied;
                _next = _line.Count;
                return PuzzleOutcome.Solved;
            }

            _game.TrimMoves(1);
            return PuzzleOutcome.NotTheMove;
        }

        LastMove = applied;
        _next++;
        if (Solved)
        {
            return PuzzleOutcome.Solved;
        }

        // The other side's reply comes from the line. The book rejected every puzzle whose
        // line does not play out, so this cannot fail on a shipped puzzle.
        if (!_game.TryMove(_line[_next], out var reply))
        {
            throw new InvalidOperationException($"The line for puzzle {Puzzle.Id} does not play out.");
        }

        LastMove = reply;
        _next++;
        return Solved ? PuzzleOutcome.Solved : PuzzleOutcome.Advancing;
    }

    /// <summary>True when the move just played was the last one the player has to find.</summary>
    private bool IsLastPlayerMove => _next == _line.Count - 1;
}