using BlzChess.Core;
using BlzChess.Web;
using BlzChess.Web.Engine;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// One engine for the tab: the worker survives a new game, so switching levels does
// not download the wasm again.
builder.Services.AddSingleton<IEngine, StockfishEngine>();
builder.Services.AddSingleton<LevelPreference>();
builder.Services.AddSingleton<LanguagePreference>();
builder.Services.AddSingleton<SolvedPuzzles>();

// The page asks this address for the puzzle sets a release published beyond the one it
// carries, and for nothing else. The base is the shell's own, so the request follows the app
// to any host and any sub-path without a constant in the source.
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

var host = builder.Build();

// The level and the language are read before the page exists, so the first render of the board
// is already at the opponent and in the language the player chose. Waiting for them during the
// page's own initialization would draw the component once without a game, which is an error, not
// a placeholder.
await host.Services.GetRequiredService<LevelPreference>().LoadAsync();
await host.Services.GetRequiredService<LanguagePreference>().LoadAsync();

await host.RunAsync();