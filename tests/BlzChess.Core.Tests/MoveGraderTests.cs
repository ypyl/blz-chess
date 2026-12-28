using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The four words a move can earn, and the arithmetic behind them. The scores are the
/// engine's, stated from the side to move, which is the trap this file exists to pin down:
/// the position after the player's move is the opponent's to describe.
/// </summary>
public class MoveGraderTests
{
    private static Move Sq(string uci)
    {
        Assert.True(Move.TryParseUci(uci, out var move), uci);
        return move;
    }

    [Fact(DisplayName = "The move the engine would have played is marked best")]
    public void TheEngineChoiceIsBest()
    {
        var played = Sq("e2e4");

        // A score that says otherwise cannot make the engine's own move anything but best.
        Assert.Equal(
            MoveQuality.Best,
            MoveGrader.Grade(new(0, null, played), new(400, null, null), played));
    }

    [Fact(DisplayName = "A move that gives away little is marked good")]
    public void ALittleIsGood()
    {
        // Level position before and after, so the move cost nothing.
        Assert.Equal(
            MoveQuality.Good,
            MoveGrader.Grade(new(0, null, Sq("e2e4")), new(0, null, null), Sq("d2d4")));
    }

    [Fact(DisplayName = "A move that gives away something is marked dubious")]
    public void SomethingIsDubious()
    {
        // Black to move and a pawn and a half up: a real but survivable loss.
        Assert.Equal(
            MoveQuality.Dubious,
            MoveGrader.Grade(new(0, null, Sq("e2e4")), new(150, null, null), Sq("d2d4")));
    }

    [Fact(DisplayName = "A move that gives away a lot is marked bad")]
    public void ALotIsBad()
    {
        Assert.Equal(
            MoveQuality.Bad,
            MoveGrader.Grade(new(0, null, Sq("e2e4")), new(400, null, null), Sq("d2d4")));
    }

    [Fact]
    public void TheScoreAfterTheMoveIsReadFromTheOpponentsSide()
    {
        // White is three pawns up before and three up after: black is to move, and black's
        // score of -3 is white's +3. Reading it the other way round would call this a
        // disaster.
        Assert.Equal(
            MoveQuality.Good,
            MoveGrader.Grade(new(300, null, Sq("e2e4")), new(-300, null, null), Sq("d2d4")));
    }

    [Fact]
    public void AMateScoreIsAllOrNothing()
    {
        Assert.Equal(100, MoveGrader.WinPercent(new(null, 3, null)));
        Assert.Equal(0, MoveGrader.WinPercent(new(null, -2, null)));
        Assert.Equal(
            MoveQuality.Bad,
            MoveGrader.Grade(new(0, null, null), new(null, 2, null), Sq("d2d4")));
    }

    [Fact]
    public void NoAnswerMeansNoVerdict()
    {
        Assert.Null(MoveGrader.Grade(null, new(0, null, null), Sq("e2e4")));
        Assert.Null(MoveGrader.Grade(new(0, null, null), null, Sq("e2e4")));
    }

    [Fact(DisplayName = "A move that was the only legal one is not marked")]
    public void AForcedMoveIsNotMarked()
    {
        Assert.False(MoveGrader.WorthMarking(ply: 20, legalCount: 1));
        Assert.True(MoveGrader.WorthMarking(ply: 20, legalCount: 2));
    }

    [Fact(DisplayName = "The first eight half-moves are not marked")]
    public void TheOpeningIsNotMarked()
    {
        for (var ply = 1; ply <= MoveGrader.UnmarkedOpeningPlies; ply++)
        {
            Assert.False(MoveGrader.WorthMarking(ply, legalCount: 20));
        }

        Assert.True(MoveGrader.WorthMarking(MoveGrader.UnmarkedOpeningPlies + 1, legalCount: 20));
    }
}