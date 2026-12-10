using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The sets a level's puzzles come in after the one the app carries: what a set is called, where
/// the page asks for one, and that the name carries the level and the set and nothing else.
/// </summary>
public class PuzzleSetsTests
{
    [Fact]
    public void ALevelGoesByItsOwnNameInAFileName()
    {
        // The build script builds the same names from the same six level names.
        Assert.Equal(
            ["first-game", "learner", "beginner", "casual", "club", "expert"],
            Level.All.Select(PuzzleSets.Slug));
    }

    [Fact]
    public void ASetSitsBesideTheAppUnderItsLevel()
    {
        Assert.Equal("puzzles/casual-set02.csv", PuzzleSets.PathOf(Level.All[3], 2));
        Assert.Equal("puzzles/first-game-set12.csv", PuzzleSets.PathOf(Level.All[0], 12));
    }

    [Fact(DisplayName = "The only address the app asks is its own")]
    public void TheOnlyAddressTheAppAsksIsItsOwn()
    {
        var path = PuzzleSets.PathOf(Level.All[3], 4);

        // Relative to the page, so the request goes to the address the page came from and follows
        // the app to any host and any sub-path. No query, no fragment: nothing that could say who
        // is asking, or what they have solved.
        Assert.DoesNotContain("?", path);
        Assert.DoesNotContain("#", path);
        Assert.False(Uri.TryCreate(path, UriKind.Absolute, out _), "a set is named relative to the page");
    }

    [Fact]
    public void TheCarriedSetHasNoFileOfItsOwn()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PuzzleSets.PathOf(Level.All[0], PuzzleSets.First));
        Assert.Throws<ArgumentOutOfRangeException>(() => PuzzleSets.PathOf(Level.All[0], PuzzleSets.Most + 1));
    }
}