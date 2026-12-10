# Architecture Decision Records

Durable decisions, numbered in order. MADR style: Status, Date, Context,
Decision, Consequences, Alternatives.

Read this index before proposing a change. If a change touches a decision here,
link it from the proposal. If it changes the decision, write a new ADR and mark
the old one Superseded.

| ADR | Title | Status |
|---|---|---|
| [0001](0001-blazor-wasm-on-github-pages.md) | Blazor WebAssembly and Stockfish, statically hosted on GitHub Pages | Accepted |
| [0002](0002-help-by-taking-back.md) | Help by giving the move back, not by playing worse | Accepted |
| [0003](0003-openspec-skills-are-the-clis.md) | The OpenSpec skills are the CLI's, and nothing pins its version | Accepted |
| [0004](0004-puzzles-are-a-second-thing.md) | Puzzles are a second thing this app does | Accepted, superseded in part by 0006 |
| [0005](0005-remember-solved-puzzles.md) | The browser remembers which puzzles were solved | Accepted |
| [0006](0006-bring-in-another-set-while-online.md) | A finished level brings in another set while online | Accepted |
| [0007](0007-dotnet-11.md) | The app moves from .NET 10 to .NET 11 | Accepted |

## Adding a decision

1. Copy `0000-template.md` to the next free number and a kebab-case slug, for
   example `0001-use-postgres.md`.
2. Fill every section. Keep it under a page.
3. Add a row to the table above.
4. Link it from the change that introduced it, and from `AGENTS.md` when it
   changes how agents work.

An accepted ADR is never edited to say something else. A new ADR supersedes it
and both link to each other.
