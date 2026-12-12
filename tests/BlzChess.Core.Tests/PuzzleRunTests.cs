using System.Reflection;

using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// One puzzle being solved. What matters is that the board only moves when the move is the
/// solution's, that the other side's answers come from the line, and that a mate in one is a
/// mate whatever the line names.
/// </summary>
public class PuzzleRunTests
{
    private static Move Sq(string uci)
    {
        Assert.True(Move.TryParseUci(uci, out var move), uci);
        return move;
    }

    private static int At(string name)
    {
        Assert.True(Squares.TryParse(name, out var square), name);
        return square;
    }

    private static PuzzleRun MateInOne() => new(PuzzleSlice.Book(PuzzleSlice.MateInOne).All[0]);

    private static PuzzleRun FourMoves() => new(PuzzleSlice.Book(PuzzleSlice.FourMoves).All[0]);

    [Fact(DisplayName = "A puzzle opens after the other side's move")]
    public void APuzzleOpensAfterTheOtherSidesMove()
    {
        var run = FourMoves();

        // The published position is before Black's move; the board is the one after it.
        Assert.NotEqual(Position.FromFen(run.Puzzle.Fen).PlacementKey(), run.Position.PlacementKey());
        Assert.Equal(Color.White, run.Position.SideToMove);
        Assert.Equal(Sq("e6d5"), run.LastMove);
    }

    [Fact(DisplayName = "The solution move is played")]
    public void TheSolutionMoveIsPlayed()
    {
        var run = FourMoves();

        Assert.Equal(PuzzleOutcome.Advancing, run.Play(Sq("f3d5")));
        Assert.Contains(Sq("f3d5"), run.Moves);
        Assert.Equal(Color.White, run.Position.SideToMove);
    }

    [Fact(DisplayName = "The opponent answers from the solution")]
    public void TheOpponentAnswersFromTheSolution()
    {
        var run = FourMoves();

        run.Play(Sq("f3d5"));

        // Black's c6d5 comes from the line, not from a search, and it is the move on the board.
        Assert.Equal(Sq("c6d5"), run.LastMove);
        Assert.Equal(3, run.Moves.Count);
        Assert.Null(run.Position[At("c6")]);
    }

    [Fact(DisplayName = "Another move is taken back and says so")]
    public void AnotherMoveIsTakenBackAndSaysSo()
    {
        var run = FourMoves();
        var before = run.Position.PlacementKey();
        var moves = run.Moves.Count;

        Assert.Equal(PuzzleOutcome.NotTheMove, run.Play(Sq("f1e1")));

        Assert.Equal(before, run.Position.PlacementKey());
        Assert.Equal(moves, run.Moves.Count);
        Assert.Equal(Color.White, run.Position.SideToMove);
        Assert.NotNull(run.Position[At("f1")]);
        Assert.Null(run.Position[At("e1")]);
    }

    [Fact(DisplayName = "Solving says so")]
    public void SolvingSaysSo()
    {
        var run = MateInOne();

        Assert.Equal(PuzzleOutcome.Solved, run.Play(Sq("f8d8")));
        Assert.True(run.Solved);
    }

    [Fact(DisplayName = "The solved puzzle names its idea")]
    public void TheSolvedPuzzleNamesItsIdea()
    {
        var run = MateInOne();
        run.Play(Sq("f8d8"));

        Assert.Equal("a mate in one", PuzzleThemes.Describe(run.Puzzle.Themes));
    }

    [Fact(DisplayName = "The solved puzzle explains its idea")]
    public void TheSolvedPuzzleExplainsItsIdea()
    {
        var run = MateInOne();
        run.Play(Sq("f8d8"));

        Assert.Equal(
            "A mate in one ends the game at once: the king is attacked and cannot escape.",
            PuzzleThemes.Explain(run.Puzzle.Themes));
    }

    [Fact(DisplayName = "A different mate in one is accepted")]
    public void ADifferentMateInOneIsAccepted()
    {
        // A position with one mate the line names and another one it does not. The published
        // set says any mating move wins, so the board must not insist on its own move.
        var puzzle = new Puzzle(
            "test",
            "7k/8/6K1/8/8/8/8/R7 b - - 0 1",
            [Sq("h8g8"), Sq("a1a5")],
            900,
            ["mateIn1", "endgame"]);

        var run = new PuzzleRun(puzzle);

        Assert.Equal(PuzzleOutcome.Solved, run.Play(Sq("a1a8")));
    }

    [Fact(DisplayName = "A puzzle never asks the engine")]
    public void APuzzleNeverAsksTheEngine()
    {
        // Structural, and therefore stronger than a counting fake: the puzzle loop has no way
        // to reach an engine, and this fails the day someone gives it one.
        var type = typeof(PuzzleRun);
        Assert.DoesNotContain(
            type.GetConstructors().SelectMany(constructor => constructor.GetParameters()),
            parameter => typeof(IEngine).IsAssignableFrom(parameter.ParameterType));
        Assert.DoesNotContain(
            type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic),
            field => typeof(IEngine).IsAssignableFrom(field.FieldType));
    }

    [Fact(DisplayName = "A puzzle works when the engine does not")]
    public void APuzzleWorksWhenTheEngineDoesNot()
    {
        // No engine is involved, which is the structural version of this: there is nothing
        // that can be broken.
        var run = MateInOne();

        Assert.Equal(PuzzleOutcome.Solved, run.Play(Sq("f8d8")));
    }

    [Fact]
    public void APlayAfterSolvingIsARefusedCallerBug()
    {
        var run = MateInOne();
        run.Play(Sq("f8d8"));

        Assert.Throws<InvalidOperationException>(() => run.Play(Sq("a1a2")));
    }
}