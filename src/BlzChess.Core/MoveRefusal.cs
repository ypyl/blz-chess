namespace BlzChess.Core;

/// <summary>
/// Why a tap moved no piece, in one short sentence, or nothing when there is nothing to
/// explain. The words live here, beside the rules that make them true, so a test can pin
/// them the way it pins the words for the move marks.
/// </summary>
public static class MoveRefusal
{
    /// <summary>
    /// The sentence for a tap of <paramref name="square"/> while <paramref name="selected"/>
    /// was picked up, or for a tap of <paramref name="square"/> on its own when nothing was.
    /// Nothing when the tap plays a move, picks up a piece that can move, or touches nothing
    /// of the player's: those taps were not refused.
    /// </summary>
    public static string? Explain(Position position, Color player, int selected, int square, Language language = Language.English)
    {
        ArgumentNullException.ThrowIfNull(position);

        if (square == Squares.None || position.SideToMove != player)
        {
            return null;
        }

        var legal = MoveGenerator.LegalMoves(position);

        // The move itself, or a piece that can move: the page is about to play or to select,
        // and a sentence on top of either would be noise.
        if (legal.Any(move => move.From == selected && move.To == square))
        {
            return null;
        }

        if (position[square] is { } tapped && tapped.Color == player)
        {
            return legal.Any(move => move.From == square)
                ? null
                : Why(position, tapped, nowhereToGo: true, language);
        }

        return selected != Squares.None
            && position[selected] is { } picked
            && picked.Color == player
                ? Why(position, picked, nowhereToGo: false, language)
                : null;
    }

    /// <summary>
    /// The check first, because it explains every refused tap in the position at once and
    /// it is the rule a beginner does not know they are breaking. Then the piece's own
    /// trouble, which a beginner cannot see: a pinned piece looks exactly like a free one.
    /// </summary>
    private static string Why(Position position, Piece piece, bool nowhereToGo, Language language) =>
        MoveGenerator.IsInCheck(position)
            ? PageWords.Of(Phrase.KingInCheck, language)
            : PageWords.Format(
                nowhereToGo ? Phrase.NowhereToGo : Phrase.CannotGoThere,
                language,
                PieceWords.Sentence(piece.Type, language));
}