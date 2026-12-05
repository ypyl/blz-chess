# Tasks

## 1. The level says what help it gives

- [x] 1.1 `LevelHelp` in `BlzChess.Core`, with the weakest level's help and none on every
      other level. Verified by a test that every level but the weakest carries no help, and
      that `Coach` and `Grader` carry none.
- [x] 1.2 The weakest level is named "First game" and the comment on `Coach` no longer names
      the old level. Verified by `LevelTests` reading the ladder's names, and by
      `FromStored` returning "First game" for `"1"` and for a value that cannot be read.

## 2. The flow applies it

- [x] 2.1 A game starts with hints on when the level says so, off otherwise. Verified by a
      test on `GameFlow` for the weakest level and for `Learner`.
- [x] 2.2 Choosing a level that offers no marks turns the marks off and takes the mark off
      the board, and leaves the hint switch as it was. Verified by a test that marks a move,
      changes to the weakest level, and finds no mark and no hint change.
- [x] 2.3 The computer taking a knight, bishop, rook, or queen at the weakest level keeps
      that piece as the lost piece; a pawn does not, and another level does not. Verified by
      four tests on `GameFlow` with a scripted engine.
- [x] 2.4 The lost piece is forgotten by the next move, a take-back, a restart, and a new
      game. Verified by a test for each of the four.

## 3. The page draws it

- [x] 3.1 The marks button is drawn only at a level that offers marks, and the hint switch
      opens on when the level asks for it. Verified in the browser at "First game" and at
      "Casual".
- [x] 3.2 The status says what was taken and offers the move back, and the take-back action
      carries the accent while the offer stands. Verified by the four flow tests that set
      the lost piece and clear it, and in the browser for everything but the offer itself:
      the opponent is random at this level, so a knight cannot be made to be taken on
      demand. The two bindings are the `LostPiece` the tests set and the class it drives.
- [x] 3.3 The suggestion for the opening position is asked for once after the first render
      when hints start on. Verified in the browser: the arrow is on the board before the
      first move, and no second arrow appears.

## 4. Docs

- [x] 4.1 `DESIGN.md`: the level's name, the switch it does not draw, and the offer in the
      status line with the reason its words are short.
- [x] 4.2 `CHANGELOG.md` under `## Unreleased`, and `README.md` where it names the levels.
- [x] 4.3 `openspec/specs/game/spec.md` unchanged until archive; the delta is the record.

## 5. Verify and land

- [x] 5.1 `bash scripts/verify.sh`, `node scripts/gate.mjs 01-first-game-help --verify`,
      `review-change`.
- [x] 5.2 Archive, commit `feat` and `chore: archive`, push the branch, watch CI, merge,
      push trunk, watch the deploy.
