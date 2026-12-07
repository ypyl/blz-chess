using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// What a puzzle was about, in the page's words. A tag with no word is silent rather than
/// shown as jargon, and the most specific tag wins.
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
    public void TheMostSpecificThemeWins()
    {
        Assert.Equal("a mate in one", PuzzleThemes.Describe(["middlegame", "mateIn1", "fork"]));
    }

    [Fact]
    public void AThemeWithNoWordSaysNothing()
    {
        Assert.Equal(string.Empty, PuzzleThemes.Describe(["crushing", "advantage"]));
        Assert.Equal(string.Empty, PuzzleThemes.Describe([]));
    }
}