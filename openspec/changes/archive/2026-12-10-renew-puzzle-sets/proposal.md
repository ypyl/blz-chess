# Proposal

L2. Observable behavior changes: a finished level can now bring in another set of puzzles, so the
level stops being a dead end. Undo is not free: the app starts making a request it promised never
to make, so the promise in the durable spec has to be reworded and ADR 0004 is superseded in part
by `adr/0006-bring-in-another-set-while-online.md`. A machine can prove it: the rules that decide
which set comes next and what the request asks for are pure and testable in `BlzChess.Core`, and
the build script that writes the extra sets is covered by `scripts/puzzles.test.mjs`. Nothing
outside this change consumes it: no schema, no API, no published contract.

## Why

Every level holds 300 puzzles and says when they are done. After that the level has nothing new,
ever. A player who likes the app reaches the end of a level in weeks, and the only answer the page
has is "every puzzle at this level is solved", which is the end of the puzzles for that player.

The app is static and carries one slice. Shipping every set to everyone costs every visitor about
1.8 MB of puzzles on the first visit, including the ones who solve twelve and leave. The player who
reaches the end is the one who needs the next set, and by then the page is almost always online.

## What Changes

- The shipped 300 puzzles per level stay as they are: embedded, offline, the first set.
- Further sets ship beside the app as plain files on the same address, four per level or fewer where
  the dataset does not fill a whole set, written by the same build script from the same dataset with
  the same rules.
- When every puzzle a level has brought has been solved and the player asks for another, the page
  brings in that level's next set and shows a puzzle from it.
- The request goes only to the address the page was loaded from, asks for one file, and carries
  nothing about the player. It is made only in that situation and never on a game or on a level
  that still has an unsolved puzzle.
- Offline, the level says another set needs a connection and keeps working with the puzzles it has.
- A set that has been brought in is not kept between visits. The level asks again the next time it
  is finished.
- The privacy requirement in the game spec is reworded: the app may ask its own address for a
  puzzle set, and it sends nothing about the player.
- ADR 0004's sentence that the app never asks the network for a puzzle is superseded by
  `adr/0006-bring-in-another-set-while-online.md`. Nothing else in 0004 changes.

## Capabilities

### New Capabilities

None. A new capability would be a name for the work rather than for a behavior: a level bringing
in another set belongs to the level, which the `puzzles` capability already owns.

### Modified Capabilities

- `puzzles`: a level that has brought every puzzle can bring in another set; the rule that a solved
  puzzle is not offered again now counts the puzzles brought in.
- `game`: "Nothing leaves the browser" gains the one request the app may make, to its own address,
  and keeps the rule that only the level and the solved puzzle ids are kept between visits.

## Impact

- `adr/0006-bring-in-another-set-while-online.md` (new), ADR 0004 and its row in `adr/README.md`.
- `src/BlzChess.Core`: the set rules and the page's ability to hold a brought-in set. No new
  dependency; `HttpClient` is part of the runtime the app already ships.
- `src/BlzChess.Web`: the fetch, the request path built from the page's own base address, the
  status line while a set is on its way, and the button a finished level offers.
- `src/BlzChess.Web/Data/puzzles.csv` stays byte for byte as it is; `src/BlzChess.Web/wwwroot/puzzles/`
  gains the extra sets and their provenance in the data README.
- `scripts/build-puzzles.mjs` gains a set count and writes the extra files; the dataset itself has
  to be downloaded into `.tmp/` to run it.
- `tests/BlzChess.Core.Tests`: tests for every new scenario, and the shipped extra sets held to the
  same rules as the embedded slice.
- `README.md`, `CHANGELOG.md`, `REPO-FACTS.md` (the sets are published, so the deploy now serves
  them), `ARCHITECTURE.md` (a runtime read of the app's own host is a new edge).

## Contract

None that another change could break: no schema, no API, no permission model. The one contract
this change moves is internal to the app, the file naming the built sets use, and the build script
and the app's rules are held together by a test rather than by a document.

## Approval

- Gate: L2 ADR
- Approved by: Yauhen Pyl
- Approved at: 2026-12-10
- Artifact: adr/0006-bring-in-another-set-while-online.md sha256:6773381be0e25dc9ae7f171fb8cf253062f58cf321461a1bef98357309871e2f
- Artifact: openspec/changes/renew-puzzle-sets/proposal.md sha256:74ab14a7d5710030a5122baeba39554d741a7fef4668df1705a79714d2360bcb
- Words: "(none)"

## Approval

- Gate: L2 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-12-10
- Artifact: openspec/changes/renew-puzzle-sets/specs/game/spec.md sha256:44c5f9a1f3eddce9e0d0447ef32eb986232534126b18b6618ba32fb3c9d83502
- Artifact: openspec/changes/renew-puzzle-sets/specs/puzzles/spec.md sha256:9b3bd8fe020ebf6507933ea9434b06a1635519dcb1d0b7bef11fa99804d4a3b7
- Artifact: openspec/changes/renew-puzzle-sets/proposal.md sha256:74ab14a7d5710030a5122baeba39554d741a7fef4668df1705a79714d2360bcb
- Words: "(none)"
