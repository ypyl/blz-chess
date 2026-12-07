using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The rating range each level's puzzles come from. The bands have to tile the rating line: a
/// gap would make a puzzle unreachable, an overlap would make two levels the same band.
/// </summary>
public class PuzzleBandsTests
{
    [Fact]
    public void TheBandsTileTheRatingLine()
    {
        var bands = Level.All.Select(PuzzleBands.Of).ToList();

        Assert.Equal(0, bands[0].AtLeast);
        Assert.Equal(int.MaxValue, bands[^1].Below);
        for (var index = 1; index < bands.Count; index++)
        {
            Assert.Equal(bands[index - 1].Below, bands[index].AtLeast);
        }
    }

    [Fact(DisplayName = "The level list chooses the band")]
    public void TheLevelListChoosesTheBand()
    {
        var (atLeast, below) = PuzzleBands.Of(Level.All[2]);

        Assert.Equal((1300, 1600), (atLeast, below));
        Assert.True(PuzzleBands.Holds(Level.All[2], new Puzzle("a", "x", [], 1400, [])));
        Assert.False(PuzzleBands.Holds(Level.All[2], new Puzzle("b", "x", [], 900, [])));
    }

    [Fact]
    public void AQuestionLevelHasNoBand()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PuzzleBands.Of(Level.Coach));
    }
}