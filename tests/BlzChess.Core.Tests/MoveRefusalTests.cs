using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The sentence the page gives a tap that moved nothing. Each case is a position written
/// as FEN, so the reason and the answer are both in the test.
/// </summary>
public class MoveRefusalTests
{
    /// <summary>Black rook on e8, knight on e2 pinned to the king on e1. White to move.</summary>
    private const string PinnedKnight = "4r1k1/8/8/8/8/8/4N3/4K3 w - - 0 1";

    /// <summary>The same rook, a pawn on a3 instead of the knight, so White is in check.</summary>
    private const string InCheck = "4r1k1/8/8/8/8/P7/8/4K3 w - - 0 1";

    private static Position At(string fen) => Position.FromFen(fen);

    private static int Sq(string name)
    {
        Assert.True(Squares.TryParse(name, out var square), name);
        return square;
    }

    [Fact(DisplayName = "A piece that cannot reach the square says so")]
    public void APieceThatCannotReachTheSquareSaysSo()
    {
        var said = MoveRefusal.Explain(At(Fen.StartingPosition), Color.White, Sq("g1"), Sq("a5"));

        Assert.Equal("Your knight cannot go there.", said);
    }

    [Fact]
    public void ARefusalIsSaidInTheLanguageInPlay()
    {
        Assert.Equal(
            "Skoczek nie może tam pójść.",
            MoveRefusal.Explain(At(Fen.StartingPosition), Color.White, Sq("g1"), Sq("a5"), Language.Polish));
        Assert.Equal(
            "Конь не может пойти туда.",
            MoveRefusal.Explain(At(Fen.StartingPosition), Color.White, Sq("g1"), Sq("a5"), Language.Russian));
        Assert.Equal(
            "Король под шахом.",
            MoveRefusal.Explain(At(InCheck), Color.White, Squares.None, Sq("a3"), Language.Russian));
    }

    [Fact(DisplayName = "A piece with nowhere to go says so")]
    public void APieceWithNowhereToGoSaysSo()
    {
        var said = MoveRefusal.Explain(At(PinnedKnight), Color.White, Squares.None, Sq("e2"));

        Assert.Equal("Your knight has nowhere to go.", said);
    }

    [Fact(DisplayName = "A tap while in check says the king is in check")]
    public void ATapWhileInCheckSaysTheKingIsInCheck()
    {
        var said = MoveRefusal.Explain(At(InCheck), Color.White, Squares.None, Sq("a3"));

        Assert.Equal("Your king is in check.", said);
    }

    [Fact(DisplayName = "A tap on another of your pieces says nothing")]
    public void ATapOnAnotherOfYourPiecesSaysNothing()
    {
        var said = MoveRefusal.Explain(At(Fen.StartingPosition), Color.White, Sq("g1"), Sq("b1"));

        Assert.Null(said);
    }

    [Fact(DisplayName = "A tap on an empty square says nothing")]
    public void ATapOnAnEmptySquareSaysNothing()
    {
        var said = MoveRefusal.Explain(At(Fen.StartingPosition), Color.White, Squares.None, Sq("e4"));

        Assert.Null(said);
    }

    [Fact]
    public void AMoveTheRulesAllowSaysNothing()
    {
        var said = MoveRefusal.Explain(At(Fen.StartingPosition), Color.White, Sq("e2"), Sq("e4"));

        Assert.Null(said);
    }

    [Fact]
    public void APieceThatCanMoveSaysNothingWhenItIsTapped()
    {
        var said = MoveRefusal.Explain(At(Fen.StartingPosition), Color.White, Squares.None, Sq("g1"));

        Assert.Null(said);
    }

    [Fact]
    public void ThePlayersTapIsNotExplainedWhenItIsNotTheirTurn()
    {
        // Black to move: no tap by the player is being refused.
        var said = MoveRefusal.Explain(At("4r1k1/8/8/8/8/8/4N3/4K3 b - - 0 1"), Color.White, Squares.None, Sq("e2"));

        Assert.Null(said);
    }
}