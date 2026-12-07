using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The puzzle slice the app ships, as the tests see it: the real file, not a fixture written
/// to pass. A row that the rules reject is a board that stops in front of a player.
/// </summary>
internal static class PuzzleSlice
{
    /// <summary>A four-move puzzle: a real row from the slice, used where a line has to be longer than a mate in one.</summary>
    public const string FourMoves =
        "04YLh,6k1/p6p/2p1q1pB/3B4/3b4/P4QP1/1r5P/5R1K b - - 1 27,e6d5 f3d5 c6d5 f1f8,413,"
        + "clearance endgame master mate mateIn2 operaMate short";

    /// <summary>A mate in one: the other side moves, then the player mates.</summary>
    public const string MateInOne =
        "0LkeS,1k3Qnr/ppp4p/8/3r4/3P4/8/Pq4PP/R4RK1 b - - 1 17,d5d8 f8d8,399,"
        + "hangingPiece mate mateIn1 middlegame oneMove";

    public const string Header = "id,fen,moves,rating,themes";

    public static PuzzleBook Book(params string[] rows) =>
        PuzzleBook.FromCsv(string.Join('\n', [Header, .. rows]));

    public static string Csv()
    {
        using var stream = typeof(PuzzleSlice).Assembly.GetManifestResourceStream("puzzles.csv")
            ?? throw new InvalidOperationException("The slice is not embedded in the test assembly.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static PuzzleBook Shipped() => PuzzleBook.FromCsv(Csv());
}