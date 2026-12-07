# Tasks

## 1. The data is a committed artifact

- [ ] 1.1 `scripts/build-puzzles.mjs`: read the published dump, keep the five columns, apply
      the filters, write 300 puzzles per band in a fixed order. Verified by running it
      twice on the same dump and getting byte-identical output, and by its counts.
- [ ] 1.2 The slice is committed as an embedded resource with its licence and source noted
      beside it. Verified by reading the note and by the assembly embedding it.
- [ ] 1.3 The data is genuine and legal: every row's FEN parses, its first move is legal, and
      every later move is legal after the one before. Verified by a test over the shipped
      slice, not over a fixture.

## 2. The loop is testable without a browser

- [ ] 2.1 `Puzzle` and `PuzzleBook` in `BlzChess.Core`: parse, group by band, refuse a
      malformed row. Verified by tests over a small handwritten CSV and over the shipped
      slice.
- [ ] 2.2 `PuzzleRun`: opens after the other side's move, accepts the solution's move,
      refuses any other without moving anything, plays the other side's reply from the line,
      and is solved when the line ends. Verified by one test per scenario in the delta spec.
- [ ] 2.3 A mate in one accepts any mating move. Verified with a puzzle whose solution names
      one mate and a test that plays a different one.
- [ ] 2.4 The theme words. Verified by a test that every theme in the shipped slice has
      either a word or is deliberately silent, so no puzzle can show a raw tag.

## 3. The page

- [ ] 3.1 The control at the end of the header turns the board into a puzzle and back.
      Verified in the browser at 390 pixels: one icon, and the row still fits.
- [ ] 3.2 In puzzle mode: the level list chooses the band, the action reads "Next puzzle",
      and `Hints` and `Marks` are not drawn. Verified in the browser, both directions.
- [ ] 3.3 A wrong move is taken back with "Not that move. Look again.". Verified in the
      browser, and by a test on the flow.
- [ ] 3.4 Solving says so and names the idea. Verified in the browser on a mate in one.

## 4. Docs

- [ ] 4.1 `README.md` and **What this is** in `AGENTS.md`: the product is a game and a
      practice board, and puzzles are no longer in the "not" list.
- [ ] 4.2 `DESIGN.md`: the mode switch, the header's meaning in each mode, the status words.
- [ ] 4.3 `CHANGELOG.md` under `## Unreleased`.

## 5. Verify and land

- [ ] 5.1 `bash scripts/verify.sh`, `review-change`, then the ADR and spec gates already
      passed; archive, commit `feat` and `chore: archive`.
- [ ] 5.2 Push, watch CI, merge, push trunk, watch the deploy and smoke run.
