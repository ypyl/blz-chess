namespace BlzChess.Core;

/// <summary>
/// What the engine said about one position: how it rates the position, exactly as it
/// states it (from the side to move), and the move it would play there. The score comes
/// with the move the engine chooses, so one answer carries both.
/// </summary>
/// <param name="Cp">The score in hundredths of a pawn, or null when the engine gave a mate score instead.</param>
/// <param name="Mate">Moves to mate, negative when the side to move is the one being mated, or null.</param>
/// <param name="Best">The move the engine chose, or null when it answered without one.</param>
public sealed record EngineAnswer(int? Cp, int? Mate, Move? Best);