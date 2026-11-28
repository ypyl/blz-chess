# Mark how good each of the player's moves was

L1

## Why

The board answers "where may this piece go", and with hints on, "what should I play".
Neither answers the question a beginner has after the move is played: was that any good?
A player takes a pawn on the far side, hangs the queen eight moves later, and remembers
nothing about the connection between the two. Twenty games of that teach a beginner
nothing, because the mistake and its punishment are too far apart to feel related.

The engine in the tab already knows. It scores the position it is thinking about, and
that score arrives in the browser with the move it chooses. Nothing reads it. A verdict
on the last move is the smallest thing one number can do that teaches, and it can be
shown without ever telling anyone who is winning.

## What Changes

A second switch in the header, beside Hints, off when the page opens. Turned on, each of
the player's moves is marked on the square it landed on with one verdict: **best**, the
move the engine would have played; **good**, a move that gave away little; **dubious**, a
move that gave away something; **bad**, a move that gave away a lot. The comparison is
against the best move available in the same position, worked out at the engine's full
strength, never at the strength of the opponent being played, so a weak opponent cannot
turn a blunder into a good move.

Undo takes the mark away with the move, and playing the same move again produces the same
mark, so a retry is a lesson rather than a coin toss.

Turned off, the app asks the engine nothing on the marks' behalf, and the game is exactly
what it is today.

Three things move outside the new behaviour. The engine call grows from a move to the
score plus the move, because the score was always there and was being discarded. The page
grows the switch and the mark. Hints loses its word and becomes an icon so the header
still holds every control on a phone.

The mark is a glyph and nothing else: no number, no sentence, no name for it on the
square. It is drawn decoration over a square whose name and piece the board already
states, so it adds nothing to what the page says aloud.

No marks for the computer's moves, for the first eight half-moves of a game, for a move
that was the only legal one, or while the switch is off. A mark never changes the
position, never blocks a move, and never leaves the browser.

## Routing

0. **Observable behavior changes?** Yes. The page gains a switch and a mark on the board,
   and the header gains a second icon control. Two new requirements in the spec.
1. **Can it be undone easily?** Yes: one branch, no stored data, no dependency, no
   published contract. Hints keeps working exactly as it does.
2. **Can a machine prove it correct?** Yes, and almost all of it in `BlzChess.Core`
   without a browser: which of the four verdicts a pair of scores produces, the sign flip
   from the side to move, a checkmating move being best, the opening and single-move
   silences, the mark leaving with a take-back, the same move producing the same verdict,
   and the engine never being asked while the switch is off. Those are unit tests against
   the scripted engine the hint tests already use. What a test cannot say is that the mark
   is drawn on the right square and does not move the board; that is measured in a
   browser.
3. **Does anything outside depend on it?** No. The delta spec is the only contract and
   this change extends it. `IEngine` is internal to this repository: its two callers and
   four test doubles are in this tree and change with it.

Level **L1**: observable behavior changes, a machine can prove it, nothing outside
depends on it, one commit undoes it.

## Capabilities

`game`. Three added requirements: the page says how good the player's move was, a verdict
never gets in the way, and the player can switch the verdicts off.

## Impact

`IEngine` changes shape: one call returns the engine's score and the move it chose,
instead of the move alone. `Level` gains the marking strength, alongside the coach's.
`GameFlow` gains the switch, a cache of position scores, and the verdict. The engine
module parses the score it was already receiving. The page gains the switch, the mark,
and an icon in place of the Hints word. `DESIGN.md` gains the marks and
one colour; `CHANGELOG.md` the user-facing line.

The other contract is none: no schema, no published API, no permission model.

## Assumptions

- One mark at a time, on the move just played. A board that accumulates marks covers its
  own squares as the game moves on, and there is no move list to hang them on.
- The mark carries no words. A player using a screen reader is told the square and the
  piece, exactly as before, and not the verdict, because the verdict is the picture. The
  cost is real and it is the human's call, recorded here rather than discovered later.
- The verdicts are the four the human chose, and the words are "best", "good",
  "dubious", "bad". The last two are the chess annotation question mark at two strengths.
- The marks are a per-session preference, off on load, not remembered, like hints. Storing
  it would need browser storage, which is a bigger decision than this change.
- The first eight half-moves are left unmarked because the app has no opening book. A
  depth-limited engine has opinions about move three that are not worth putting on a
  beginner's board.
- No number is shown, only the verdict. A player who wants to know who is ahead is not
  being served by this change, which is the point of it.

## Approval

- Gate: L1 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-11-28
- Artifact: openspec/changes/graded-moves/specs/game/spec.md sha256:581846ebbd9d7b113bbb3fd186caba90a1c2bb19d30ca3f986f6d33d8ff8ded9
- Artifact: openspec/changes/graded-moves/proposal.md sha256:734d1a618db9cff03fcdf2b408c175be878691b7b4f02a5aa3df45af7ee4f733
- Words: "(none)"
