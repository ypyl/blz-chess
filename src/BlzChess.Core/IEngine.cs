namespace BlzChess.Core;

/// <summary>
/// The computer's side. One method, so the rules and the session can be tested without a
/// browser or a wasm binary: the real implementation talks to Stockfish over UCI, and a
/// test uses a fake that answers what the test needs.
/// </summary>
public interface IEngine
{
    /// <summary>
    /// The engine's answer for <paramref name="fen"/> at the given level: how it rates the
    /// position and the move it would play, or null when it could not answer. The caller
    /// falls back to any legal move. One call, not two, because the score arrives with the
    /// move whether or not the caller asked for it.
    /// </summary>
    Task<EngineAnswer?> SearchAsync(string fen, Level level, CancellationToken cancellationToken = default);
}