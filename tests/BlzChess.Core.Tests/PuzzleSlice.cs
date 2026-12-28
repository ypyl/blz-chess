using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The puzzle sets the app ships, as the tests see them: the file the app carries and the files
/// served beside it, not fixtures written to pass. A row the rules reject is a board that stops
/// in front of a player.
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

    /// <summary>One set served beside the app: the name the page would ask for, and what is in it.</summary>
    public sealed record Pack(string Name, PuzzleBook Book)
    {
        /// <summary>The level and the set number the name claims, read the way the page builds it.</summary>
        public (Level Level, int Set) Place => PlaceOf(Name);
    }

    public static PuzzleBook Book(params string[] rows) =>
        PuzzleBook.FromCsv(string.Join('\n', [Header, .. rows]));

    /// <summary>The mate in one with another id and rating, so a test can build a band of several puzzles.</summary>
    public static string Row(string id, int rating) =>
        MateInOne.Replace("0LkeS", id, StringComparison.Ordinal)
                 .Replace(",399,", $",{rating},", StringComparison.Ordinal);

    public static string Csv()
    {
        using var stream = typeof(PuzzleSlice).Assembly.GetManifestResourceStream("puzzles.csv")
            ?? throw new InvalidOperationException("The slice is not embedded in the test assembly.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static PuzzleBook Shipped() => PuzzleBook.FromCsv(Csv());

    /// <summary>Every set the release publishes beside the app, in the order the names sort.</summary>
    public static IReadOnlyList<Pack> Packs()
    {
        var assembly = typeof(PuzzleSlice).Assembly;
        return
        [
            .. assembly.GetManifestResourceNames()
                .Where(name => name.StartsWith("puzzles/", StringComparison.Ordinal))
                .Order(StringComparer.Ordinal)
                .Select(name => new Pack(name, PuzzleBook.FromCsv(Text(assembly, name)))),
        ];
    }

    /// <summary>
    /// The level and set a file name names. A name the page would never build throws, which is
    /// how the packs are held to the rule that built them.
    /// </summary>
    public static (Level Level, int Set) PlaceOf(string name)
    {
        var file = name["puzzles/".Length..^".csv".Length];
        var at = file.LastIndexOf("-set", StringComparison.Ordinal);
        if (at < 0)
        {
            throw new ArgumentException($"{name} is not named for a level and a set", nameof(name));
        }

        var slug = file[..at];
        var level = Level.All.Single(one => PuzzleSets.Slug(one) == slug);
        return (level, int.Parse(file[(at + 4)..]));
    }

    private static string Text(System.Reflection.Assembly assembly, string name)
    {
        using var stream = assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The set {name} is not embedded in the test assembly.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}