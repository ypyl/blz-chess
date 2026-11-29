namespace BlzChess.Core;

/// <summary>
/// What each verdict is called, in the page's words. They live here rather than in the
/// markup so a test can pin them and the explanation of the marks cannot drift from the
/// marks: the page walks every verdict and asks for its word.
/// </summary>
public static class MoveQualityWords
{
    /// <summary>Every verdict, in the order the page shows them.</summary>
    public static IReadOnlyList<MoveQuality> All { get; } = Enum.GetValues<MoveQuality>();

    /// <summary>The word for one verdict.</summary>
    public static string Of(MoveQuality quality) => quality switch
    {
        MoveQuality.Best => "best",
        MoveQuality.Good => "good",
        MoveQuality.Dubious => "dubious",
        MoveQuality.Bad => "bad",
        _ => throw new ArgumentOutOfRangeException(nameof(quality), quality, "No word for that verdict"),
    };
}