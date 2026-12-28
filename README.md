# BlzChess

Chess for casual players, in one browser tab. Open it, install it, play. No
account, no server, nothing stored where anyone else can see it. Solve a puzzle
when one idea is what you want instead of a whole game.

It is a Blazor WebAssembly PWA. The rules live in C#, the opponent is Stockfish
compiled to WebAssembly and running in the same tab, and the site is static files
on GitHub Pages. The published app is at
[ypyl.github.io/blz-chess](https://ypyl.github.io/blz-chess/).

## What it is not

Not a chess platform. No ratings, no tournaments, no online play, no accounts, no
analysis library, and no score kept. The puzzles are a set the app carries, and a
finished level asks the app's own address for the next one, not a subscription to
someone else's service. If you want chess.com or lichess, use those.

## How a game goes

Pick an opponent, from "First game" to "Expert", and play. You are
White. Click a piece, click its destination, and the computer answers. The board
shows the file letters a to h along the bottom and the rank numbers 1 to 8 along
the left, the same in every language. The game says when it is over: checkmate,
stalemate, repetition, the fifty-move rule, or insufficient material. "New game"
starts a fresh game against the same opponent.

The weakest level plays mostly random legal moves and helps: it opens with a suggested
move on and offers your move back when it takes a piece. The strongest plays Stockfish's
choice at depth 16. A refresh loses the game, because it is not stored anywhere. The
level you picked, the language you chose, and the puzzles you have solved are the only things
the page keeps, in your own browser. The page is in English, Russian, or Polish: a first visit
opens in your browser's Russian or Polish, English otherwise, and the list in the header keeps
the choice for the next visit.

## How a puzzle goes

Press the puzzle piece at the end of the header. The board shows a position with the other
side's move already played; find the move the puzzle is about. A move that is not it is
taken back and the line under the board asks you to look again. Solve it and the page names the
idea and explains in a sentence why it works. The level list chooses how hard the puzzles are,
from "First game" to "Expert". A puzzle you have solved is not offered again until you have
solved its whole level.

Each level holds five sets of three hundred puzzles. The first one the app carries, so it works
with no connection. When you have solved it, the next puzzle asks the address the app came from
for the next set: it is a plain file on the same site, it says nothing about you, and it is only
asked for at that moment. Offline, the page says another set needs a connection and the puzzles
you have keep working. When a level has no sets left, the page says so.

## Status

Playable against Stockfish at six levels. See [`CHANGELOG.md`](CHANGELOG.md) for
what it does today.

## Run it

Needs the .NET 11 SDK. The pinned version is in `global.json`.

```bash
dotnet run --project src/BlzChess.Web
```

The first run may print a URL such as `https://localhost:7231/`. Locally the app
serves at the server root. The published site sits under `/blz-chess/`, and the
deploy workflow rewrites the shell's base path for it, so nothing about the
sub-path leaks into the local loop.

For trimming at publish time, install the workload once:

```bash
dotnet workload install wasm-tools
```

## Build and test

The .NET commands need the .NET 11 SDK; the Node tests need Node 22.20 or newer.

```bash
dotnet restore --locked-mode
dotnet format --verify-no-changes --no-restore
dotnet build --no-restore -warnaserror
dotnet test --no-build
node --test tests/web/*.test.mjs
```

## Layout

```
src/BlzChess.Core/          chess rules, levels, and the game session. No browser.
src/BlzChess.Web/           Blazor WebAssembly standalone app (PWA)
src/BlzChess.Web/wwwroot/engine   vendored Stockfish wasm and its UCI shim
src/BlzChess.Web/wwwroot/pieces   the Cburnett piece set
tests/BlzChess.Core.Tests/  xUnit tests, perft included
tests/web/                  Node tests for the page and puzzle sets
scripts/build-puzzles.mjs   builds the carried and published puzzle sets
.github/workflows/          ci.yml checks a snapshot; deploy.yml publishes master
```

## Credits

The chess engine is [Stockfish](https://stockfishchess.org) compiled to WebAssembly
by [stockfish.js](https://github.com/nmrugg/stockfish.js), vendored unmodified at
`src/BlzChess.Web/wwwroot/engine` (build 19, lite network, single-threaded).

The pieces are the Cburnett set from [Lichess](https://github.com/lichess-org/lila)
(`wwwroot/pieces`), by Colin M.L. Burnett, CC BY-SA 3.0.

The puzzles come from the [Lichess puzzle
database](https://database.lichess.org/#puzzles), CC0 1.0. The app carries a slice of it,
1,800 puzzles, committed at `src/BlzChess.Web/Data/puzzles.csv` with its provenance beside it, and
serves four further sets per level from `src/BlzChess.Web/wwwroot/puzzles`, which a player asks for
only after finishing a level.

## Licence

GPLv3, because Stockfish ships inside the app and its licence travels with the
wasm. See [`LICENSE`](LICENSE).
