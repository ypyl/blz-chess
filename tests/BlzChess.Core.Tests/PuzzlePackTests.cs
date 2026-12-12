using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The sets a release publishes beside the app. A pack is served to a player who finished a level,
/// so every row is held to the rules the carried slice is held to, and every file name to the name
/// the page builds when it asks.
/// </summary>
public class PuzzlePackTests
{
    [Fact]
    public void EveryPublishedSetHoldsASetsWorthOfPuzzles()
    {
        Assert.NotEmpty(PuzzleSlice.Packs());

        // A short set would make the count of finished sets the page works out wrong, so a set is
        // either whole or it is not published.
        Assert.All(PuzzleSlice.Packs(), pack => Assert.Equal(PuzzleSets.Size, pack.Book.All.Count));
    }

    [Fact]
    public void EveryPublishedSetIsInTheBandItsNameNames()
    {
        foreach (var pack in PuzzleSlice.Packs())
        {
            var (level, _) = pack.Place;
            Assert.All(pack.Book.All, puzzle => Assert.True(
                PuzzleBands.Holds(level, puzzle),
                $"{puzzle.Id} at {puzzle.Rating} is in {pack.Name}"));
        }
    }

    [Fact]
    public void EveryPublishedSetIsWhereThePageLooksForIt()
    {
        foreach (var pack in PuzzleSlice.Packs())
        {
            var (level, set) = pack.Place;
            Assert.Equal(PuzzleSets.PathOf(level, set), pack.Name);
            Assert.InRange(set, PuzzleSets.First + 1, PuzzleSets.Most);
        }
    }

    [Fact]
    public void NoPuzzleIsInTwoSets()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);

        Assert.All(PuzzleSlice.Shipped().All, puzzle => Assert.True(seen.Add(puzzle.Id), $"{puzzle.Id} is carried twice"));
        foreach (var pack in PuzzleSlice.Packs())
        {
            Assert.All(pack.Book.All, puzzle => Assert.True(seen.Add(puzzle.Id), $"{puzzle.Id} is in {pack.Name} and somewhere else"));
        }
    }

    [Fact]
    public void EveryPublishedSetSaysWhatItsPuzzlesAreAboutAndWhy()
    {
        foreach (var pack in PuzzleSlice.Packs())
        {
            Assert.All(pack.Book.All, puzzle =>
            {
                Assert.NotEqual(string.Empty, PuzzleThemes.Describe(puzzle.Themes));
                Assert.NotEqual(string.Empty, PuzzleThemes.Explain(puzzle.Themes));
            });
        }
    }
}