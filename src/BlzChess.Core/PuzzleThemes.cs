namespace BlzChess.Core;

/// <summary>
/// What a puzzle was about, in the page's words, and why the idea works. The words live here
/// rather than in the markup so a test can pin them, and the list is checked against the slice:
/// a tag with no word is silent rather than shown as jargon, and a test refuses a slice that
/// would leave a solved puzzle with nothing to say or nothing to explain.
/// </summary>
public static class PuzzleThemes
{
    /// <summary>
    /// The tags worth naming, most specific first: a puzzle tagged <c>mateIn1</c> and
    /// <c>fork</c> is a mate in one, so the order here decides which one is named and explained.
    /// </summary>
    private static readonly (string Tag, string Words, string Why)[] Named =
    [
        ("mateIn1", "a mate in one",
            "A mate in one ends the game at once: the king is attacked and cannot escape."),
        ("mateIn2", "a mate in two",
            "A mate in two cannot be stopped: every defence still ends in mate."),
        ("smotheredMate", "a smothered mate",
            "A smothered mate traps the king behind its own pieces."),
        ("backRankMate", "a back-rank mate",
            "A back-rank mate traps the king behind its own pawns."),
        ("doubleCheck", "a double check",
            "Two pieces check the king at once, so no single move can stop both."),
        ("fork", "a fork",
            "A fork attacks two pieces at once, so one of them is lost."),
        ("pin", "a pin",
            "A pinned piece cannot move without exposing what stands behind it."),
        ("skewer", "a skewer",
            "A skewer attacks a valuable piece, and what stands behind it falls."),
        ("discoveredAttack", "a discovered attack",
            "Moving one piece uncovers the attack of another."),
        ("xRayAttack", "an x-ray attack",
            "An x-ray attack strikes through a piece to what stands behind it."),
        ("interference", "an interference",
            "An interference cuts the line between a defender and what it guards."),
        ("deflection", "a deflection",
            "A deflection draws a defender away from the piece it was guarding."),
        ("attraction", "an attraction",
            "An attraction lures a piece onto the square where the tactic works."),
        ("sacrifice", "a sacrifice",
            "A sacrifice gives up material to gain something greater."),
        ("hangingPiece", "a hanging piece",
            "A hanging piece is undefended and can simply be taken."),
        ("trappedPiece", "a trapped piece",
            "A trapped piece has no safe square left and cannot be saved."),
        ("promotion", "a promotion",
            "A pawn that reaches the last rank becomes a queen."),
        ("enPassant", "an en passant",
            "An en passant takes a pawn that tried to slip past it."),
        ("castling", "castling",
            "Castling moves the king to safety and brings the rook into play."),
        ("endgame", "an endgame",
            "An endgame leaves few pieces, so every move and every tempo counts."),
        ("middlegame", "a middlegame",
            "A middlegame is where the pieces fight for squares and targets."),
        ("opening", "an opening",
            "An opening decides where the pieces will stand for the fight ahead."),
    ];

