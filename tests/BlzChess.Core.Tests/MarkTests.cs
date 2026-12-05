using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The mark the board shows after the player's move, and everything that must not come
/// with it: no mark for the computer, none in the opening, none for a forced move, and
/// none that outlives the move it belongs to.
/// </summary>
public class MarkTests
{
    // A legal opening that leaves the player on their fifth move, the first one the marks
    // are allowed to judge, with one reply spare for the move after it.
    private static readonly string[] Opening = ["e2e4", "g1f3", "f1c4", "d2d3"];
    private static readonly string[] Replies = ["e7e5", "b8c6", "g8f6", "f8c5", "d7d6", "b7b6"];

    private static Move Sq(string uci)
    {
        Assert.True(Move.TryParseUci(uci, out var move), uci);
        return move;
    }

    /// <summary>Every position is worth nothing both times: the move cost nothing.</summary>
    private static EngineAnswer? Even(string fen) => new(0, null, null);

    /// <summary>
    /// White to move is the position the player was looking at; black to move is what the
    /// player's move produced. A big score for black is a bad move by white.
    /// </summary>
    private static EngineAnswer? BlackUp(string fen) =>
        fen.Contains(" b ", StringComparison.Ordinal) ? new(900, null, null) : new(0, null, null);

    private static async Task<GameFlow> OpeningWithMarksAsync(RateEngine engine)
    {
        var flow = new GameFlow(engine, Level.Strongest);
        flow.ToggleMarks();

        foreach (var uci in Opening)
        {
            Assert.True(flow.TryPlayerMove(Sq(uci), out _), uci);
            Assert.NotNull(await flow.PlayEngineMoveAsync());
            Assert.False(await flow.GradeAsync());
            Assert.Null(flow.Verdict);
        }

        return flow;
    }

    private static async Task PlayAsync(GameFlow flow, string uci)
    {
        Assert.True(flow.TryPlayerMove(Sq(uci), out _), uci);
        await flow.PlayEngineMoveAsync();
        await flow.GradeAsync();
    }

    [Fact(DisplayName = "No move is marked until the switch is on")]
    public async Task NoMoveIsMarkedUntilTheSwitchIsOn()
    {
        var flow = new GameFlow(new RateEngine(Even, Replies), Level.Strongest);

        Assert.False(flow.Marks);
        await PlayAsync(flow, "e2e4");
        await PlayAsync(flow, "g1f3");

        Assert.Null(flow.Verdict);
    }

    [Fact(DisplayName = "The switch asks the engine nothing while it is off")]
    public async Task TheSwitchAsksTheEngineNothingWhileItIsOff()
    {
        var engine = new RateEngine(Even, Replies);
        var flow = new GameFlow(engine, Level.Strongest);

        await PlayAsync(flow, "e2e4");
        await PlayAsync(flow, "g1f3");
        await flow.GradeAsync();

        Assert.Equal(0, engine.GraderCalls);
    }

    [Fact(DisplayName = "The first eight half-moves are not marked")]
    public async Task TheFirstEightHalfMovesAreNotMarked()
    {
        var flow = await OpeningWithMarksAsync(new RateEngine(Even, Replies));

        Assert.Equal(8, flow.Session.Game.Moves.Count);
        Assert.Null(flow.Verdict);

        await PlayAsync(flow, "c2c3");

        Assert.NotNull(flow.Verdict);
    }

    [Fact(DisplayName = "The computer's moves are not marked")]
    public async Task TheComputerIsNotMarked()
    {
        var flow = await OpeningWithMarksAsync(new RateEngine(Even, Replies));

        await PlayAsync(flow, "c2c3");

        var verdict = flow.Verdict;
        Assert.NotNull(verdict);
        Assert.Equal(Sq("c2c3"), verdict.Value.Move);
        Assert.Equal(Sq("c2c3").To, verdict.Value.Square);
    }

    [Fact(DisplayName = "A weak opponent does not make a bad move look good")]
    public async Task AWeakOpponentDoesNotMakeABadMoveLookGood()
    {
        var engine = new RateEngine(BlackUp, Replies);
        var flow = await OpeningWithMarksAsync(engine);

        // The opponent is weak; the judging is not. Not the weakest level, because that
        // one offers no marks at all: a beginner is not graded here.
        flow.ChangeLevel(Level.All[1]);
        await PlayAsync(flow, "c2c3");

        Assert.Equal(MoveQuality.Bad, flow.Verdict?.Quality);
        Assert.All(engine.GraderLevels, level => Assert.Equal(Level.Grader, level));
    }

    [Fact(DisplayName = "A checkmating move is marked best")]
    public async Task ACheckmatingMoveIsMarkedBest()
    {
        // 1.e4 Nc6 2.Bc4 Nf6 3.Qh5 a6 4.a3 h6 5.Qxf7#: the bishop covers f7, and the
        // king has no square to run to.
        var engine = new RateEngine(Even, "b8c6", "g8f6", "a7a6", "h7h6");
        var flow = new GameFlow(engine, Level.Strongest);
        flow.ToggleMarks();

        await PlayAsync(flow, "e2e4");
        await PlayAsync(flow, "f1c4");
        await PlayAsync(flow, "d1h5");
        await PlayAsync(flow, "a2a3");
        Assert.Equal(GameStage.Playing, flow.Stage);

        await PlayAsync(flow, "h5f7");

        Assert.Equal(GameStage.Finished, flow.Stage);
        Assert.Equal(ResultKind.Checkmate, flow.Result.Kind);
        Assert.Equal(new MoveVerdict(Sq("h5f7"), MoveQuality.Best), flow.Verdict);
    }

