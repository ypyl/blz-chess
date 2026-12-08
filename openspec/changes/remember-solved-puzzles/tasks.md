# Tasks

## 1. The browser keeps the marks

- [x] 1.1 `prefs.js` gains `solved()` and `addSolved(id)` beside the level, with a limit, and a
      refusal reads as nothing solved rather than reaching the page. Verified by
      `node --test scripts/prefs.test.mjs`: 7 passed, including the cap at ten thousand and a
      storage that throws.
- [x] 1.2 `SolvedPuzzles` reads once when the puzzles are first opened and adds an id as each
      puzzle is solved, through the shim. Verified by the page's own node test, which refuses
      `localStorage` anywhere in the markup.

## 2. The picking rule

- [x] 2.1 `PuzzleDesk` prefers an unsolved puzzle in the band, reports when the band is
      finished, and still offers a finished band's puzzles. Verified by four tests, one per
      scenario, plus the case where every puzzle in the band is solved.
- [x] 2.2 A puzzle whose line does not play out is still stepped over. Verified by the desk
      test that keeps that behaviour with the marks in place.

## 3. The page says it

- [x] 3.1 The legend row says "Every puzzle at this level is solved." once the band is
      finished, in the row that is reserved and empty on a puzzle board. Verified in the
      browser with all three hundred ids of the weakest band in storage: the row read the
      sentence and a puzzle was still on the board.
- [x] 3.2 Solving writes the id. Verified in the browser: after solving a puzzle,
      `blz-chess.solved` held `0GSla` and the status read "Solved. An endgame.".

## 4. Docs

- [x] 4.1 `README.md`: the level and the solved puzzles are the only things kept, and the
      puzzle section says a solved puzzle is not offered again.
- [x] 4.2 `DESIGN.md` and `CHANGELOG.md`.

## 5. Verify and land

- [x] 5.1 `bash scripts/verify.sh` all checks passed, 197 tests, 94 scenario titles with a
      test; `node scripts/gate.mjs remember-solved-puzzles --verify` hashes match.
- [ ] 5.2 Archive, commit `feat` and `chore: archive`, push, watch CI, merge, push trunk.
