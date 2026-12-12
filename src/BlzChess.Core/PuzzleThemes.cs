namespace BlzChess.Core;

/// <summary>
/// What a puzzle was about, in the page's words, and why the idea works. The words live here
/// rather than in the markup so a test can pin them, and the list is checked against the slice:
/// a tag with no word is silent rather than shown as jargon, and a test refuses a slice that
/// would leave a solved puzzle with nothing to say or nothing to explain.
/// </summary>
public static class PuzzleThemes
{
    /// <summary>
    /// The tags worth naming, most specific first: a puzzle tagged <c>mateIn1</c> and
    /// <c>fork</c> is a mate in one, so the order here decides which one is named and explained.
    /// </summary>
    private static readonly (string Tag, string Words, string Why)[] Named =
    [
        ("mateIn1", "a mate in one",
            "A mate in one ends the game at once: the king is attacked and cannot escape."),
        ("mateIn2", "a mate in two",
            "A mate in two cannot be stopped: every defence still ends in mate."),
        ("smotheredMate", "a smothered mate",
            "A smothered mate traps the king behind its own pieces."),
        ("backRankMate", "a back-rank mate",
            "A back-rank mate traps the king behind its own pawns."),
        ("doubleCheck", "a double check",
            "Two pieces check the king at once, so no single move can stop both."),
        ("fork", "a fork",
            "A fork attacks two pieces at once, so one of them is lost."),
        ("pin", "a pin",
            "A pinned piece cannot move without exposing what stands behind it."),
        ("skewer", "a skewer",
            "A skewer attacks a valuable piece, and what stands behind it falls."),
        ("discoveredAttack", "a discovered attack",
            "Moving one piece uncovers the attack of another."),
        ("xRayAttack", "an x-ray attack",
            "An x-ray attack strikes through a piece to what stands behind it."),
        ("interference", "an interference",
            "An interference cuts the line between a defender and what it guards."),
        ("deflection", "a deflection",
            "A deflection draws a defender away from the piece it was guarding."),
        ("attraction", "an attraction",
            "An attraction lures a piece onto the square where the tactic works."),
        ("sacrifice", "a sacrifice",
            "A sacrifice gives up material to gain something greater."),
        ("hangingPiece", "a hanging piece",
            "A hanging piece is undefended and can simply be taken."),
        ("trappedPiece", "a trapped piece",
            "A trapped piece has no safe square left and cannot be saved."),
        ("promotion", "a promotion",
            "A pawn that reaches the last rank becomes a queen."),
        ("enPassant", "an en passant",
            "An en passant takes a pawn that tried to slip past it."),
        ("castling", "castling",
            "Castling moves the king to safety and brings the rook into play."),
        ("endgame", "an endgame",
            "An endgame leaves few pieces, so every move and every tempo counts."),
        ("middlegame", "a middlegame",
            "A middlegame is where the pieces fight for squares and targets."),
        ("opening", "an opening",
            "An opening decides where the pieces will stand for the fight ahead."),
    ];

    /// <summary>
    /// What the puzzle was about, or an empty string when nothing in its tags is named. One
    /// phrase, because it is read in a sentence: "Solved. A fork."
    /// </summary>
    public static string Describe(IEnumerable<string> themes) => MostSpecific(themes)?.Words ?? string.Empty;

    /// <summary>
    /// Why the idea works, in one sentence, or an empty string when nothing in the puzzle's tags
    /// is named. One sentence, because it is read under the status line: "A fork attacks two
    /// pieces at once, so one of them is lost."
    /// </summary>
    public static string Explain(IEnumerable<string> themes) => MostSpecific(themes)?.Why ?? string.Empty;

    /// <summary>Every tag with a word, for the test that holds the slice to it.</summary>
    public static IReadOnlyList<string> Tags => [.. Named.Select(named => named.Tag)];

    /// <summary>The most specific tag the puzzle carries, or nothing when no tag is named.</summary>
    private static (string Tag, string Words, string Why)? MostSpecific(IEnumerable<string> themes)
    {
        ArgumentNullException.ThrowIfNull(themes);
        var tags = themes as IReadOnlySet<string> ?? new HashSet<string>(themes, StringComparer.Ordinal);
        foreach (var named in Named)
        {
            if (tags.Contains(named.Tag))
            {
                return named;
            }
        }

        return null;
    }
}