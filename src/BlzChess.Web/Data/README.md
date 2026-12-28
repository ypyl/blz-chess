# The puzzle sets

`puzzles.csv` is the set the app carries, and the files in `wwwroot/puzzles` are the sets it
publishes beside itself. Both are committed because the app loads nothing from anyone else's host
and has no server to refresh a cache; the files beside the app are fetched only when a player has
finished a level, and only from the address the page came from.

| | |
|---|---|
| Source | `https://database.lichess.org/lichess_db_puzzle.csv.zst` |
| Upstream size | 6,217,718 puzzles, 311 MB compressed, updated monthly |
| Dump used | the one published 2026-12-02 |
| Licence | CC0 1.0, as the database page states. No attribution is required; the README credits Lichess anyway |
| Carried set | 1,800 puzzles, 229 KB, `Data/puzzles.csv`, sha256 `62eff2a4479c3d5495f399b47195a6be279af1fe8c3a83ed2cf2d106df606585` |
| Published sets | 24 files, 7,200 puzzles, 948 KB, `wwwroot/puzzles/<level>-set<NN>.csv` |
| A set | 300 puzzles from one level's rating band, about 38 KB |

## Columns

```
id,fen,moves,rating,themes
```

`moves` is UCI, and the first move is the other side's: the position in `fen` is before it, and
the puzzle is shown after it. `themes` is the published tags, space separated.

The other published columns (rating deviation, popularity, plays, game URL, opening tags,
daily date) are dropped: they are what the sets were chosen by, not what a player sees.

## Which set a puzzle is in

The carried file is set 1. Set 2 and up are named for the level and the number, and the number is
what the page asks for: `casual-set02.csv` is the second set of the "Casual" level. `PuzzleSets`
in `BlzChess.Core` builds that name, the build script writes it, and a test holds the two
together.

The order matters beyond the file: the page works out which set comes next from the ids it has
solved, so a set is 300 puzzles or it is not published. A short last set would make that
arithmetic wrong, and the build drops it.

## How they were chosen

`scripts/build-puzzles.mjs` writes all of them. A row is kept when:

- popularity is at least 90 and it has been played at least 500 times, so the set is puzzles
  people liked;
- the solver is White, because the app has one board orientation;
- the player has at most four moves to find, so a puzzle is a minute and not a study;
- it falls in one of the six bands `PuzzleBands` in `BlzChess.Core` defines.

Per band the script takes the best-liked rows, cuts them into sets of 300, and writes each set
easiest first, so walking a set gets harder. The same dump and the same set count always produce
the same bytes, and the carried set is the first 300 rows, which is why asking for more sets does
not change it.

## Rebuilding

```bash
curl -LO https://database.lichess.org/lichess_db_puzzle.csv.zst
node scripts/build-puzzles.mjs --from lichess_db_puzzle.csv.zst --sets 5
```

`--sets` defaults to 1, which writes the carried file and nothing beside it. The dump is a seekable
zstd archive (a skippable frame before each ordinary one), which Node's streaming decoder does not
read; the script decodes frame by frame for that reason. It takes about two minutes for the whole
dump.

## What holds them

`tests/BlzChess.Core.Tests` embeds the carried file and every published set. It checks that every
row parses, that every line plays out under the rules, that each set is 300 puzzles inside its
band's rating range, that no puzzle is in two sets, and that each file name is the name the page
would ask for. `PuzzleBook` re-checks each row at load and drops any it cannot play, so a bad row
is missing rather than broken.
