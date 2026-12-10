using System.Text.Json;

using BlzChess.Core;

using Microsoft.JSInterop;

namespace BlzChess.Web.Engine;

/// <summary>
/// Stockfish, reached through <c>wwwroot/engine/engine.js</c>. The module is
/// imported on first use, after the board is already interactive, and the wasm it
/// starts lives in the same folder.
/// </summary>
public sealed class StockfishEngine : IEngine, IAsyncDisposable
{
    /// <summary>The vendored build, and the hash of the file that build loads.</summary>
    public const string AssetPath = "engine/stockfish-19-lite-single.wasm";

    public const string AssetSha256 = "ee4f115bdb2d32cadf96cada104a05b5ec257d7ad6f57582190b49bc71f096de";

    private readonly IJSRuntime _js;
    private IJSObjectReference? _module;

    public StockfishEngine(IJSRuntime js)
    {
        _js = js ?? throw new ArgumentNullException(nameof(js));
    }

    public async Task<EngineAnswer?> SearchAsync(string fen, Level level, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(level);
        if (string.IsNullOrWhiteSpace(fen))
        {
            return null;
        }

        var module = await ModuleAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var answer = await module
                .InvokeAsync<JsonElement?>("search", cancellationToken, fen, level.SkillLevel, level.Depth, level.MoveTimeMs)
                .ConfigureAwait(false);

            return ToAnswer(answer);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
            // An engine that cannot answer is an engine with no answer, which this interface
            // already has a word for: the caller plays a legal move and the game goes on.
            return null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is null)
        {
            return;
        }

        var module = _module;
        _module = null;
        try
        {
            await module.InvokeVoidAsync("quit").ConfigureAwait(false);
            await module.DisposeAsync().ConfigureAwait(false);
        }
        catch (JSDisconnectedException)
        {
            // The tab navigated away; there is nothing left to clean up.
        }
    }

    /// <summary>
    /// The module answers with the move it chose and the last score it saw, either of which
    /// may be absent. Nothing outside this method sees the shape.
    /// </summary>
    private static EngineAnswer? ToAnswer(JsonElement? answer)
    {
        if (answer is not { ValueKind: JsonValueKind.Object } json)
        {
            return null;
        }

        var move = Text(json, "best");
        return new EngineAnswer(
            Number(json, "cp"),
            Number(json, "mate"),
            move is not null && Move.TryParseUci(move, out var parsed) ? parsed : null);
    }

    private static int? Number(JsonElement json, string name) =>
        json.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetInt32()
            : null;

    private static string? Text(JsonElement json, string name) =>
        json.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private async Task<IJSObjectReference> ModuleAsync(CancellationToken cancellationToken)
    {
        if (_module is not null)
        {
            return _module;
        }

        try
        {
            _module = await _js.InvokeAsync<IJSObjectReference>("import", cancellationToken, "./engine/engine.js")
                .ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
            // The engine is part of the app, so a browser that will not load it cannot be played
            // against. Saying that is better than starting a game with half an opponent.
            throw new InvalidOperationException("The engine could not be loaded.", ex);
        }

        return _module;
    }
}