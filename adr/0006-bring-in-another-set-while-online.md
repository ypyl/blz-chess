# 0006. A finished level brings in another set while online

- Status: Accepted
- Date: 2026-12-10

## Context

ADR 0004 settled that the app carries one fixed slice of the Lichess set and never asks the
network for a puzzle, because the app works offline and sends nothing anywhere. ADR 0005 then
made a finished level a dead end: the page says so, and the level keeps offering its own solved
puzzles.

That dead end is near, not distant. Each of the six levels holds 300 puzzles. A player who likes
the app empties a level in weeks, and after that the level has nothing new, ever.

The app is static. GitHub Pages serves it, there is no server, and nothing can be generated at
play time, so more puzzles exist only as files. The choice is whether every visitor pays for them
on the first visit or only the player who reaches the end pays.

Three numbers shape it. A 300-puzzle set is 38 KB. The app already installs megabytes of
WebAssembly. And a puzzle file is public data: it says nothing about who asked for it.

## Decision

We will keep the 300 puzzles per level the app carries as the first set, embedded and offline
exactly as today, and publish further sets beside the app as plain files on the same address.
When a player has solved every puzzle a level has brought and asks for another, the page fetches
that level's next set.

The request goes only to the address the page was loaded from, asks for one file, carries nothing
about the player, and is made only in that one situation. Nothing goes out on a visit, on a game,
or on a level that still has a puzzle the player has not solved.

A set that has been brought in stays for the visit and is not kept between visits. Offline, the
app plays what it carries, the page says that another set needs a connection, and the puzzles
already in hand keep working.

This supersedes the sentence in ADR 0004 that said the app never asks the network for a puzzle.
The rest of 0004 stands: puzzles are a mode beside the game, the level list chooses the band, the
slice is vendored and pinned, and nothing is fetched from anyone else's host.

## Consequences

A level is no longer a dead end. It has as many sets as the release published, which is decided
when the dump is built, not by a player.

The offline promise narrows, and the narrowing is visible. Everything the app carries still works
with no connection. A set brought in is online-only, because keeping it would be a third thing
stored between visits, and keeping fetched packs costs a cache policy for content that moves with
every release.

Publishing more sets stays a release, not a routine. The app has no server and no scheduled job,
so a newer dump means a rebuild and a deploy, and the puzzles in the extra sets can change between
releases.

The slice is now a first set, not the whole library. A rebuilt slice that reorders a band moves
which puzzles are in set 1, so a returning player can meet a puzzle marked solved in a set they
never opened. The rule that a solved puzzle is not offered again still holds, because it is
applied to the ids, not to a set.

The privacy promise is unchanged in substance: the app asks the address that served it, for a
file, the same way it asks for its own stylesheet.

## Alternatives

- **Embed every set:** offline for everything and no new mechanism, but every visitor downloads
  1.8 MB of puzzles on the first visit, including the ones who solve twelve and leave.
- **Fetch from Lichess directly:** a third party learns the visitor's address, and the feature
  breaks whenever that host is unreachable.
- **Keep a set counter in the browser:** one request per renewal instead of a short walk back over
  sets already finished, at the price of a third stored thing and the promise that only two are
  kept.
- **Say a level is finished and nothing more:** today's behavior. Honest, and it ends the product
  for the player who reaches it.
