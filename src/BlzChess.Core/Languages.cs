namespace BlzChess.Core;

/// <summary>
/// The languages the page offers, the code each is kept under, the name each calls itself,
/// and the language a browser tag names. English is the fallback for a browser language the
/// page does not offer, and a stored value that names no language is not a language at all:
/// the caller decides what to do with no choice, the same way it does for the level.
/// </summary>
public static class Languages
{
    /// <summary>Every language the page offers, in the order the page lists them.</summary>
    public static IReadOnlyList<Language> All { get; } =
        [Language.English, Language.Russian, Language.Polish];

    /// <summary>The two-letter code the choice is kept under.</summary>
    public static string Code(this Language language) => language switch
    {
        Language.English => "en",
        Language.Russian => "ru",
        Language.Polish => "pl",
        _ => throw new ArgumentOutOfRangeException(nameof(language), language, "No code for that language"),
    };

    /// <summary>The language's name in its own words, which is its identity rather than its label.</summary>
    public static string Name(this Language language) => language switch
    {
        Language.English => "English",
        Language.Russian => "Русский",
        Language.Polish => "Polski",
        _ => throw new ArgumentOutOfRangeException(nameof(language), language, "No name for that language"),
    };

    /// <summary>
    /// The name of <paramref name="language"/> in the language the page is in. A Russian page
    /// lists Английский, Русский, Польский, because every word on the page is in the language in
    /// play; the picker is not an island of other languages.
    /// </summary>
    public static string DisplayName(this Language language, Language inLanguage) => inLanguage switch
    {
        Language.Russian => language switch
        {
            Language.English => "Английский",
            Language.Russian => "Русский",
            Language.Polish => "Польский",
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, "No name for that language"),
        },
        Language.Polish => language switch
        {
            Language.English => "Angielski",
            Language.Russian => "Rosyjski",
            Language.Polish => "Polski",
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, "No name for that language"),
        },
        _ => language switch
        {
            Language.English => "English",
            Language.Russian => "Russian",
            Language.Polish => "Polish",
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, "No name for that language"),
        },
    };

    /// <summary>
    /// The language a stored code names, or nothing when it names none. A value the browser
    /// no longer holds, a language this page does not offer, and an empty string are all "no
    /// choice", which is the same thing as a first visit.
    /// </summary>
    public static Language? FromCode(string? code) => Primary(code) switch
    {
        "en" => Language.English,
        "ru" => Language.Russian,
        "pl" => Language.Polish,
        _ => null,
    };

    /// <summary>
    /// The language a browser tag names. A browser that speaks Russian or Polish opens the
    /// page in it; every other browser language opens the page in English, which is the
    /// language this page has always been read in.
    /// </summary>
    public static Language FromBrowser(string? tag) => Primary(tag) switch
    {
        "ru" => Language.Russian,
        "pl" => Language.Polish,
        _ => Language.English,
    };

    /// <summary>The primary subtag of a tag, lower case: <c>ru-RU</c> is <c>ru</c>.</summary>
    private static string Primary(string? tag)
    {
        if (string.IsNullOrWhiteSpace(tag))
        {
            return string.Empty;
        }

        var trimmed = tag.Trim();
        var dash = trimmed.IndexOf('-');
        return (dash < 0 ? trimmed : trimmed[..dash]).ToLowerInvariant();
    }
}