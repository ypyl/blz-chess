# Tasks

## 1. The engine answers with a score

- [x] 1.1 `engine.js` keeps the last `score cp` or `score mate` in the search it is
      running, clears one when the other arrives, and returns it with the move. Verified
      by the verdicts the app produced in a browser, which cannot appear without it.
- [x] 1.2 `EngineAnswer(int? Cp, int? Mate, Move? Best)` in `BlzChess.Core`, and
      `IEngine.BestMoveAsync` becomes `SearchAsync` returning it. Verified by
      `dotnet build --warnaserror`.
- [x] 1.3 `StockfishEngine` maps the module's answer, parsing the move with
      `Move.TryParseUci`. Verified by playing one move with the marking on in the browser
      and seeing a verdict rather than a missing mark.
- [x] 1.4 `GameSession` and the hint path read `.Best` and keep their existing fallbacks.
      Verified by the existing hint and level tests passing unchanged.

## 2. The four verdicts

- [x] 2.1 `MoveQuality`, `MoveVerdict`, and `MoveGrader.WinPercent` and
      `MoveGrader.Grade`. Verified by `dotnet test`.
- [x] 2.2 Tests for the bands and the turn-around: the engine's own move is best; a move
      that gives away almost nothing is good; one that gives away something is dubious;
      one that gives away a lot is bad; the score after the move is read from the
      opponent's side and flipped. Scenario titles 1 to 4 of requirement one.
- [x] 2.3 `Level.Grader`, beside `Level.Coach`: no randomness, depth 12, no move time, not
      in the level list. `engine.js` sends `go depth` alone when the move time is zero.
      Verified by a test that the ladder is untouched and that the judging is asked for at
      `Level.Grader` while the weakest level is playing.

## 3. The mark in the flow

- [x] 3.1 `GameFlow`: `Marks` off, `Verdict`, `ToggleMarks`, and the score cache keyed by
      position holding the pending task. Verified by `dotnet test`.
- [x] 3.2 `GradeAsync`: stashes the position and the move before applying, grades after
      the reply, asks for the next baseline in the player's idle time, and asks nothing
      while the switch is off. Verified by a test asserting the engine's call count with
      the switch off, and by one asserting the replay of a judged move costs one question
      rather than three.
- [x] 3.3 The silences: not for the computer's moves, not for the first eight half-moves,
      not when the position offered one legal move, and best without a search when the
      move checkmates. Verified by four tests carrying those scenario titles.
- [x] 3.4 Take-backs and new games clear the verdict, the stash, and the token, and a
      verdict that arrives late is dropped. Verified by tests for "taking the move back
      takes the verdict away", "the same move played again gets the same verdict", "a
      verdict never holds up the next move", and "a verdict that arrives after the move is
      gone is discarded".
- [x] 3.5 Shorthand ceilings marked in the code, each with a comma and an upgrade trigger:
      no opening book so the first eight half-moves are silent, the fixed judging depth and
      bands, and the cache that empties at its ceiling. Verified by
      `scripts/check-change.sh` (5 markers carry a trigger).
- [x] 3.6 The bands calibrated against real moves. Four played in a browser on the shipped
      bands: a knight taken on e5 with the recapture was bad, the coached `exd5` was best,
      `c3` was good, and `d4` was dubious. Bands unchanged.

## 4. The page

- [x] 4.1 The marks switch beside Hints, both icon buttons with an accessible name and an
      `aria-pressed` state, Undo and Restart unchanged. Verified at 390x844: the header
      holds the level and four controls in 32px, and the bar's scroll width equals its
      client width, so nothing overflows.
- [x] 4.2 The mark drawn on the destination square as an out-of-flow child, one per
      verdict, distinct in shape as well as colour, and above the computer's arrow. Verified
      in the browser for all four verdicts and by reading the paint order at the badge.
- [x] 4.3 The mark carries no words: it is hidden from assistive technology, and the
      square's existing label is unchanged. Verified in the browser: "d4, white pawn"
      before and after the mark appeared.
- [x] 4.4 `DESIGN.md` gains the two header switches, the four marks, and the one new
      colour. `verify.sh` gains the contrast check for each disc. Verified by
      `bash scripts/verify.sh`.

## 5. Prove it in a browser

- [x] 5.1 Play a game with the marking on: best, good, dubious, and bad each appeared on
      the square the piece landed on, and the board did not move when a mark appeared.
- [x] 5.2 Take the bad move back and play it again: the same mark returned, in the same
      place.
- [x] 5.3 The computer's reply never carried a mark of its own, including when it landed on
      the square the mark was already on.
- [x] 5.4 Switch the marking off mid-game: the mark went, the switch reported pressed-off,
      and the board was untouched.
- [x] 5.5 390x844: the header holds the level, two icon switches, Undo, and Restart with no
      scroll, and the board keeps its size.
- [x] 5.6 Screenshots: the star on a desktop board, the cross and the question mark, and the
      phone header at 390x844.

## 6. Verify and land

- [x] 6.1 `bash scripts/verify.sh`, with the commands and the results recorded below.
- [x] 6.2 `CHANGELOG.md` gains the user-facing lines under `## Unreleased`.
- [x] 6.3 `review-change`, and the security checklist for the engine input the module now
      parses: same-origin worker output, the move parsed with `Move.TryParseUci` and used
      only when the rules allow it, no engine text reaching the page.
- [x] 6.4 `feat`, `chore: archive`, merge `--no-ff`, push, `ci` green.

## Results

- `bash scripts/verify.sh`: `dotnet format --verify-no-changes --no-restore` clean,
  `dotnet build --no-restore -warnaserror` clean, `dotnet test --no-build` 117 passed.
  Invariants: 36 durable scenario titles have a test, 5 shortcut markers carry a trigger,
  the taken piece reaches 17.9:1 on its shelf, and the four marks reach 9.9:1, 6.2:1,
  6.5:1, and 5.0:1 on the page colour.
- 1280x800: the board is 544x544 at `(368, 120.8)` and stayed there while marks appeared
  and were cleared. Marks are 20px discs in 68px squares.
- Verdicts seen in a real game, judged at `Level.Grader` while the opponent was Club:
  `Nxe5`, recaptured, was **bad** (cross, `#d96a52`); the coached `exd5` was **best**
  (star); `c3` was **good** (tick); `d4` was **dubious** (question mark).
- With the marking on, undoing `exd5` and playing it again returned the same **best**
  mark in the same place, and the core test for that replay asserts it costs one engine
  question rather than three.
- The computer's reply landed on the marked square once and the mark stayed, which is the
  plainest proof the mark belongs to the player's move.
- Marking off mid-game: `aria-pressed` went false, the mark left, and the board's geometry
  did not change.
- The disc paints over the computer's arrow: with the arrow crossing the badge, hit
  testing at the badge's middle returns the mark's own glyph, not the arrow.
- The marked square keeps its name: "d4, white pawn" with the mark on it, and the mark
  takes no pointer events.
- 390x844: header 32px with the level and four controls, `.bar` scroll width equal to its
  client width (374), board 374 wide at top 234, `scrollHeight` equal to `clientHeight`
  (844), mark 14px.
