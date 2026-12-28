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
    public async Task AFinishedBandStillOffersItsPuzzles()
    {
        var book = PuzzleSlice.Book(PuzzleSlice.MateInOne, PuzzleSlice.FourMoves);
        var desk = new PuzzleDesk(book, solved: ["0LkeS", "04YLh"], pick: _ => 0);

        var run = desk.Open(Level.All[0]);

        Assert.NotNull(run);
        Assert.True(desk.BandFinished);

        // The address answered that it has no further set for this level. The band is finished and
        // it still puts a puzzle on the board rather than becoming a dead end, and it asks nothing
        // more: a host that has said it has nothing is not asked again this visit.
        var renewal = await desk.RenewAsync((_, _) => Task.FromResult(PuzzleSets.Answer.None));

        Assert.Equal(PuzzleSets.Renewal.NothingMore, renewal);
        Assert.True(desk.NothingMore);
        Assert.False(desk.WantsAnotherSet);
        Assert.NotNull(desk.Next());
        Assert.True(desk.BandFinished);
    }

    [Fact(DisplayName = "A finished level brings in a set the player has not solved")]
    public async Task AFinishedLevelBringsInASetThePlayerHasNotSolved()
    {
        var carried = PuzzleSlice.Book(PuzzleSlice.Row("one", 399));
        var brought = PuzzleSlice.Book(PuzzleSlice.Row("two", 420));
        var desk = new PuzzleDesk(carried, solved: ["one"]);

        desk.Open(Level.All[0]);
        Assert.True(desk.BandFinished);
        Assert.True(desk.WantsAnotherSet);

        var asked = new List<int>();
        var renewal = await desk.RenewAsync((level, set) =>
        {
            Assert.Equal(Level.All[0], level);
            asked.Add(set);
            return Task.FromResult(PuzzleSets.Answer.With(brought));
        });

        Assert.Equal(PuzzleSets.Renewal.Brought, renewal);
        Assert.Equal([2], asked);
        Assert.NotNull(desk.Run);
        Assert.Equal("two", desk.Run!.Puzzle.Id);
        Assert.False(desk.BandFinished);
        Assert.Equal(2, desk.SetsInHand);
    }

    [Fact(DisplayName = "The page looks only when a level is finished")]
    public void ThePageLooksOnlyWhenALevelIsFinished()
    {
        // Asking for another puzzle at a level that still has one goes through the desk and
        // nowhere else. The desk is the only thing that can ask, and it does not.
        var book = PuzzleSlice.Book(PuzzleSlice.Row("one", 399), PuzzleSlice.Row("two", 420));
        var desk = new PuzzleDesk(book, pick: _ => 0);

        desk.Open(Level.All[0]);
        desk.Next();
        desk.Next();

        Assert.Equal(PuzzleSets.First, desk.SetsInHand);
        Assert.False(desk.NothingMore);
        Assert.False(desk.BandFinished);
        Assert.False(desk.WantsAnotherSet);
    }

    [Fact(DisplayName = "Another set needs a connection")]
    public async Task AnotherSetNeedsAConnection()
    {
        var book = PuzzleSlice.Book(PuzzleSlice.Row("one", 399));
        var desk = new PuzzleDesk(book, solved: ["one"]);
        desk.Open(Level.All[0]);

        var renewal = await desk.RenewAsync((_, _) => Task.FromResult(PuzzleSets.Answer.Unreachable));

        Assert.Equal(PuzzleSets.Renewal.Unreachable, renewal);
        Assert.False(desk.NothingMore);

        // What is in hand still works: a puzzle is on the board, and the solution still solves it.
        Assert.NotNull(desk.Run);
        var run = desk.Run!;
        Assert.Equal(PuzzleOutcome.Solved, run.Play(Square("f8d8")));
        Assert.True(desk.RunWasSolved);
    }

    [Fact(DisplayName = "The set that arrives is not kept between visits")]
    public async Task TheSetThatArrivesIsNotKeptBetweenVisits()
    {
        var carried = PuzzleSlice.Book(PuzzleSlice.Row("one", 399));
        var brought = PuzzleSlice.Book(PuzzleSlice.Row("two", 420));

        var visit = new PuzzleDesk(carried, solved: ["one"]);
        visit.Open(Level.All[0]);
        await visit.RenewAsync((_, _) => Task.FromResult(PuzzleSets.Answer.With(brought)));
        Assert.Equal("two", visit.Run!.Puzzle.Id);

        // The next visit is a new desk, built from what the app carries and the ids the browser
        // kept. Nothing was written down about the set that came in.
        var again = new PuzzleDesk(carried, solved: ["one"]);
        again.Open(Level.All[0]);

        Assert.Equal(PuzzleSets.First, again.SetsInHand);
        Assert.True(again.BandFinished);
        Assert.Equal("one", again.Run!.Puzzle.Id);
    }

    [Fact(DisplayName = "A level whose sets are all solved says so")]
    public async Task ALevelWhoseSetsAreAllSolvedSaysSo()
    {
        var carried = PuzzleSlice.Book(PuzzleSlice.Row("one", 399));
        var second = PuzzleSlice.Book(PuzzleSlice.Row("two", 420));
        var desk = new PuzzleDesk(carried, solved: ["one", "two"]);
        desk.Open(Level.All[0]);

        // The first set it asks for is one the player finished, so the desk passes over it rather
        // than offering it again, and stops when the address says there is nothing after it.
        var renewal = await desk.RenewAsync((_, set) => Task.FromResult(
            set == 2 ? PuzzleSets.Answer.With(second) : PuzzleSets.Answer.None));

        Assert.Equal(PuzzleSets.Renewal.NothingMore, renewal);
        Assert.True(desk.NothingMore);
        Assert.True(desk.BandFinished);
        Assert.Equal(2, desk.SetsInHand);
        Assert.NotNull(desk.Run);
    }

    private static Move Square(string uci)
    {
        Assert.True(Move.TryParseUci(uci, out var move), uci);
        return move;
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