    /// <summary>The words and the reason for every named tag, in the two other languages.</summary>
    private static readonly IReadOnlyDictionary<Language, IReadOnlyDictionary<string, (string Words, string Why)>> Translated =
        new Dictionary<Language, IReadOnlyDictionary<string, (string Words, string Why)>>
        {
            [Language.Russian] = new Dictionary<string, (string Words, string Why)>
            {
                ["mateIn1"] = ("мат в один ход",
                    "Мат в один ход сразу заканчивает партию: король под шахом и не может уйти."),
                ["mateIn2"] = ("мат в два хода",
                    "Мата в два хода не избежать: любая защита всё равно ведёт к мату."),
                ["smotheredMate"] = ("спёртый мат",
                    "Спёртый мат запирает короля за его же фигурами."),
                ["backRankMate"] = ("мат на последней горизонтали",
                    "Мат на последней горизонтали запирает короля за его же пешками."),
                ["doubleCheck"] = ("двойной шах",
                    "Две фигуры дают шах королю одновременно, поэтому один ход не может закрыть оба шаха."),
                ["fork"] = ("вилка",
                    "Вилка нападает на две фигуры сразу, поэтому одна из них теряется."),
                ["pin"] = ("связка",
                    "Связанная фигура не может двинуться, не открыв то, что за ней."),
                ["skewer"] = ("сквозное нападение",
                    "Сквозное нападение бьёт по ценной фигуре, и то, что за ней, теряется."),
                ["discoveredAttack"] = ("вскрытое нападение",
                    "Ход одной фигуры открывает нападение другой."),
                ["xRayAttack"] = ("рентген",
                    "Рентген бьёт сквозь фигуру в то, что стоит за ней."),
                ["interference"] = ("перекрытие",
                    "Перекрытие разрывает линию между защитником и тем, что он прикрывает."),
                ["deflection"] = ("отвлечение",
                    "Отвлечение уводит защитника от фигуры, которую он прикрывал."),
                ["attraction"] = ("завлечение",
                    "Завлечение манит фигуру на поле, где тактика срабатывает."),
                ["sacrifice"] = ("жертва",
                    "Жертва отдаёт материал ради чего-то большего."),
                ["hangingPiece"] = ("висячая фигура",
                    "Висячая фигура не защищена, и её можно просто взять."),
                ["trappedPiece"] = ("запертая фигура",
                    "Запертой фигуре некуда уйти, и спасти её нельзя."),
                ["promotion"] = ("превращение пешки",
                    "Пешка, дошедшая до последней горизонтали, становится ферзём."),
                ["enPassant"] = ("взятие на проходе",
                    "Взятие на проходе берёт пешку, которая пыталась проскочить мимо."),
                ["castling"] = ("рокировка",
                    "Рокировка уводит короля в безопасность и вводит в игру ладью."),
                ["endgame"] = ("эндшпиль",
                    "В эндшпиле мало фигур, поэтому важны каждый ход и каждый темп."),
                ["middlegame"] = ("миттельшпиль",
                    "В миттельшпиле фигуры борются за поля и цели."),
                ["opening"] = ("дебют",
                    "Дебют решает, где фигуры встретят предстоящую борьбу."),
            },
            [Language.Polish] = new Dictionary<string, (string Words, string Why)>
            {
                ["mateIn1"] = ("mat w jednym posunięciu",
                    "Mat w jednym posunięciu kończy grę od razu: król jest atakowany i nie ma ucieczki."),
                ["mateIn2"] = ("mat w dwóch posunięciach",
                    "Mata w dwóch posunięciach nie da się uniknąć: każda obrona kończy się matem."),
                ["smotheredMate"] = ("mat duszony",
                    "Mat duszony więzi króla za jego własnymi figurami."),
                ["backRankMate"] = ("mat na ostatniej linii",
                    "Mat na ostatniej linii więzi króla za jego własnymi pionkami."),
                ["doubleCheck"] = ("podwójny szach",
                    "Dwie figury szachują króla naraz, więc jeden ruch nie może zasłonić obu szachów."),
                ["fork"] = ("widełki",
                    "Widełki atakują dwie figury naraz, więc jedna z nich ginie."),
                ["pin"] = ("związanie",
                    "Związana figura nie może się ruszyć, bo odsłoni to, co stoi za nią."),
                ["skewer"] = ("szpila",
                    "Szpila atakuje cenną figurę, a to, co stoi za nią, przepada."),
                ["discoveredAttack"] = ("odkryty atak",
                    "Ruch jednej figury odsłania atak drugiej."),
                ["xRayAttack"] = ("atak rentgenowski",
                    "Atak rentgenowski sięga przez figurę do tego, co stoi za nią."),
                ["interference"] = ("przecięcie",
                    "Przecięcie przecina linię między obrońcą a tym, co chroni."),
                ["deflection"] = ("odciągnięcie",
                    "Odciągnięcie zabiera obrońcę od figury, której pilnował."),
                ["attraction"] = ("zwabienie",
                    "Zwabienie wciąga figurę na pole, na którym działa taktyka."),
                ["sacrifice"] = ("poświęcenie",
                    "Poświęcenie oddaje material dla czegoś większego."),
                ["hangingPiece"] = ("wisząca figura",
                    "Wisząca figura jest niebroniona i można ją po prostu zbić."),
                ["trappedPiece"] = ("uwięziona figura",
                    "Uwięziona figura nie ma bezpiecznego pola i nie da się jej uratować."),
                ["promotion"] = ("promocja",
                    "Pionek, który dotrze do ostatniej linii, staje się hetmanem."),
                ["enPassant"] = ("bicie w przelocie",
                    "Bicie w przelocie zbija pionka, który próbował prześliznąć się obok."),
                ["castling"] = ("roszada",
                    "Roszada chowa króla w bezpieczne miejsce i włącza do gry wieżę."),
                ["endgame"] = ("końcówka",
                    "W końcówce jest mało figur, więc liczy się każdy ruch i każde tempo."),
                ["middlegame"] = ("gra środkowa",
                    "W grze środkowej figury walczą o pola i cele."),
                ["opening"] = ("debiut",
                    "Debiut decyduje, gdzie figury staną do walki."),
            },
        };

    /// <summary>
    /// What the puzzle was about, or an empty string when nothing in its tags is named. One
    /// phrase, because it is read in a sentence: "Solved. A fork."
    /// </summary>
    public static string Describe(IEnumerable<string> themes, Language language = Language.English) =>
        MostSpecific(themes) is { } named ? PairOf(named, language).Words : string.Empty;

    /// <summary>
    /// Why the idea works, in one sentence, or an empty string when nothing in the puzzle's tags
    /// is named. One sentence, because it is read under the status line: "A fork attacks two
    /// pieces at once, so one of them is lost."
    /// </summary>
    public static string Explain(IEnumerable<string> themes, Language language = Language.English) =>
        MostSpecific(themes) is { } named ? PairOf(named, language).Why : string.Empty;

    /// <summary>Every tag with a word, for the test that holds the slice to it.</summary>
    public static IReadOnlyList<string> Tags => [.. Named.Select(named => named.Tag)];

    /// <summary>The most specific tag the puzzle carries, or nothing when no tag is named.</summary>
    private static (string Tag, string Words, string Why)? MostSpecific(IEnumerable<string> themes)
    {
        ArgumentNullException.ThrowIfNull(themes);
        var tags = themes as IReadOnlySet<string> ?? new HashSet<string>(themes, StringComparer.Ordinal);
        foreach (var named in Named)
        {
            if (tags.Contains(named.Tag))
            {
                return named;
            }
        }

        return null;
    }

    private static (string Words, string Why) PairOf((string Tag, string Words, string Why) named, Language language) =>
        language != Language.English
        && Translated.TryGetValue(language, out var byTag)
        && byTag.TryGetValue(named.Tag, out var translated)
            ? translated
            : (named.Words, named.Why);
}