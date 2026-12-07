# Design

## Where the puzzles come from

Lichess publishes `lichess_db_puzzle.csv.zst`: 6,217,718 rated, themed puzzles under CC0,
311 MB compressed, updated monthly. The app ships a fixed slice of it, produced once and
committed, because the app has no server to refresh a cache and nothing leaves the browser.

The slice keeps five columns and drops the rest:

```
PuzzleId,FEN,Moves,Rating,Themes
```

`Moves` is UCI. The FEN is the position *before* the other side moves, so the puzzle is
presented after the first move of the line. `Themes` is a space-separated list whose words
are the answer to "what was that about".

Selection, written into the rebuild script so the slice is reproducible:

- popularity at least 90 and at least 500 plays, so the slice is puzzles people liked
  rather than puzzles that merely exist;
- at most four moves for the player, which keeps a puzzle a minute and not a study;
- six bands, taken from the rating: under 1000, 1000–1300, 1300–1600, 1600–1900,
  1900–2200, and 2200 and up;
- the solver is White, because the board has one orientation and the game already says the
  player is White: a puzzle where you play Black would need a flipped board;
- 300 puzzles per band, the best-liked first, then written easiest first, so the same dump
  always produces the same file. About 1,800 rows, 230 KB.

The bands are the level names because the level list is the only difficulty control the
page has, and adding a second one would put two scales on one screen. A band is not a
level: it chooses a puzzle, not an opponent, and the mode opens at the band of the level in
play so the stored level keeps its meaning.

## Where the file lives

As an embedded resource in `BlzChess.Web`, not a file fetched from the site. The app already
downloads the rules, the engine, and the pieces, so 60 KB of brotli is noise, and embedding
removes three failure modes this repository has been bitten by: the deploy's base-path
rewrite, an asset missing from the service worker's install list, and a `.gitignore` that
silently swallows a file the site needs. A resource cannot 404.

Reading it is one call on first use: the page loads the book the first time the player turns
to puzzles, never on the way to a game.

## The loop

`PuzzleRun` in `BlzChess.Core` holds one puzzle and the position it is standing on. It takes
no engine: the other side's moves come from the solution line, so a puzzle cannot contradict
itself, cannot be slow, and works when the engine does not.

- The constructor applies the first move of the line and remembers the rest.
- `TryPlay(move)` compares the move with the next solution move. If it is the one, the move
  is applied; the other side's reply, if the line has one, is applied too; and a line that
  ends there is solved. If it is not the one, nothing is applied and the caller is told.
- A mate in one is the exception the dataset documents: any move that checkmates counts. The
  test is structural rather than a theme lookup, so it cannot drift from the data: a line of
  two moves is a setup and a mate, and any mating move ends it.
- Bad rows are rejected when the book is built, not when a puzzle is shown: the FEN parses,
  the first move is legal in it, and every later move is legal in the position the one before
  it produces. A puzzle that survives that cannot fail on the board.

`PuzzleBook` parses the slice into puzzles, grouped by band, and hands out one at a time. It
checks a row's shape and not its line: replaying eighteen hundred lines on the first click
took the page away for a moment the player did not ask for. A line is checked when its puzzle
is put on the board, where it costs one puzzle, and the desk steps over one that does not play
out. On this machine the first puzzle arrives 282 ms after the click.

## The page

The mode is a field on the page, not a URL: the app has one page and no routing.

- One icon at the far end of the header actions turns the board into a puzzle and back. It is
  as far from `Restart` as the row allows, because a mis-tap there would end a game.
- In puzzle mode the level list chooses a band, `Restart` becomes `Next puzzle`, and `Hints`
  and `Marks` are not drawn: the engine is not involved, and a lightbulb that does nothing is
  worse than no lightbulb.
- Turning to puzzles discards the game in progress, exactly as a reload does, and turning
  back starts a fresh one at the level in play.
- The status line carries the puzzle's words, in the slot that already carries "Your move.":
  "Your move.", "Not that move. Look again.", "Solved. A fork.", and the theme words come
  from a small map beside the puzzle's own themes, in the page's voice rather than lichess's
  tags.

The theme words are a table in `BlzChess.Core`, beside the words for the marks, so a test
can pin them: `fork` reads as "a fork", `mateIn1` as "a mate in one", and an unknown tag is
not shown rather than shown as jargon.

## What is not built

A hint during a puzzle, a theme picker, a score, a streak, a puzzle rating, and anything
kept between visits. All of them are visible from here, and each is a decision of its own.
