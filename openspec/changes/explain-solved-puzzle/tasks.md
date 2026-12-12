# Tasks

## 1. The words, in the rules

- [x] 1.1 `PuzzleThemes` gains one sentence per named tag and an `Explain` that returns the most
      specific tag's sentence, or an empty string when no tag is named. Verified by
      `PuzzleThemesTests`: a fork returns "A fork attacks two pieces at once, so one of them is
      lost.", a mate in one wins over a fork, and an unknown tag returns empty.
- [x] 1.2 The wording of a fork and a mate in one is pinned exactly, so a rewrite is a deliberate
      edit with a failing test, not a drift. Verified by `PuzzleThemesTests` with exact strings.
- [x] 1.3 Every tag the app names has a sentence that ends with a period, is longer than the name,
      and stays under ninety characters. Verified by a test that loops `PuzzleThemes.Tags`.
- [x] 1.4 The shipped slice and the published sets refuse a puzzle whose idea has no sentence.
      Verified by extending `EveryPuzzleInTheShippedSliceHasAThemeWithWords` and
      `EveryPublishedSetSaysWhatItsPuzzlesAreAbout` to assert `PuzzleThemes.Explain` is not empty.

## 2. The page

- [x] 2.1 On a puzzle board the legend row shows the explanation once the run is solved, and it
      empties when another puzzle is on the board. The status line keeps its "Solved. A fork." and
      the CSS does not change. Verified in the browser at `http://127.0.0.1:5199/`: solving a
      puzzle shows its sentence under the status, and "Next puzzle" empties the row.
- [x] 2.2 The explanation is a polite live region that exists while the puzzle shows and fills when
      the puzzle is solved, so a screen reader hears it after the status line. Verified in the
      browser by inspecting the row: the span is present and empty before the solve, and holds the
      sentence after it.
- [x] 2.3 A solved puzzle that also finishes its band shows both the explanation and the
      band-finished line. Verified in the browser: seed `blz-chess.solved` with every id of the
      "First game" set except one, solve that puzzle from the slice's line, and read both lines.
- [x] 2.4 `The solved puzzle explains its idea` is a scenario test in `PuzzleRunTests`: the mate
      in one is solved from its line and `PuzzleThemes.Explain` returns the sentence the page
      shows.

## 3. The documents

- [x] 3.1 `DESIGN.md` says what the row under a solved puzzle says, that it may wrap to a second
      line on a phone, and that the band-finished line keeps its place beside it.
- [x] 3.2 `README.md` says a solved puzzle now explains the idea, in the "How a puzzle goes"
      section.
- [x] 3.3 `CHANGELOG.md` gains the player-facing sentence under `## Unreleased`, naming no
      version.

## 4. Verify and land

- [x] 4.1 `bash scripts/verify.sh` passes: the invariants, the gate tests, `dotnet format
      --verify-no-changes --no-restore`, `dotnet build --no-restore -warnaserror`, and
      `dotnet test --no-build`. Record the exact commands and results.
- [x] 4.2 `review-change` runs; every Must fix is fixed before the commit.
- [ ] 4.3 Archive, commit `feat` and `chore: archive`, push the branch, watch CI, merge without
      squashing, push trunk, delete the branch.
