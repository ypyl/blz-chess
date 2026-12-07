# The puzzle slice

`puzzles.csv` is a slice of the Lichess puzzle database and is committed because the app loads
nothing from anyone else's host and has no server to refresh a cache.

| | |
|---|---|
| Source | `https://database.lichess.org/lichess_db_puzzle.csv.zst` |
| Upstream size | 6,217,718 puzzles, 311 MB compressed, updated monthly |
| Dump used | the one published 2026-12-02 |
| Licence | CC0 1.0, as the database page states. No attribution is required; the README credits Lichess anyway |
| This slice | 1,800 puzzles, 229 KB, sha256 `62eff2a4479c3d5495f399b47195a6be279af1fe8c3a83ed2cf2d106df606585` |

## Columns

```
id,fen,moves,rating,themes
```

`moves` is UCI, and the first move is the other side's: the position in `fen` is before it, and
the puzzle is shown after it. `themes` is the published tags, space separated.

The other published columns (rating deviation, popularity, plays, game URL, opening tags,
daily date) are dropped: they are what the slice was chosen by, not what a player sees.

## How it was chosen

`scripts/build-puzzles.mjs` writes this file. A row is kept when:

- popularity is at least 90 and it has been played at least 500 times, so the slice is
  puzzles people liked;
- the solver is White, because the app has one board orientation;
- the player has at most four moves to find, so a puzzle is a minute and not a study;
- it falls in one of the six bands `PuzzleBands` in `BlzChess.Core` defines.

Per band the script takes the 300 best-liked rows and writes them easiest first, so walking a
band gets harder. The same dump always produces the same bytes.

## Rebuilding

```bash
curl -LO https://database.lichess.org/lichess_db_puzzle.csv.zst
node scripts/build-puzzles.mjs --from lichess_db_puzzle.csv.zst
```

The dump is a seekable zstd archive (a skippable frame before each ordinary one), which Node's
streaming decoder does not read; the script decodes frame by frame for that reason.

## What holds it

`tests/BlzChess.Core.Tests` embeds this same file and checks that every row parses, that every
line plays out under the rules, that each band has 300 puzzles, and that every puzzle has a
theme the page can name. `PuzzleBook` re-checks each row at load and drops any it cannot play,
so a bad row is missing rather than broken.