    [Fact(DisplayName = "A verdict changes nothing in the game")]
    public async Task AVerdictChangesNothingInTheGame()
    {
        var flow = await OpeningWithMarksAsync(new RateEngine(Even, Replies));
        Assert.True(flow.TryPlayerMove(Sq("c2c3"), out _));
        await flow.PlayEngineMoveAsync();

        var fen = flow.Session.Game.Fen;
        var moves = flow.Session.Game.Moves.Count;
        var level = flow.Level;
        var result = flow.Result;

        Assert.True(await flow.GradeAsync());

        Assert.Equal(fen, flow.Session.Game.Fen);
        Assert.Equal(moves, flow.Session.Game.Moves.Count);
        Assert.Equal(level, flow.Level);
        Assert.Equal(result, flow.Result);
        Assert.True(flow.Marks);
    }

    [Fact(DisplayName = "A verdict never holds up the next move")]
    public async Task AVerdictNeverHoldsUpTheNextMove()
    {
        var engine = new RateEngine(Even, Replies);
        var flow = await OpeningWithMarksAsync(engine);
        await PlayAsync(flow, "c2c3");

        var held = new TaskCompletionSource();
        engine.Hold = held;
        var grading = flow.GradeAsync();

        Assert.True(flow.TryPlayerMove(Sq("b1d2"), out _), "the board refused a move while a verdict was in flight");

        engine.Hold = null;
        held.SetResult();

        Assert.False(await grading);
        Assert.Null(flow.Verdict);
    }

    [Fact(DisplayName = "Taking the move back takes the verdict away")]
    public async Task TakingTheMoveBackTakesTheVerdictAway()
    {
        var flow = await OpeningWithMarksAsync(new RateEngine(Even, Replies));
        await PlayAsync(flow, "c2c3");
        Assert.NotNull(flow.Verdict);

        Assert.True(flow.UndoLastMove());

        Assert.Null(flow.Verdict);
    }

    [Fact(DisplayName = "The same move played again gets the same verdict")]
    public async Task TheSameMovePlayedAgainGetsTheSameVerdict()
    {
        var engine = new RateEngine(Even, Replies);
        var flow = await OpeningWithMarksAsync(engine);
        await PlayAsync(flow, "c2c3");
        var first = flow.Verdict;
        Assert.NotNull(first);
        var asked = engine.GraderCalls;

        Assert.True(flow.UndoLastMove());
        await PlayAsync(flow, "c2c3");

        Assert.Equal(first, flow.Verdict);

        // Both positions the replay needs were asked about the first time, so the second
        // answer costs one question, for the reply's position, and not three.
        Assert.Equal(asked + 1, engine.GraderCalls);
    }

    [Fact(DisplayName = "A verdict that arrives after the move is gone is discarded")]
    public async Task AVerdictThatArrivesAfterTheMoveIsGoneIsDiscarded()
    {
        var engine = new RateEngine(Even, Replies);
        var flow = await OpeningWithMarksAsync(engine);
        await PlayAsync(flow, "c2c3");

        var held = new TaskCompletionSource();
        engine.Hold = held;
        var grading = flow.GradeAsync();

        Assert.True(flow.UndoLastMove());

        engine.Hold = null;
        held.SetResult();

        Assert.False(await grading);
        Assert.Null(flow.Verdict);
    }

    [Fact(DisplayName = "Switching the verdicts off takes the verdict away")]
    public async Task SwitchingTheVerdictsOffTakesTheVerdictAway()
    {
        var flow = await OpeningWithMarksAsync(new RateEngine(Even, Replies));
        await PlayAsync(flow, "c2c3");
        Assert.NotNull(flow.Verdict);

        flow.ToggleMarks();

        Assert.False(flow.Marks);
        Assert.Null(flow.Verdict);
    }

    [Fact(DisplayName = "Switching the verdicts on leaves earlier moves unmarked")]
    public async Task SwitchingTheVerdictsOnLeavesEarlierMovesUnmarked()
    {
        var flow = new GameFlow(new RateEngine(Even, Replies), Level.Strongest);
        foreach (var uci in Opening)
        {
            Assert.True(flow.TryPlayerMove(Sq(uci), out _), uci);
            await flow.PlayEngineMoveAsync();
        }

        Assert.Null(flow.Verdict);

        flow.ToggleMarks();

        Assert.Null(flow.Verdict);

        await PlayAsync(flow, "c2c3");

        Assert.NotNull(flow.Verdict);
    }
}

/// <summary>
/// An engine whose opponent plays a script and whose judging answers from a function, so a
/// test can say what a position is worth without playing chess to prove it. <see
/// cref="Hold"/> keeps an answer in flight while the test moves the board underneath it.
/// </summary>
internal sealed class RateEngine : IEngine
{
    private readonly Func<string, EngineAnswer?> _rate;
    private readonly Queue<string> _replies;

    public RateEngine(Func<string, EngineAnswer?> rate, params string[] replies)
    {
        _rate = rate;
        _replies = new Queue<string>(replies);
    }

    public int GraderCalls { get; private set; }

    public List<Level> GraderLevels { get; } = [];

    public TaskCompletionSource? Hold { get; set; }

    public async Task<EngineAnswer?> SearchAsync(string fen, Level level, CancellationToken cancellationToken = default)
    {
        if (level != Level.Grader)
        {
            var move = _replies.Count > 0 && Move.TryParseUci(_replies.Dequeue(), out var parsed)
                ? parsed
                : (Move?)null;
            return new EngineAnswer(null, null, move);
        }

        GraderCalls++;
        GraderLevels.Add(level);

        if (Hold is { } held)
        {
            await held.Task.ConfigureAwait(false);
        }

        return _rate(fen);
    }
}