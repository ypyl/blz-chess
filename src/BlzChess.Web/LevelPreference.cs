using BlzChess.Core;

using Microsoft.JSInterop;

namespace BlzChess.Web;

/// <summary>
/// The level the game opens at: the one the player last chose, read from the browser before
/// the page exists. The game itself is never kept, so a reload still starts a fresh game at
/// the level the player left behind.
/// </summary>
public sealed class LevelPreference
{
    private readonly IJSRuntime _js;

    public LevelPreference(IJSRuntime js) => _js = js;

    /// <summary>The level to open at. The weakest until the browser has answered.</summary>
    public Level Opening { get; private set; } = Level.Weakest;

    /// <summary>
    /// Asks the browser what the player chose. Called once, before anything renders, because
    /// the page's first render is the only render of the opening position: asking later puts
    /// a board at the wrong opponent on the screen for a frame, and asking during
    /// initialization draws a component with no game in it.
    /// </summary>
    public async Task LoadAsync()
    {
        try
        {
            Opening = Level.FromStored(await _js.InvokeAsync<string?>("blzPrefs.level"));
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
            // A storage script that did not arrive, or a runtime that will not take a call
            // this early, reads like a player who never chose: the weakest level. Anything
            // else is a bug and belongs in the console, not behind a silent fallback.
        }
    }

    /// <summary>
    /// Keeps the level for the next visit. A write that does not happen leaves the choice in
    /// play and nothing else, which is not a reason to fail the click that made it.
    /// </summary>
    public async Task RememberAsync(Level level)
    {
        try
        {
            await _js.InvokeVoidAsync("blzPrefs.setLevel", level.Index);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
            // The preference applies to this visit, which is what a broken bridge can offer.
        }
    }
}