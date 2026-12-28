namespace BlzChess.Core;

/// <summary>
/// The mark the board shows: how good the move just played was, and the square it landed
/// on. One at a time, because the board has no move list to hang older marks on.
/// </summary>
public readonly record struct MoveVerdict(Move Move, MoveQuality Quality)
{
    /// <summary>The square the mark is drawn over: the one the piece landed on.</summary>
    public int Square => Move.To;
}