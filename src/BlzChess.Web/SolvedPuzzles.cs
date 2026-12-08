using Microsoft.JSInterop;

namespace BlzChess.Web;

/// <summary>
/// The puzzles this browser has solved, read once when the puzzle board is first opened and
/// added to as they are solved. It is the second thing the app keeps between visits, after the
/// level, and it holds nothing else: the ids are public puzzle ids, they are sent nowhere, and a
/// browser that refuses storage loses the marks and keeps the puzzles.
/// </summary>
public sealed class SolvedPuzzles
{
    private readonly IJSRuntime _js;
    private readonly HashSet<string> _ids = new(StringComparer.Ordinal);

    public SolvedPuzzles(IJSRuntime js) => _js = js;

    /// <summary>The ids the browser holds. Read-only on purpose: adding is what the storage can say yes or no to.</summary>
    public IReadOnlyCollection<string> Ids => _ids;

    public bool Contains(string id) => _ids.Contains(id);

    /// <summary>
    /// Asks the browser what has been solved. Called the first time the puzzle board is opened,
    /// not before: a visit that only plays chess never touches this key.
    /// </summary>
    public async Task LoadAsync()
    {
        try
        {
            foreach (var id in await _js.InvokeAsync<string[]>("blzPrefs.solved"))
            {
                if (!string.IsNullOrEmpty(id))
                {
                    _ids.Add(id);
                }
            }
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
            // A browser that will not answer reads as nothing solved, which costs a mark.
            // Anything else is a bug and belongs in the console.
        }
    }

    /// <summary>
    /// Keeps a solved puzzle's id for the next visit. The mark is already true in this visit
    /// whether or not the write happens, which is why a refusal is not a reason to fail the
    /// solve that made it.
    /// </summary>
    public async Task RememberAsync(string id)
    {
        if (!_ids.Add(id))
        {
            return;
        }

        try
        {
            await _js.InvokeVoidAsync("blzPrefs.addSolved", id);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
            // The puzzle stays solved in this visit; the browser just will not remember it.
        }
    }
}