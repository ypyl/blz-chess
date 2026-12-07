namespace BlzChess.Core;

/// <summary>
/// What a puzzle was about, in the page's words. The words live here rather than in the markup
/// so a test can pin them, and the list is checked against the slice: a tag with no word is
/// silent rather than shown as jargon, and a test refuses a slice that would leave a solved
/// puzzle with nothing to say.
/// </summary>
public static class PuzzleThemes
{
    /// <summary>
    /// The tags worth naming, most specific first: a puzzle tagged <c>mateIn1</c> and
    /// <c>fork</c> is a mate in one, so the order here decides which one is said.
    /// </summary>
    private static readonly (string Tag, string Words)[] Named =
    [
        ("mateIn1", "a mate in one"),
        ("mateIn2", "a mate in two"),
        ("smotheredMate", "a smothered mate"),
        ("backRankMate", "a back-rank mate"),
        ("doubleCheck", "a double check"),
        ("fork", "a fork"),
        ("pin", "a pin"),
        ("skewer", "a skewer"),
        ("discoveredAttack", "a discovered attack"),
        ("xRayAttack", "an x-ray attack"),
        ("interference", "an interference"),
        ("deflection", "a deflection"),
        ("attraction", "an attraction"),
        ("sacrifice", "a sacrifice"),
        ("hangingPiece", "a hanging piece"),
        ("trappedPiece", "a trapped piece"),
        ("promotion", "a promotion"),
        ("enPassant", "an en passant"),
        ("castling", "castling"),
        ("endgame", "an endgame"),
        ("middlegame", "a middlegame"),
        ("opening", "an opening"),
    ];

    /// <summary>
    /// What the puzzle was about, or an empty string when nothing in its tags is named. One
    /// phrase, because it is read in a sentence: "Solved. A fork."
    /// </summary>
    public static string Describe(IEnumerable<string> themes)
    {
        ArgumentNullException.ThrowIfNull(themes);
        var tags = themes as IReadOnlySet<string> ?? new HashSet<string>(themes, StringComparer.Ordinal);
        foreach (var (tag, words) in Named)
        {
            if (tags.Contains(tag))
            {
                return words;
            }
        }

        return string.Empty;
    }

    /// <summary>Every tag with a word, for the test that holds the slice to it.</summary>
    public static IReadOnlyList<string> Tags => [.. Named.Select(named => named.Tag)];
}