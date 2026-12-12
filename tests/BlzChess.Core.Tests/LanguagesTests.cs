using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The languages the page offers, how a stored choice and a browser tag name one, and what a
/// value the page does not offer means. The page's words live in <see cref="PageWordsTests"/>.
/// </summary>
public class LanguagesTests
{
    [Fact(DisplayName = "the page opens in the browser's language")]
    public void ThePageOpensInTheBrowsersLanguage()
    {
        Assert.Equal(Language.Russian, Languages.FromBrowser("ru-RU"));
        Assert.Equal(Language.Polish, Languages.FromBrowser("pl-PL"));
        Assert.Equal(Language.English, Languages.FromBrowser("en-GB"));
        Assert.Equal(Language.English, Languages.FromBrowser("de-DE"));
        Assert.Equal(Language.English, Languages.FromBrowser(null));
        Assert.Equal(Language.English, Languages.FromBrowser(string.Empty));
    }

    [Fact(DisplayName = "the player can choose a language")]
    public void ThePlayerCanChooseALanguage()
    {
        Assert.Equal([Language.English, Language.Russian, Language.Polish], Languages.All);
        Assert.Equal(["en", "ru", "pl"], Languages.All.Select(language => language.Code()));
        Assert.Equal(["English", "Русский", "Polski"], Languages.All.Select(language => language.Name()));
        Assert.Equal(
            ["English", "Russian", "Polish"],
            Languages.All.Select(language => language.DisplayName(Language.English)));
        Assert.Equal(
            ["Английский", "Русский", "Польский"],
            Languages.All.Select(language => language.DisplayName(Language.Russian)));
        Assert.Equal(
            ["Angielski", "Rosyjski", "Polski"],
            Languages.All.Select(language => language.DisplayName(Language.Polish)));
    }

    [Fact(DisplayName = "a language that cannot be read is not used")]
    public void ALanguageThatCannotBeReadIsNotUsed()
    {
        Assert.Null(Languages.FromCode(null));
        Assert.Null(Languages.FromCode(string.Empty));
        Assert.Null(Languages.FromCode("de"));
        Assert.Null(Languages.FromCode("fr-FR"));
        Assert.Equal(Language.English, Languages.FromCode("en"));
        Assert.Equal(Language.Russian, Languages.FromCode("ru"));
        Assert.Equal(Language.Polish, Languages.FromCode("pl-PL"));
    }
}