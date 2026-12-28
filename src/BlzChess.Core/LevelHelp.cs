namespace BlzChess.Core;

/// <summary>
/// What a level does for someone who cannot play yet, beyond being weak. A level that does
/// not help carries none of this, so "this level helps" is a fact about the level rather
/// than a rule the page keeps beside it.
/// </summary>
public sealed record LevelHelp(bool HintsOn, bool OffersMarks, bool OffersTakeBack)
{
    /// <summary>
    /// The weakest level: a first game, not a first test. The suggested move is on from the
    /// opening, nothing grades the player's moves, and the last move is offered back when
    /// the computer takes a real piece.
    /// </summary>
    public static LevelHelp FirstGame { get; } =
        new(HintsOn: true, OffersMarks: false, OffersTakeBack: true);
}