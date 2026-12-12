using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The page's fixed words, one catalog per language. A phrase with no Russian or Polish word,
/// or one whose translation is still the English word, is a hole a player would see.
/// </summary>
public class PageWordsTests
{
    [Fact(DisplayName = "Choosing a language changes every word")]
    public void ChoosingALanguageChangesEveryWord()
    {
        foreach (var phrase in Enum.GetValues<Phrase>())
        {
            var english = PageWords.Of(phrase, Language.English);
            Assert.False(string.IsNullOrWhiteSpace(english), $"{phrase} has no English word");

            foreach (var language in Languages.All.Where(language => language != Language.English))
            {
                var translated = PageWords.Of(phrase, language);
                Assert.False(string.IsNullOrWhiteSpace(translated), $"{phrase} has no word in {language}");

                // A phrase that is only its holes and the punctuation between them has no word
                // to translate; the words passed into it are phrases of their own.
                if (phrase != Phrase.TrayEmpty)
                {
                    Assert.NotEqual(english, translated);
                }
            }
        }

        foreach (var language in Languages.All.Where(language => language != Language.English))
        {
            foreach (var offered in Languages.All)
            {
                Assert.NotEqual(
                    offered.DisplayName(Language.English),
                    offered.DisplayName(language));
            }
        }
    }

    [Fact]
    public void TheEnglishPageStillSaysWhatItSaid()
    {
        Assert.Equal("Undo", PageWords.Of(Phrase.Undo, Language.English));
        Assert.Equal("Your move.", PageWords.Of(Phrase.YourMove, Language.English));
        Assert.Equal("Checkmate. The computer wins.", PageWords.Of(Phrase.CheckmateComputerWins, Language.English));
        Assert.Equal("Your knight cannot go there.", PageWords.Format(Phrase.CannotGoThere, Language.English, "knight"));
        Assert.Equal("Suggested move: {0} to {1}.", PageWords.Of(Phrase.SuggestedMove, Language.English));
        Assert.Equal(
            "The computer has taken: nothing yet",
            PageWords.Format(Phrase.TrayEmpty, Language.English, "The computer has taken", "nothing yet"));
    }

    [Fact]
    public void APhraseWithValuesTakesThemInEveryLanguage()
    {
        foreach (var language in Languages.All)
        {
            var said = PageWords.Format(Phrase.SuggestedMove, language, "e2", "e4");
            Assert.Contains("e2", said);
            Assert.Contains("e4", said);
            Assert.DoesNotContain("{0}", said);
            Assert.DoesNotContain("{1}", said);
        }
    }
}