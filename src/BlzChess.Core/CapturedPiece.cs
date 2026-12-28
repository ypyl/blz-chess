namespace BlzChess.Core;

/// <summary>
/// A piece that left the board, and whether a pawn had become it. The board cannot tell the
/// difference between two queens, and a shelf that lists one of them cannot either, so the
/// fact is carried here: without it, a taken second queen reads as the queen still in play.
/// </summary>
public readonly record struct CapturedPiece(Piece Piece, bool Promoted);