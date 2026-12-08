using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// Which band is being solved and which puzzle is on the board. The desk owns no game and no
/// engine, and it writes nothing down, so the browser still keeps the level and nothing else.
/// </summary>
public class PuzzleDeskTests
{
    private static PuzzleBook Book => PuzzleSlice.Book(PuzzleSlice.MateInOne, PuzzleSlice.FourMoves);

    [Fact(DisplayName = "The band opens at the level in play")]
    public void TheBandOpensAtTheLevelInPlay()
    {
        var desk = new PuzzleDesk(Book);

        var run = desk.Open(Level.All[0]);

        Assert.NotNull(run);
        Assert.Equal(Level.All[0], desk.Band);
        Assert.True(PuzzleBands.Holds(Level.All[0], run!.Puzzle));
    }

    [Fact(DisplayName = "Another puzzle can be had at any time")]
    public void AnotherPuzzleCanBeHadAtAnyTime()
    {
        // A fixed pick, so the only thing that can make the second puzzle different is the desk.
        var desk = new PuzzleDesk(PuzzleSlice.Shipped(), pick: _ => 0);

        var first = desk.Open(Level.All[0]);
        var second = desk.Next();

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.NotEqual(first!.Puzzle.Id, second!.Puzzle.Id);
    }

    [Fact(DisplayName = "The band is not remembered")]
    public void TheBandIsNotRemembered()
    {
        var chosen = new PuzzleDesk(Book);
        chosen.Choose(Level.All[4]);
        Assert.Equal(Level.All[4], chosen.Band);

        // A new desk is a new visit: it opens at the weakest band, which is the level a browser
        // that never chose one gives, and nothing about the last visit is anywhere.
        var nextVisit = new PuzzleDesk(Book);

        Assert.Equal(Level.Weakest, nextVisit.Band);
    }

    [Fact]
    public void ABandWithNoPuzzlesLeavesNothingOnTheDesk()
    {
        var desk = new PuzzleDesk(Book);

        Assert.Null(desk.Open(Level.All[5]));
        Assert.Null(desk.Run);
    }

    [Fact]
    public void ClosingLeavesNothingOnTheDesk()
    {
        var desk = new PuzzleDesk(Book);
        desk.Open(Level.All[0]);
        Assert.NotNull(desk.Run);

        desk.Close();

        Assert.Null(desk.Run);
    }

    [Fact(DisplayName = "A solved puzzle is not offered again")]
    public void ASolvedPuzzleIsNotOfferedAgain()
    {
        var book = PuzzleSlice.Shipped();
        var first = book.InBand(Level.All[0])[0];
        var desk = new PuzzleDesk(book, solved: [first.Id], pick: _ => 0);

        var run = desk.Open(Level.All[0]);

        Assert.NotNull(run);
        Assert.NotEqual(first.Id, run!.Puzzle.Id);
        Assert.False(desk.BandFinished);
    }

    [Fact(DisplayName = "The last puzzle of a band says the band is finished")]
    public void TheLastPuzzleOfABandSaysTheBandIsFinished()
    {
        var book = PuzzleSlice.Book(PuzzleSlice.MateInOne, PuzzleSlice.FourMoves);
        var desk = new PuzzleDesk(book, solved: ["0LkeS"], pick: _ => 0);

        var run = desk.Open(Level.All[0]);

        Assert.NotNull(run);
        Assert.Equal("04YLh", run!.Puzzle.Id);
        Assert.False(desk.BandFinished);

        desk.MarkSolved("04YLh");

        Assert.True(desk.BandFinished);
    }

    [Fact(DisplayName = "A finished band still offers its puzzles")]
    public void AFinishedBandStillOffersItsPuzzles()
    {
        var book = PuzzleSlice.Book(PuzzleSlice.MateInOne, PuzzleSlice.FourMoves);
        var desk = new PuzzleDesk(book, solved: ["0LkeS", "04YLh"], pick: _ => 0);

        var run = desk.Open(Level.All[0]);

        Assert.NotNull(run);
        Assert.True(desk.BandFinished);
    }

    [Fact]
    public void TheDeskAlreadyKnowsWhichPuzzlesAreSolved()
    {
        // A finished band offers its puzzles again, and the desk can say that the one on the
        // board was solved before.
        var book = PuzzleSlice.Book(PuzzleSlice.MateInOne, PuzzleSlice.FourMoves);
        var desk = new PuzzleDesk(book, solved: ["0LkeS", "04YLh"], pick: _ => 0);

        desk.Open(Level.All[0]);

        Assert.True(desk.RunWasSolved);
        Assert.True(desk.BandFinished);
    }
}