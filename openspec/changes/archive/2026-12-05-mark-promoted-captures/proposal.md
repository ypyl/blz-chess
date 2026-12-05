# Mark a taken piece that a pawn had become

L1

## Why

A player promoted a pawn to a queen, the computer took that queen, and the shelf showed a
queen. The player looked at the white queen still standing on d1, read the shelf as "my
queen is gone", and reported it as a bug. Nothing was counted wrong: the taken piece really
was a queen, and the shelf is right to say so. The shelf cannot say *which* queen, and the
one fact that would explain it, that this queen began as a pawn, is not on the page.

## What Changes

A taken piece that a pawn had become carries a mark in the shelf, so a queen listed there
is understood as a second queen and not as the one still on the board. The piece is still
counted and drawn as what it became: the mark adds the missing fact and changes nothing
about the value or the order of the shelf. A screen reader hears "a promoted white queen"
where it used to hear "a white queen".

Nothing else changes: still one entry per taken piece, still the piece as it was when it
was taken, still taken back with the move that took it.

## Routing

0. **Observable behavior changes?** Yes. The shelf shows a mark it did not show, and the
   shelf's spoken description gains a word. A player can now tell a captured second queen
   from the queen on the board.
1. **Undoable in one commit?** Yes. One revert removes the mark, the flag behind it, and
   one sentence from the spec. No data and nothing published.
2. **A machine can prove it correct?** Yes, before apply: the game's record of what it took
   is a unit test (a promoted piece is marked, an ordinary capture is not, the mark follows
   the piece when it moves, and a take-back rebuilds it). The mark on the shelf is the same
   flag the page draws, and the existing tray checks in `verify.sh` still hold the shelf's
   contrast.
3. **Does anything outside depend on it?** `openspec/specs/game/spec.md`: the requirement
   "The page shows the pieces each side has taken" gains a sentence and a scenario. The
   shape of the game's capture record changes inside `BlzChess.Core`, which only this repo
   consumes.

Level **L1**: the product's observable behavior changes, so the delta spec is the gate.

## Capabilities

**Modified** `game`: the taken-pieces requirement says a taken piece that had been promoted
is marked as promoted.

## Impact

`BlzChess.Core`: the game records each taken piece with whether it had been promoted, which
means tracking the squares holding promoted pieces through the moves, and `Material` reads
the piece from that record. `BlzChess.Web`: the shelf draws the mark and says it aloud.
`DESIGN.md`, `CHANGELOG.md`, and the spec follow.

## Out of scope

Changing what a taken piece is worth, what order the shelf lists it in, or how the board
draws a promoted piece that is still in play. The player's own promotion choice and the
engine's stay as they are.

## Approval

- Gate: L1 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-12-05
- Artifact: openspec/changes/mark-promoted-captures/specs/game/spec.md sha256:f1042f4bbab5d359c10547edf60c6f08c5b964ebdec4d88dd29da54a864c88cf
- Artifact: openspec/changes/mark-promoted-captures/proposal.md sha256:b43149fff79b5b87a9995ddf3e0b9dcfe7fb43df906122ed17829606a86feaba
- Words: "(none)"
