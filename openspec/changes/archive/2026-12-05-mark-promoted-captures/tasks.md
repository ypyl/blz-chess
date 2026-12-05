# Tasks

## 1. The game remembers what a piece was

- [x] 1.1 `CapturedPiece(Piece Piece, bool Promoted)` and `Game.Captured` returning it.
      Verified by the existing capture tests reading `.Piece`, and by `Material.Taken`
      summing the same totals as before.
- [x] 1.2 `Game` tracks the squares holding a promoted piece across `Apply`, and clears them
      in `TrimMoves`. Verified by a test that promotes, moves the queen, and takes it: the
      record is marked in each case, and by a test that takes an ordinary piece, which is
      not.
- [x] 1.3 A take-back rebuilds the trace from the replay, with no second rule. Verified by a
      test that promotes and is taken, takes the move back, and finds the queen on the board
      and the record back to what it was; taking it again is still marked.

## 2. The shelf says it

- [x] 2.1 `Pages/Play.razor` draws the mark on a taken piece that was promoted, from the
      record, and its `title` says so. Verified in the browser: promote, let the queen be
      taken, and look at the shelf.
- [x] 2.2 The shelf's spoken description says "promoted" for that piece. Verified by reading
      the generated `aria-label` in the browser's accessibility tree.
- [x] 2.3 `css/app.css` draws a triangle in the corner of the piece, in the page's ink,
      inside the space the piece already takes. Verified in the browser, on the promoted
      piece and on its neighbours, and by `scripts/verify.sh` still passing its shelf
      contrast check.

## 3. Docs

- [x] 3.1 `DESIGN.md`: the shelf's mark, why a triangle and not a disc, and what a promoted
      piece still on the board does not get. Verified by reading it.
- [x] 3.2 `CHANGELOG.md` under `## Unreleased`: a player can now tell a captured second
      queen from the queen still on the board. Verified by reading it.

## 4. Verify and land

- [x] 4.1 `bash scripts/verify.sh`, `node scripts/gate.mjs mark-promoted-captures --verify`,
      `review-change`.
- [x] 4.2 Archive, commit `feat` and `chore: archive`, push the branch, watch CI, merge,
      push trunk, watch the deploy and the smoke run.
