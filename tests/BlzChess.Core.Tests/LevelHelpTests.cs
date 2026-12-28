using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// What a level does for a beginner beyond being weak. The weakest level is the only one
/// that carries it, and the levels the page never offers carry none.
/// </summary>
public class LevelHelpTests
{
    [Fact]
    public void OnlyTheWeakestLevelCarriesHelp()
    {
        Assert.NotNull(Level.Weakest.Help);
        Assert.All(Level.All.Skip(1), level => Assert.Null(level.Help));
    }

    [Fact]
    public void TheQuestionLevelsCarryNoHelp()
    {
        Assert.Null(Level.Coach.Help);
        Assert.Null(Level.Grader.Help);
    }

    [Fact]
    public void TheFirstGameTurnsHintsOnOffersNoMarksAndOffersTheLastMoveBack()
    {
        var help = Level.Weakest.Help;

        Assert.NotNull(help);
        Assert.True(help.HintsOn);
        Assert.False(help.OffersMarks);
        Assert.True(help.OffersTakeBack);
    }
}