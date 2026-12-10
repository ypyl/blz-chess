# Design

The decision is `adr/0006-bring-in-another-set-while-online.md`. This file is the approach for this
change only: where the sets come from, how the app decides which one is next, and what the page
does while one is on its way.

## The shape

```
        build time                        run time
  +----------------------+          +-------------------------+
  | lichess dump 311 MB  |          | page loads: set 1 only  |
  |         |            |          |   (embedded, offline)   |
  |         v            |          |            |            |
  | build-puzzles.mjs    |          |  level finished? no --> keep solving
  |    |        |        |          |            | yes        |
  |    v        v        |          |            v            |
  | puzzles  wwwroot/    |          |  ask own origin for set 2 |
  | .csv     puzzles/*.csv|         |    |         |          |
  | (set 1)  (sets 2..5) |          |  404       200        no answer
  |  |          |        |          |    |         |          |
  |  v          v        |          |  no more   bring in    "needs a
  | embedded  deployed   |          |  sets      and play     connection"
  +----------------------+          +-------------------------+
```

Set 1 is the file the app carries today, byte for byte. Sets 2 and up are files beside it on the
same host. Nothing else changes about the app's hosting.

## File naming and sizes

A set is 300 puzzles, the size `PuzzleBands` already fills and the slice test already asserts.

```
wwwroot/puzzles/<band>-set<NN>.csv      NN from 02, band slug from the level's name
wwwroot/puzzles/casual-set02.csv
```

The slug is the level's name lowercased with spaces to dashes: `first-game`, `learner`, `beginner`,
`casual`, `club`, `expert`. The slugs live in the rules, beside `PuzzleBands`, so the page and the
build script read one table. The build script already carries the six bands and a comment saying it
must match the rules; a test compares the two, and it will now compare the slugs as well.

Five sets per level, that is 1,500 puzzles and about 190 KB for a level, or 0.9 MB in the deployed
site for all six. Nothing is downloaded on the first visit, because `.csv` is not in the service
worker's precache list and the packs are not touched until a level is finished.

## Which set comes next

The page keeps nothing about sets, per the decision. The solved ids it already keeps are enough,
because a set is a fixed list of ids and "have I solved this set" is a question about that list.

The rules gain a scan, and the page supplies the only part that is I/O:

```
desk.RenewAsync(load)                      // load: (level, set) -> (book, reached)
  for set = setsInHand + 1 .. MostSets
      (book, reached) = await load(band, set)
      if !reached          -> Unreachable   // the address did not answer
      if book is null      -> NothingMore   // the address answered 404
      add the set to the band's pool, setsInHand = set
      if the pool now holds an unsolved puzzle -> Brought
  NothingMore
```

A set that is entirely solved is added to the pool and the scan carries on. That is why a player
who has finished sets 1, 2 and 3 gets set 4 on the first press of the next visit, at the price of
one request per finished set. The pool prefers unsolved puzzles, so the added ones are inert.

`MostSets` is a bound so a wrong answer from the host cannot loop forever. It is 16, well past the
five a release publishes.

The band's pool is: the embedded book's puzzles in that band, plus every set brought in during this
visit. `Next()` picks from that pool with the rule it already has.

## The request

One `GET`, relative, built against the page's base address:

```csharp
new Uri(new Uri(NavigationManager.BaseUri), PuzzleSets.PathOf(level, set))
```

`BaseUri` is the `<base href>` the deploy rewrites to `/blz-chess/`, so the request follows the app
to any host and any sub-path with no constant in the source. It has no query string, no header, and
no body: the only thing it carries is the name of a public file.

`HttpClient` is registered in `Program.cs` against `HostEnvironment.BaseAddress`. It is part of
`System.Net.Http`, already in the runtime the app ships, so it adds no dependency.

A response is read three ways:

| Answer | Meaning | What the page says |
|---|---|---|
| 2xx with rows | a set arrived | the puzzle from it is on the board |
| 404 or 410 | the host has no such set | every puzzle at this level is solved |
| anything else, or no answer | the host could not help | another set needs a connection |

Rows go through `PuzzleBook.FromCsv`, so a malformed pack loses the rows it cannot read and keeps
the rest, exactly as the embedded slice does. A pack that parses to nothing is treated as a set
that arrived with nothing in it: the scan moves on rather than telling the player the level is
finished.

## What the page shows

Three sentences, in the two rows the shell already reserves:

- The legend row on a puzzle board, when the band is finished: "Next puzzle brings in another set."
- The status row while the request is out: "Looking for another set…"
- The status row when it fails: "Another set needs a connection."

No new control. The header's "Next puzzle" is the way to ask, and it is already the way to ask for
another puzzle at any level, so a finished level needs no second verb. If the human wants a button
in the legend row instead, that is a change to the delta spec, not a detail of this design.

## The build

`scripts/build-puzzles.mjs` gains `--sets N`, default 1, which is today's behavior and writes only
the embedded file.

Per band the script sorts by popularity, takes the first `300 * N` rows, cuts them into chunks of
300, sorts each chunk by rating, and writes chunk 0 to `Data/puzzles.csv` and chunks 1.. to
`wwwroot/puzzles/<band>-set<NN>.csv`. Chunk 0 is the same 300 rows in the same order as today, so
the embedded file does not move and its pinned sha256 stays true.

The dump itself is not in the repository. Running the build needs it in `.tmp/`:

```
curl -LO https://database.lichess.org/lichess_db_puzzle.csv.zst
node scripts/build-puzzles.mjs --from lichess_db_puzzle.csv.zst --sets 5
```

The popularity floor and the move limit are unchanged, so a band may not fill five sets. The script
writes the complete sets it has and says how many it wrote; a short band means the level runs out
sooner, which the page already handles.

## Tests

- `PuzzleSetsTests`: the path for a band and a set is the expected name, is relative, and holds no
  query string; the six slugs match the six band names.
- `PuzzleDeskTests`: the scan asks for set 2 first; a fully solved set is passed over and the next
  one is brought; a 404 stops the scan as "nothing more"; no answer stops it as "unreachable"; a
  finished band with nothing more still offers its puzzles; a new desk sees none of the brought-in
  sets.
- `PuzzleSliceTests`: every shipped pack parses, holds 300 rows, is inside its band's rating range,
  and shares no id with any other pack or with the embedded set.
- `scripts/puzzles.test.mjs`: the build writes one file per level at `--sets 1` and nothing under
  `wwwroot`, and `N-1` files per level plus the embedded one at `--sets N`, with a fixture dump.

The web project has no test project, so the page's own glue, the fetch, the three sentences, is
checked by hand with `dotnet run` and again against a published build.

## Known limits

Two markers, in the code, with the trigger that ends them:

- The renewal walks back over sets already finished, one request each. Add a small per-band id list
  when a level holds more than eight sets, because the walk then costs more than it saves.
- A brought-in set is online-only. Cache fetched sets when a player reports needing the network
  twice for the same set, which is the point where the offline promise is worth a second cache.
