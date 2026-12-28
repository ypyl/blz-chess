using BlzChess.Core;

using Microsoft.JSInterop;

namespace BlzChess.Web;

/// <summary>
/// The language the page is shown in: the player's choice when there is one, the browser's
/// Russian or Polish on a first visit, and English for every other browser. Read before the
/// page exists, like the level, so the first render is already in the right language.
/// </summary>
public sealed class LanguagePreference
{
    private readonly IJSRuntime _js;

    public LanguagePreference(IJSRuntime js) => _js = js;

    /// <summary>The language in play. English until the browser has answered.</summary>
    public Language Current { get; private set; } = Language.English;

    /// <summary>
    /// Raised when the language in play changes. The page re-renders by itself after the event
    /// that changed it; the layout is a separate render tree and needs to be told, because the
    /// build's name in the corner says "unversioned" in the language in play.
    /// </summary>
    public event Action? Changed;

    /// <summary>
    /// Asks the browser what the player chose, and what language it speaks when the player has
    /// not chosen. Called once, before anything renders: a page that switched language after its
    /// first paint would show one language and then another.
    /// </summary>
    public async Task LoadAsync()
    {
        try
        {
            var stored = Languages.FromCode(await _js.InvokeAsync<string?>("blzPrefs.language"));
            Current = stored ?? Languages.FromBrowser(await _js.InvokeAsync<string?>("blzPrefs.browserLanguage"));
            Changed?.Invoke();
            await _js.InvokeVoidAsync("blzPrefs.setDocumentLanguage", Current.Code());
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
            // A shim that did not arrive leaves the page in English, which is the language it
            // has always opened in, and the game still starts.
        }
    }

    /// <summary>
    /// Puts the language in play and keeps it for the next visit. The choice applies to this
    /// visit even when the browser refuses the write, which is what a broken storage can offer.
    /// </summary>
    public async Task RememberAsync(Language language)
    {
        Current = language;
        Changed?.Invoke();
        try
        {
            await _js.InvokeVoidAsync("blzPrefs.setLanguage", language.Code());
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
            // The language applies to the visit; the browser just will not remember it.
        }
    }
}