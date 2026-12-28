namespace BlzChess.Core;

/// <summary>What the page is showing.</summary>
public enum GameStage
{
    Playing,
    Finished,
}

/// <summary>
/// The page's state machine, kept out of the component so it can be tested: choose a
/// level, play, finish, and a new game asks for a level again.
/// </summary>
public sealed class GameFlow
{
    private readonly IEngine _engine;
    private readonly Func<int> _seed;

    public GameFlow(IEngine engine, Func<int>? seedFactory = null)
        : this(engine, Level.Weakest, seedFactory)
    {
    }

    public GameFlow(IEngine engine, Level openingLevel, Func<int>? seedFactory = null)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        _seed = seedFactory ?? (() => Environment.TickCount);
        Start(openingLevel);

        // The switch is the player's from the moment the page opens. A restart or a new
        // game leaves it where the player put it, so it is set here and not in Start.
        Hints = openingLevel.HintsOnLoad;
    }

    private int _suggestionToken;

    /// <summary>
    /// The engine's answers, by position. A position's worth belongs to the position, not
    /// to the move that reached it, so a take-back, a restart, and a switch flipped off and
    /// on again all reuse what is already here. The task is kept rather than the answer, so
    /// a question that is still being answered is awaited instead of asked twice.
    /// </summary>
    private readonly Dictionary<string, Task<EngineAnswer?>> _scores = [];

    // The player's last move, with the two positions a verdict needs and the facts that
    // decide whether there is a verdict worth giving.
    private LastMove? _lastMove;
    private int _markToken;
    private int _markedPly;

    /// <summary>
    /// Enough positions for the longest game anyone plays, and a ceiling, because the
    /// dictionary lives as long as the page does.
    /// </summary>
    // shortcut: the cache forgets everything at the ceiling instead of evicting the oldest, revisit if a page ever plays enough games to reach it
    private const int ScoreCacheLimit = 400;

    public GameStage Stage { get; private set; } = GameStage.Playing;

    /// <summary>Whether the page shows a suggested move. Off until the player asks.</summary>
    public bool Hints { get; private set; }

    /// <summary>Whether the page marks how good each of the player's moves was. Off until asked.</summary>
    public bool Marks { get; private set; }

    /// <summary>
    /// The verdict on the move just played, or nothing. One at a time: the board has no
    /// move list, and a mark left behind on a square the game has moved past is a lie.
    /// </summary>
    public MoveVerdict? Verdict { get; private set; }

    /// <summary>
    /// The move the engine considers best for the player in the position on the board, or
    /// nothing while there is none to show. A suggestion is never played.
    /// </summary>
    public Move? Suggestion { get; private set; }

    /// <summary>
    /// The piece the computer took on its last move, when the page should offer the move
    /// back because of it. Nothing at a level that does not offer the move back, and
    /// nothing for a pawn: an offer after every exchange would mean nothing.
    /// </summary>
    public Piece? LostPiece { get; private set; }

    /// <summary>
    /// Why the player's last tap moved nothing, or nothing when it did. One at a time: a
    /// sentence about a board the game has moved past is a lie.
    /// </summary>
    public string? Refusal { get; private set; }

    public GameSession Session { get; private set; } = default!;

    public Level Level => Session.Level;

    public GameResult Result => Session.Result;

    public bool TryPlayerMove(Move move, out Move applied)
    {
        applied = default;
        if (Stage != GameStage.Playing)
        {
            return false;
        }

        // Read before the move is applied, because a verdict needs both positions and the
        // game keeps only the one it is standing on.
        var before = Session.Game.Fen;
        var legal = Session.Game.LegalMoves().Count;
        if (!Session.TryPlayerMove(move, out applied))
        {
            return false;
        }

        _lastMove = new LastMove(applied, before, Session.Game.Fen, legal, Session.Game.Moves.Count);
        _markToken++;
        Verdict = null;

        // The offer was about the exchange that the player has just answered, and the
        // sentence was about a tap the move has answered too.
        LostPiece = null;
        Refusal = null;

        // The suggestion was about the position before this move.
        DropSuggestion();
        UpdateStage();
        return true;
    }

    public async Task<Move?> PlayEngineMoveAsync(CancellationToken cancellationToken = default)
    {
        if (Stage != GameStage.Playing)
        {
            return null;
        }

        var captured = Session.Game.Captured.Count;
        var move = await Session.PlayEngineMoveAsync(cancellationToken).ConfigureAwait(false);
        UpdateStage();
        LostPiece = LostPieceAfter(captured);

        // The position the suggestion described is gone with the move; ask about the new
        // one so the arrow the player sees belongs to the board they are looking at.
        await SuggestAsync(cancellationToken).ConfigureAwait(false);
        return move;
    }

    /// <summary>
    /// Turns the suggested move on or off. On asks the engine; off takes the arrow away
    /// and cancels any answer still on its way.
    /// </summary>
    public async Task ToggleHintsAsync(CancellationToken cancellationToken = default)
    {
        Hints = !Hints;
        if (!Hints)
        {
            _suggestionToken++;
            Suggestion = null;
            return;
        }

        await SuggestAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Turns the marks on or off. On asks the engine to rate the position on the board, so
    /// the next move is judged the moment it is played; off takes the mark away and stops
    /// the questions. Never blocks: the answer is kept in the cache, not waited for.
    /// </summary>
    public void ToggleMarks()
    {
        Marks = !Marks;
        DropMark();

        if (Marks && Stage == GameStage.Playing && Session.Game.Position.SideToMove == Session.PlayerColor)
        {
            _ = AskAsync(Session.Game.Fen);
        }
    }

    /// <summary>
    /// Judges the player's last move, and returns true when the board has a new verdict to
    /// draw. Called after the computer has answered, so the marking search never delays
    /// the reply. Costs one engine question per half-move: the other one was asked while
    /// the player was thinking.
    /// </summary>
    public async Task<bool> GradeAsync(CancellationToken cancellationToken = default)
    {
        if (!Marks || _lastMove is not { } last || last.Ply == _markedPly)
        {
            return false;
        }

        if (!MoveGrader.WorthMarking(last.Ply, last.LegalCount))
        {
            return false;
        }

        var played = last.Played;

        // A move that mates is the best move there is, and no search can improve on it.
        if (Session.Result is { Kind: ResultKind.Checkmate } result && result.Winner == Session.PlayerColor)
        {
            _markedPly = last.Ply;
            Verdict = new MoveVerdict(played, MoveQuality.Best);
            return true;
        }

        var token = _markToken;
        var before = await AskAsync(last.BeforeFen, cancellationToken).ConfigureAwait(false);
        var after = await AskAsync(last.AfterFen, cancellationToken).ConfigureAwait(false);

        // The board can move while the engine is answering: a take-back, a new game, or a
        // second move. A mark for a position that is no longer there is worse than no mark.
        if (token != _markToken)
        {
            return false;
        }

        // Answered either way, so this move is never asked about twice, even when the
        // engine could not give a verdict.
        _markedPly = last.Ply;

        if (MoveGrader.Grade(before, after, played) is not { } quality)
        {
            return false;
        }

        Verdict = new MoveVerdict(played, quality);

        // The position the player is looking at now is the baseline for the next move, and
        // the player is thinking: ask it now rather than in the middle of their move. A
        // finished game has no next move, so there is nothing to get ready.
        if (Stage == GameStage.Playing)
        {
            _ = AskAsync(Session.Game.Fen);
        }

        return true;
    }

    /// <summary>
    /// Asks the engine for the best move in the position on the board and keeps the
    /// answer if it is still wanted when it arrives. Never blocks: the caller does not
    /// wait to let the player move.
    /// </summary>
    public async Task SuggestAsync(CancellationToken cancellationToken = default)
    {
        if (!Hints || Stage != GameStage.Playing || Session.IsEngineThinking)
        {
            Suggestion = null;
            return;
        }

        var position = Session.Game.Position;
        if (position.SideToMove != Session.PlayerColor)
        {
            Suggestion = null;
            return;
        }

        var token = ++_suggestionToken;
        var fen = Session.Game.Fen;
        var legal = Session.Game.LegalMoves().ToHashSet();
        var answer = await _engine.SearchAsync(fen, Level.Coach, cancellationToken).ConfigureAwait(false);

        // A slow answer can arrive after the player moved, took a move back, started a new
        // game, or switched hints off. An arrow for a position that is no longer on the
        // board is worse than no arrow, so the token decides.
        if (token != _suggestionToken || !Hints || Stage != GameStage.Playing)
        {
            return;
        }

        Suggestion = answer?.Best is { } move && legal.Contains(move) ? move : null;
    }

    /// <summary>
    /// Says why a tap moved no piece, and keeps the sentence until the game moves. The page
    /// asks on every tap, because the answer is also what clears the sentence before it.
    /// Returns nothing while the computer is thinking or the game is over: there is no
    /// refused tap to explain when it is not the player's turn.
    /// </summary>
    public string? ExplainTap(int selected, int square, Language language = Language.English)
    {
        Refusal = Stage == GameStage.Playing && !Session.IsEngineThinking
            ? MoveRefusal.Explain(Session.Game.Position, Session.PlayerColor, selected, square, language)
            : null;
        return Refusal;
    }

    /// <summary>
    /// Forgets the sentence about the last tap. Used when the page's words change under it:
    /// the sentence was written in the language the page had, and a page in another language
    /// must not keep it.
    /// </summary>
    public void ClearRefusal() => Refusal = null;

    /// <summary>
    /// Changes the opponent for its next move, only while a game is in progress. The
    /// game itself is untouched.
    /// </summary>
    public bool ChangeLevel(Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        Session.ChangeLevel(level);

        // A switch that marks moves cannot stay offered at a level that offers no marks,
        // and a mark left on the board with no switch to take it away is a mark the player
        // cannot get rid of. The hint switch is left alone: it is the player's, and the
        // level says nothing about it once the game has started.
        if (!level.OffersMarks && Marks)
        {
            Marks = false;
            DropMark();
        }

        return true;
    }

    /// <summary>
    /// Takes back the player's last move and the computer's answer, only while a game
    /// is running. A finished game stays finished.
    /// </summary>
    public bool UndoLastMove()
    {
        if (Stage != GameStage.Playing || !Session.UndoPlayerTurn())
        {
            return false;
        }

        DropSuggestion();
        DropMark();
        LostPiece = null;
        Refusal = null;
        return true;
    }

    /// <summary>
    /// Starts the same level again with a fresh board, and records nothing: the game
    /// that was in progress is gone, with no result and no winner. Refused unless a
    /// game is running, because there is nothing to restart otherwise.
    /// </summary>
    public bool Restart()
    {
        if (Stage != GameStage.Playing)
        {
            return false;
        }

        DropSuggestion();
        DropMark();
        Start(Level);
        return true;
    }

    /// <summary>
    /// Starts a fresh game at the level shown. This is the way out of a finished game,
    /// because a page that always holds a game has nothing else to go back to.
    /// </summary>
    public void NewGame()
    {
        DropSuggestion();
        DropMark();
        Start(Level);
    }

    /// <summary>
    /// Forgets the suggestion without asking for a new one. Used where the position moved
    /// without a move being made: a take-back, a restart, a new game.
    /// </summary>
    private void DropSuggestion()
    {
        _suggestionToken++;
        Suggestion = null;
    }

    /// <summary>
    /// Forgets the verdict without asking for a new one. Used where the board moved without
    /// a move being played, and where the switch went off.
    /// </summary>
    private void DropMark()
    {
        _markToken++;
        _markedPly = 0;
        _lastMove = null;
        Verdict = null;
    }

    /// <summary>
    /// The engine's answer for one position, asked once. A failed question is forgotten so
    /// the next move asks again instead of re-raising the same failure all game.
    /// </summary>
    private Task<EngineAnswer?> AskAsync(string fen, CancellationToken cancellationToken = default)
    {
        if (_scores.TryGetValue(fen, out var known))
        {
            return known;
        }

        if (_scores.Count >= ScoreCacheLimit)
        {
            _scores.Clear();
        }

        var answer = FetchAsync(fen, cancellationToken);
        _scores[fen] = answer;
        return answer;
    }

    private async Task<EngineAnswer?> FetchAsync(string fen, CancellationToken cancellationToken)
    {
        try
        {
            return await _engine.SearchAsync(fen, Level.Grader, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception)
        {
            _scores.Remove(fen);
            return null;
        }
    }

    private void Start(Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        Session = new GameSession(level, _engine, _seed());
        Stage = GameStage.Playing;
        LostPiece = null;
        Refusal = null;
        DropSuggestion();
    }

    /// <summary>
    /// The piece to offer back after the computer's move, or nothing. Read from what the
    /// game recorded taking, so the offer and the shelf cannot disagree, and never from a
    /// search, so it cannot arrive late.
    /// </summary>
    private Piece? LostPieceAfter(int capturedBefore)
    {
        if (!Level.OffersTakeBack
            || Stage != GameStage.Playing
            || Session.Game.Captured.Count == capturedBefore)
        {
            return null;
        }

        var lost = Session.Game.Captured[^1].Piece;
        return Material.ValueOf(lost.Type) > Material.ValueOf(PieceType.Pawn) ? lost : null;
    }

    private void UpdateStage()
    {
        if (Session.Result.IsOver)
        {
            Stage = GameStage.Finished;
        }
    }

    /// <summary>
    /// The player's last move with everything a verdict needs: the position it was played
    /// in, the position it produced, how many moves the rules offered, and which half-move
    /// of the game it was.
    /// </summary>
    private readonly record struct LastMove(Move Played, string BeforeFen, string AfterFen, int LegalCount, int Ply);
}