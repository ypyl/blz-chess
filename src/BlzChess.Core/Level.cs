namespace BlzChess.Core;

/// <summary>
/// One opponent level: what the engine is asked for, how often it is bypassed
/// for a random legal move, and what the page does to help a beginner at it. The weakest
/// level exists because Stockfish's floor is far above "does not know the rules".
/// </summary>
public sealed record Level(
    int Index,
    string Name,
    int SkillLevel,
    int Depth,
    int MoveTimeMs,
    double RandomChance,
    LevelHelp? Help = null)
{
    /// <summary>The ladder, weakest first. Order is the page's order and the spec's order.</summary>
    public static IReadOnlyList<Level> All { get; } =
    [
        new(1, "First game", SkillLevel: 0, Depth: 1, MoveTimeMs: 100, RandomChance: 0.80,
            Help: LevelHelp.FirstGame),
        new(2, "Learner", SkillLevel: 0, Depth: 2, MoveTimeMs: 150, RandomChance: 0.50),
        new(3, "Beginner", SkillLevel: 1, Depth: 4, MoveTimeMs: 200, RandomChance: 0.25),
        new(4, "Casual", SkillLevel: 5, Depth: 6, MoveTimeMs: 400, RandomChance: 0.05),
        new(5, "Club", SkillLevel: 12, Depth: 10, MoveTimeMs: 800, RandomChance: 0.0),
        new(6, "Expert", SkillLevel: 20, Depth: 16, MoveTimeMs: 1500, RandomChance: 0.0),
    ];

    private static readonly Dictionary<string, string> RussianNames = new()
    {
        ["First game"] = "Первая партия",
        ["Learner"] = "Новичок",
        ["Beginner"] = "Начинающий",
        ["Casual"] = "Любитель",
        ["Club"] = "Клубный игрок",
        ["Expert"] = "Эксперт",
    };

    private static readonly Dictionary<string, string> PolishNames = new()
    {
        ["First game"] = "Pierwsza partia",
        ["Learner"] = "Nowicjusz",
        ["Beginner"] = "Początkujący",
        ["Casual"] = "Amator",
        ["Club"] = "Klubowicz",
        ["Expert"] = "Ekspert",
    };

    /// <summary>
    /// The strength a question is answered at, never a level the page offers. A hint
    /// asked at the opponent's level would sometimes recommend the blunder that makes
    /// the weakest opponent feel like a first game. Depth is modest because the answer
    /// is drawn while the player waits.
    /// </summary>
    public static Level Coach { get; } = new(Index: 0, Name: "Coach", SkillLevel: 20, Depth: 12, MoveTimeMs: 600, RandomChance: 0.0);

    /// <summary>
    /// The strength a move is judged at, never a level the page offers. Depth only and no
    /// move time, because a verdict has to be the same verdict when the player takes the
    /// move back and plays it again: a search that stops on a clock answers differently on
    /// a slow phone.
    /// </summary>
    public static Level Grader { get; } =
        new(Index: 0, Name: "Grader", SkillLevel: 20, Depth: 12, MoveTimeMs: 0, RandomChance: 0.0);

    /// <summary>Whether the page shows a suggested move when it opens at this level.</summary>
    public bool HintsOnLoad => Help?.HintsOn ?? false;

    /// <summary>Whether the page offers the switch that marks the player's moves here.</summary>
    public bool OffersMarks => Help?.OffersMarks ?? true;

    /// <summary>Whether the page offers the last move back when the computer takes a real piece here.</summary>
    public bool OffersTakeBack => Help?.OffersTakeBack ?? false;

    /// <summary>
    /// The level's name in the language in play. The record's <see cref="Name"/> stays the
    /// stable English identity: a published puzzle set's path is built from it, and the level
    /// a browser keeps is its index, so translating the display name moves no file.
    /// </summary>
    public string NameFor(Language language) => language switch
    {
        Language.Russian => RussianNames.GetValueOrDefault(Name, Name),
        Language.Polish => PolishNames.GetValueOrDefault(Name, Name),
        _ => Name,
    };

    public static Level Weakest => All[0];

    public static Level Strongest => All[^1];

    public static Level ByIndex(int index) =>
        All.FirstOrDefault(level => level.Index == index)
        ?? throw new ArgumentOutOfRangeException(nameof(index), index, "No level with that index");

    /// <summary>
    /// The level a stored value names, or the weakest level when it names none. Storage keeps
    /// the index, because that is the ladder's own identity and the name is a word on the
    /// page. A value that is missing, not a number, or off the ladder means there is no choice
    /// to come back to, which is the same thing as never having chosen.
    /// </summary>
    public static Level FromStored(string? stored) =>
        int.TryParse(stored, out var index)
            ? All.FirstOrDefault(level => level.Index == index) ?? Weakest
            : Weakest;
}