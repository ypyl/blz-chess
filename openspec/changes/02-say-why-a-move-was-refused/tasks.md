# Tasks

## 1. The rules say why

- [ ] 1.1 `MoveRefusal` in `BlzChess.Core`: given a position, the player's colour, the
      selected square, and the square tapped, the one sentence that explains the tap, or
      nothing. Verified by tests over four small FEN positions.
- [ ] 1.2 The check sentence comes first, the piece's own problem second, the plain
      "cannot go there" last. Verified by a test for each of the three, and one for a piece
      with a legal move, which says nothing.

## 2. The flow remembers it

- [ ] 2.1 `GameFlow` keeps the sentence, sets it from a tap, and clears it on a move, a
      take-back, a restart, and a new game. Verified by a test for each of the five.
- [ ] 2.2 A tap that selects a piece, or plays a move, leaves no sentence. Verified by a
      test for each.
- [ ] 2.3 The sentence changes nothing else: position, moves, level, result, switches.
      Verified by a test that compares all five across the call.

## 3. The page says it

- [ ] 3.1 `Pages/Play.razor` asks the flow for the sentence on every tap that does not
      play a move, and the status line shows it ahead of "Your move.". Verified in the
      browser at "First game": tap a pawn, tap a square two ranks sideways, and read the
      line; then play a move and watch it go.
- [ ] 3.2 The sentence fits the status line on a 390-pixel window without an ellipsis.
      Verified in the browser at that width.

## 4. Docs

- [ ] 4.1 `DESIGN.md`: the three sentences and why the status line carries them.
- [ ] 4.2 `CHANGELOG.md` under `## Unreleased`.

## 5. Verify and land

- [ ] 5.1 `bash scripts/verify.sh`, `review-change`.
- [ ] 5.2 Archive, commit `feat` and `chore: archive`, push the branch, watch CI, merge,
      push trunk.
