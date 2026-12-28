using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The slice the app carries: it parses, every row it keeps plays out, and the rules it is
/// held to are the rules on the board.
/// </summary>
public class PuzzleBookTests
{
    [Fact]
    public void AHeaderAndAPuzzleRowAreReadAsOnePuzzle()
    {
        var book = PuzzleSlice.Book(PuzzleSlice.MateInOne);

        var puzzle = Assert.Single(book.All);
        Assert.Equal("0LkeS", puzzle.Id);
        Assert.Equal(399, puzzle.Rating);
        Assert.Equal(2, puzzle.Moves.Count);
        Assert.Contains("mateIn1", puzzle.Themes);
    }

    [Fact]
    public void ARowWhoseLineDoesNotPlayOutIsReadButCannotBeShown()
    {
        // The book checks a row's shape and not its line, because replaying eighteen hundred
        // lines would freeze the page on the first puzzle. A line that does not play out is
        // refused when the puzzle is put on the board, and the desk steps over it.
        var broken = PuzzleSlice.MateInOne.Replace("f8d8", "f8d7", StringComparison.Ordinal);
        var puzzles = PuzzleSlice.Book(broken).All;

        var puzzle = Assert.Single(puzzles);
        Assert.Throws<ArgumentException>(() => new PuzzleRun(puzzle));
    }

    [Fact]
    public void TheDeskStepsOverAPuzzleWhoseLineDoesNotPlayOut()
    {
        var broken = PuzzleSlice.MateInOne.Replace("f8d8", "f8d7", StringComparison.Ordinal);
        var desk = new PuzzleDesk(PuzzleSlice.Book(broken, PuzzleSlice.FourMoves), pick: _ => 0);

        var run = desk.Open(Level.All[0]);

        Assert.NotNull(run);
        Assert.Equal("04YLh", run!.Puzzle.Id);
    }

    [Fact]
    public void ARowWhosePositionIsNotAPositionIsDropped()
    {
        var broken = "nope,not-a-fen,at-all,399,mateIn1";

        Assert.Empty(PuzzleSlice.Book(broken).All);
    }

    [Fact]
    public void ARowWhereThePlayerIsBlackIsDropped()
    {
        // The app has one board orientation and the player is always White, so a puzzle whose
        // solver is Black is not one this app can show.
        var whiteToMove = PuzzleSlice.FourMoves.Replace(" b - - 1 27", " w - - 1 27", StringComparison.Ordinal);

        Assert.Empty(PuzzleSlice.Book(whiteToMove).All);
    }

    [Fact]
    public void TheBandChoosesWhichPuzzlesAreOffered()
    {
        // Both fixtures are rated under 1000, so they are the weakest band and nowhere else.
        var book = PuzzleSlice.Book(
            PuzzleSlice.MateInOne,
            PuzzleSlice.FourMoves);

        Assert.Equal(2, book.InBand(Level.All[0]).Count);
        Assert.Empty(book.InBand(Level.All[1]));
        Assert.Empty(book.InBand(Level.All[5]));
    }

    [Fact]
    public void EveryPuzzleInTheShippedSlicePlaysOut()
    {
        var rows = PuzzleSlice.Csv().Split('\n').Count(line => line.Trim().Length > 0) - 1;

        Assert.Equal(rows, PuzzleSlice.Shipped().All.Count);
    }

    [Fact]
    public void EveryBandOfTheShippedSliceHasPuzzles()
    {
        var book = PuzzleSlice.Shipped();

        Assert.All(Level.All, level => Assert.Equal(300, book.InBand(level).Count));
    }

    [Fact]
    public void EveryPuzzleInTheShippedSliceHasAThemeWithWordsAndAnExplanation()
    {
        // A solved puzzle that cannot say what it was about, or why the idea works, would break
        // the page's promise, so the slice itself is held to both.
        Assert.All(PuzzleSlice.Shipped().All, puzzle =>
        {
            Assert.NotEqual(string.Empty, PuzzleThemes.Describe(puzzle.Themes));
            Assert.NotEqual(string.Empty, PuzzleThemes.Explain(puzzle.Themes));
        });
    }
}