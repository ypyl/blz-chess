namespace BlzChess.Web;

/// <summary>
/// The puzzle slice the app carries. It is embedded in the assembly rather than fetched: a
/// resource cannot 404, is not touched by the deploy's base-path rewrite, and needs no entry
/// in the service worker's install list, which is one less way for a visitor to get a board
/// with no puzzles on it. `scripts/build-puzzles.mjs` writes the file.
/// </summary>
public static class PuzzleData
{
    /// <summary>The slice as text, parsed by <see cref="Core.PuzzleBook"/>.</summary>
    public static string Csv()
    {
        using var stream = typeof(PuzzleData).Assembly.GetManifestResourceStream("puzzles.csv")
            ?? throw new InvalidOperationException("The puzzle slice is not embedded in the app.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}