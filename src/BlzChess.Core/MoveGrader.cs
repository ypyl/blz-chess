namespace BlzChess.Core;

/// <summary>
/// Turns two of the engine's answers into one verdict. The first describes the position
/// before the move, where it is the mover's turn; the second describes the position after
/// it, where the turn has passed to the opponent, so its score has to be turned around.
/// </summary>
public static class MoveGrader
{
    /// <summary>
    /// The slope of the curve that turns centipawns into winning chances. Centipawns are
    /// not linear in what they mean: three hundred of them off a won position is noise,
    /// and three hundred off a level one is a lost game. This is the logistic lichess
    /// publishes for the same job, so a mark here agrees with a chess site's.
    /// </summary>
    private const double Slope = 0.00368208;

    /// <summary>
    /// Half-moves left unmarked at the start of a game. This app has no opening book, and a
    /// depth-limited engine has opinions about move three that are not worth putting on a
    /// beginner's board.
    /// </summary>
    public const int UnmarkedOpeningPlies = 8;

    /// <summary>Winning chances given away, in percentage points, before a move stops being good.</summary>
    private const double GoodLoss = 10;

    /// <summary>The same, before a move stops being merely dubious.</summary>
    private const double DubiousLoss = 20;

    /// <summary>
    /// Whether a move is worth a verdict: not the opening, and not a move that was the only
    /// one the rules allowed, where there was no choice to judge.
    /// </summary>
    public static bool WorthMarking(int ply, int legalCount) =>
        legalCount > 1 && ply > UnmarkedOpeningPlies;

    /// <summary>
    /// The verdict for <paramref name="played"/>, or null when the engine did not answer
    /// well enough to judge. Matching the engine's own move is best whatever the score
    /// says, because a move the engine would have played cannot be improved on.
    /// </summary>
    // shortcut: three fixed bands and one marking depth, revisit when a quiet positional move is mislabelled often enough that players stop trusting the mark
    public static MoveQuality? Grade(EngineAnswer? before, EngineAnswer? after, Move played)
    {
        if (before is null || after is null)
        {
            return null;
        }

        if (before.Best is { } best && best == played)
        {
            return MoveQuality.Best;
        }

        var loss = Math.Max(0, WinPercent(before) - (100 - WinPercent(after)));
        return loss < GoodLoss
            ? MoveQuality.Good
            : loss < DubiousLoss
                ? MoveQuality.Dubious
                : MoveQuality.Bad;
    }

    /// <summary>
    /// Winning chances as a percentage, from the point of view of the side to move. A mate
    /// score is all or nothing; anything else is the logistic in <see cref="Slope"/>.
    /// </summary>
    public static double WinPercent(EngineAnswer answer)
    {
        ArgumentNullException.ThrowIfNull(answer);

        if (answer.Mate is { } mate)
        {
            return mate > 0 ? 100 : 0;
        }

        var cp = answer.Cp ?? 0;
        return 50 + (50 * ((2 / (1 + Math.Exp(-Slope * cp))) - 1));
    }
}