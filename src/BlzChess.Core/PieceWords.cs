namespace BlzChess.Core;

/// <summary>
/// The name of a piece, in the forms the page needs it: on its own, at the start of a
/// sentence, beside its colour, on the tray of taken pieces, and as the phrase the status
/// line says when the computer takes it. Polish and Russian agree gender with the piece, so
/// the forms are written out rather than built from one template with a noun hole.
/// </summary>
public static class PieceWords
{
    /// <summary>The piece's name on its own: <c>knight</c>, <c>конь</c>, <c>skoczek</c>.</summary>
    public static string Name(PieceType type, Language language) => Names[language][(int)type];

    /// <summary>
    /// The name where a sentence starts. English's refusal templates begin with "Your", so
    /// English keeps its lower-case noun; Polish and Russian have no such word and need the
    /// capital.
    /// </summary>
    public static string Sentence(PieceType type, Language language)
    {
        var name = Name(type, language);
        return language == Language.English
            ? name
            : $"{char.ToUpperInvariant(name[0])}{name[1..]}";
    }

    /// <summary>What a screen reader says for a piece: <c>white knight</c>.</summary>
    public static string Alt(Piece piece, Language language) =>
        $"{ColorWord(piece.Color, language, Feminine(piece.Type, language))} {Name(piece.Type, language)}";

    /// <summary>A piece on the tray of taken pieces: <c>a white knight</c>, or <c>a promoted white queen</c>.</summary>
    public static string Tray(Piece piece, bool promoted, Language language)
    {
        var name = Alt(piece, language);
        if (!promoted)
        {
            return language == Language.English ? $"a {name}" : name;
        }

        return language switch
        {
            Language.English => $"a promoted {name}",
            Language.Russian => $"{name} после превращения",
            Language.Polish => $"{name} po promocji",
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, "No tray name for that language"),
        };
    }

    /// <summary>The phrase the status line uses when the computer took this piece: <c>Knight taken</c>.</summary>
    public static string Taken(PieceType type, Language language) => TakenWords[language][(int)type];

    private static readonly IReadOnlyDictionary<Language, string[]> Names =
        new Dictionary<Language, string[]>
        {
            [Language.English] = ["pawn", "knight", "bishop", "rook", "queen", "king"],
            [Language.Russian] = ["пешка", "конь", "слон", "ладья", "ферзь", "король"],
            [Language.Polish] = ["pionek", "skoczek", "goniec", "wieża", "hetman", "król"],
        };

    private static readonly IReadOnlyDictionary<Language, string[]> TakenWords =
        new Dictionary<Language, string[]>
        {
            [Language.English] =
                ["Pawn taken", "Knight taken", "Bishop taken", "Rook taken", "Queen taken", "King taken"],
            [Language.Russian] =
                ["Пешка взята", "Конь взят", "Слон взят", "Ладья взята", "Ферзь взят", "Король взят"],
            [Language.Polish] =
                ["Pionek zabrany", "Skoczek zabrany", "Goniec zabrany", "Wieża zabrana", "Hetman zabrany", "Król zabrany"],
        };

    /// <summary>Whether this language makes the piece's name feminine, which the colour must follow.</summary>
    private static bool Feminine(PieceType type, Language language) => language switch
    {
        Language.Russian => type is PieceType.Pawn or PieceType.Rook,
        Language.Polish => type is PieceType.Rook,
        _ => false,
    };

    private static string ColorWord(Color color, Language language, bool feminine) => language switch
    {
        Language.English => color == Color.White ? "white" : "black",
        Language.Russian => (color, feminine) switch
        {
            (Color.White, false) => "белый",
            (Color.White, true) => "белая",
            (Color.Black, false) => "чёрный",
            _ => "чёрная",
        },
        Language.Polish => (color, feminine) switch
        {
            (Color.White, false) => "biały",
            (Color.White, true) => "biała",
            (Color.Black, false) => "czarny",
            _ => "czarna",
        },
        _ => throw new ArgumentOutOfRangeException(nameof(language), language, "No colour word for that language"),
    };
}