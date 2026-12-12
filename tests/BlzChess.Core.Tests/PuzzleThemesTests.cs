using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// What a puzzle was about, in the page's words, and why the idea works. A tag with no word is
/// silent rather than shown as jargon, the most specific tag wins, and every idea the app names
/// has a sentence to explain it.
/// </summary>
public class PuzzleThemesTests
{
    [Fact]
    public void AKnownThemeHasAWord()
    {
        Assert.Equal("a fork", PuzzleThemes.Describe(["fork", "middlegame"]));
        Assert.Equal("a back-rank mate", PuzzleThemes.Describe(["backRankMate"]));
    }

    [Fact]
    public void AKnownThemeHasAnExplanation()
    {
        Assert.Equal(
            "A fork attacks two pieces at once, so one of them is lost.",
            PuzzleThemes.Explain(["fork", "middlegame"]));
        Assert.Equal(
            "A mate in one ends the game at once: the king is attacked and cannot escape.",
            PuzzleThemes.Explain(["mateIn1"]));
    }

    [Fact]
    public void TheMostSpecificThemeWins()
    {
        Assert.Equal("a mate in one", PuzzleThemes.Describe(["middlegame", "mateIn1", "fork"]));
        Assert.Equal(
            "A mate in one ends the game at once: the king is attacked and cannot escape.",
            PuzzleThemes.Explain(["middlegame", "mateIn1", "fork"]));
    }

    [Fact]
    public void AThemeWithNoWordSaysNothing()
    {
        Assert.Equal(string.Empty, PuzzleThemes.Describe(["crushing", "advantage"]));
        Assert.Equal(string.Empty, PuzzleThemes.Explain(["crushing", "advantage"]));
        Assert.Equal(string.Empty, PuzzleThemes.Describe([]));
        Assert.Equal(string.Empty, PuzzleThemes.Explain([]));
    }

    [Fact]
    public void EveryNamedThemeHasAnExplanation()
    {
        // A named idea with no sentence would leave a solved puzzle able to say what happened
        // but not why, which is the promise this list exists to keep.
        Assert.All(PuzzleThemes.Tags, tag =>
        {
            var why = PuzzleThemes.Explain([tag]);
            Assert.EndsWith(".", why);
            Assert.True(why.Length > PuzzleThemes.Describe([tag]).Length, tag);
            Assert.True(why.Length <= 90, $"{tag}: {why.Length} characters");
        });
    }

    [Fact(DisplayName = "every named theme is translated")]
    public void EveryNamedThemeIsTranslated()
    {
        foreach (var tag in PuzzleThemes.Tags)
        {
            var english = PuzzleThemes.Describe([tag], Language.English);

            foreach (var language in Languages.All)
            {
                var words = PuzzleThemes.Describe([tag], language);
                var why = PuzzleThemes.Explain([tag], language);

                Assert.False(string.IsNullOrWhiteSpace(words), $"{tag} has no word in {language}");
                Assert.False(string.IsNullOrWhiteSpace(why), $"{tag} has no sentence in {language}");
                Assert.EndsWith(".", why);
                Assert.True(why.Length > words.Length, $"{tag} in {language}: {why}");
                Assert.True(why.Length <= 90, $"{tag} in {language}: {why.Length} characters");

                if (language != Language.English)
                {
                    Assert.NotEqual(english, words);
                }
            }
        }
    }
}