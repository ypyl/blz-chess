namespace BlzChess.Core;

/// <summary>
/// One puzzle: a position, the line that solves it, and what it is about. The position is the
/// one before the other side moves, so the board shows it after the first move of the line.
/// </summary>
public sealed record Puzzle(
    string Id,
    string Fen,
    IReadOnlyList<Move> Moves,
    int Rating,
    IReadOnlyList<string> Themes)
{
    /// <summary>The other side's move, which the puzzle is shown after.</summary>
    public Move Setup => Moves[0];
}