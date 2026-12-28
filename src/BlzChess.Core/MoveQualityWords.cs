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

    /// <summary>The word for one verdict, in the language in play.</summary>
    public static string Of(MoveQuality quality, Language language = Language.English) => (language, quality) switch
    {
        (Language.Russian, MoveQuality.Best) => "лучший",
        (Language.Russian, MoveQuality.Good) => "хороший",
        (Language.Russian, MoveQuality.Dubious) => "сомнительный",
        (Language.Russian, MoveQuality.Bad) => "плохой",
        (Language.Polish, MoveQuality.Best) => "najlepszy",
        (Language.Polish, MoveQuality.Good) => "dobry",
        (Language.Polish, MoveQuality.Dubious) => "wątpliwy",
        (Language.Polish, MoveQuality.Bad) => "zły",
        (_, MoveQuality.Best) => "best",
        (_, MoveQuality.Good) => "good",
        (_, MoveQuality.Dubious) => "dubious",
        (_, MoveQuality.Bad) => "bad",
        _ => throw new ArgumentOutOfRangeException(nameof(quality), quality, "No word for that verdict"),
    };
}