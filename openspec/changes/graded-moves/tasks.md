# Tasks

## 1. The engine answers with a score

- [ ] 1.1 `engine.js` keeps the last `score cp` or `score mate` in the search it is
      running, clears one when the other arrives, and returns it with the move. Verified
      by a browser console call against the vendored build and by the mark appearing in
      task 4.
- [ ] 1.2 `EngineAnswer(int? Cp, int? Mate, Move? Best)` in `BlzChess.Core`, and
      `IEngine.BestMoveAsync` becomes `SearchAsync` returning it. Verified by
      `dotnet build --warnaserror`.
- [ ] 1.3 `StockfishEngine` maps the module's answer, parsing the move with
      `Move.TryParseUci`. Verified by playing one move with the marking on in the browser
      and seeing a verdict rather than a missing mark.
- [ ] 1.4 `GameSession` and the hint path read `.Best` and keep their existing fallbacks.
      Verified by the existing hint and level tests passing unchanged.

## 2. The four verdicts

- [ ] 2.1 `MoveQuality`, `MoveVerdict` with its sentence, and `MoveGrader.WinPercent` and
      `MoveGrader.Grade`. Verified by `dotnet test`.
- [ ] 2.2 Tests for the bands and the turn-around: the engine's own move is best; a move
      that gives away almost nothing is good; one that gives away something is dubious;
      one that gives away a lot is bad; the score after the move is read from the
      opponent's side and flipped. Scenario titles 1 to 4 of requirement one.
- [ ] 2.4 `Level.Grader`, beside `Level.Coach`: no randomness, depth 12, no move time, not
      in the level list. `engine.js` sends `go depth` alone when the move time is zero.
      Verified by a test that the ladder is untouched and that two searches of one
      position return the same score.

## 3. The mark in the flow

- [ ] 3.1 `GameFlow`: `Marks` off, `Verdict`, `ToggleMarksAsync`, and the score cache
      keyed by position holding the pending task. Verified by `dotnet test`.
- [ ] 3.2 `GradeAsync`: stashes the position and the move before applying, grades after
      the reply, asks for the next baseline in the player's idle time, and asks nothing
      while the switch is off. Verified by a test asserting the engine's call count with
      the switch off.
- [ ] 3.3 The silences: not for the computer's moves, not for the first eight half-moves,
      not when the position offered one legal move, and best without a search when the
      move checkmates. Verified by four tests carrying those scenario titles.
- [ ] 3.4 Take-backs and new games clear the verdict, the stash, and the token, and a
      verdict that arrives late is dropped. Verified by tests for "taking the move back
      takes the verdict away", "the same move played again gets the same verdict", "a
      verdict never holds up the next move", and "a verdict that arrives after the move is
      gone is discarded".
- [ ] 3.5 Shorthand ceilings marked in the code, each with a comma and an upgrade trigger:
      no opening book so the first eight half-moves are silent, and the fixed marking
      depth. Verified by `scripts/check-change.sh`.
- [ ] 3.6 The bands calibrated against a handful of real games, played and written down in
      the results below. Verified by that record and by the band tests still passing.

## 4. The page

- [ ] 4.1 The marks switch beside Hints, both icon buttons with an accessible name and an
      `aria-pressed` state, Undo and Restart unchanged. Verified in the browser at 390
      points wide with no overflow and nothing on the board moving.
- [ ] 4.2 The mark drawn on the destination square as an out-of-flow child, one per
      verdict, distinct in shape as well as colour. Verified in the browser and in a
      greyscale screenshot.
- [ ] 4.3 The mark carries no words: it is hidden from assistive technology, and the
      square's existing label is unchanged. Verified in the browser by reading the square's
      accessible name before and after a mark appears.
- [ ] 4.4 `DESIGN.md` gains the two header switches, the four marks, and the one new
      colour. `verify.sh` gains the contrast check for each disc. Verified by
      `bash scripts/verify.sh`.

## 5. Prove it in a browser

- [ ] 5.1 Play a game with the marking on: a best move, a good move, and a bad move are
      each marked on the square the piece landed on, and the board does not move when a
      mark appears.
- [ ] 5.2 Take the bad move back and play it again: the same mark returns, in the same
      place.
- [ ] 5.3 Play the computer's reply and check no mark lands on its square.
- [ ] 5.4 Switch the marking off mid-game: the mark goes, and the board is untouched.
- [ ] 5.5 390x844: the header holds the level, two icon switches, Undo, and Restart with no
      scroll, and the board keeps its size.
- [ ] 5.6 Screenshots: best, bad, and the phone header.

## 6. Verify and land

- [ ] 6.1 `bash scripts/verify.sh`, with the commands and the results recorded below.
- [ ] 6.2 `CHANGELOG.md` gains the user-facing line under `## Unreleased`.
- [ ] 6.3 `review-change`, and the security checklist for the engine input the module now
      parses.
- [ ] 6.4 `feat`, `chore: archive`, merge `--no-ff`, push, `ci` green.

## Results

Filled in as the tasks complete.
