# Turn the weakest opponent into a first game

L1

## Why

The weakest level is called "Random" and it is only weak: it plays mostly random legal
moves. Everything else on the page assumes someone who already knows the rules and wants a
verdict on their play. A seven-year-old at that level gets a silent page, a grade on their
moves, and no help. The one rung that exists for someone who cannot play yet is the rung
that helps least, and it is where every new visitor starts.

This is the first of two children of the goal `first-game`. The second, `02-say-why-a-move-was-refused`,
gives every level a sentence for a tap that moved nothing.

## What Changes

The weakest level is named "First game". A game that starts there shows the suggested move
from the first move, offers no switch that marks the player's moves, and offers the move
back in plain words whenever the computer takes a piece worth a knight or more. Its
strength does not change, and the other five levels behave exactly as they do today except
for the name at the bottom of the list.

Nothing else moves: the board, the pieces, the level order, and what the browser keeps
between visits are all what they were.

## Routing

0. **Observable behavior changes?** Yes. The level list carries a new name, the hint switch
   is on at load at that level instead of off, the marks switch is not offered there, and a
   line under the board says what the computer took and offers it back.
1. **Undoable in one commit?** Yes. One revert restores the name, the switches, and the
   line. Nothing is stored differently: the browser still keeps one number, and index 1
   still means the weakest level, so no visitor's saved choice changes meaning.
2. **A machine can prove it?** Yes, before apply: unit tests over the level's help and over
   the flow's switch state, its take-back offer and when the offer goes. The scenario titles
   are test names, and `scripts/check-change.sh` refuses a scenario without one.
3. **Does anything outside depend on it?** None. The contract that changes is the durable
   spec, which ships with this change. No schema, no API, no permission model, no stored
   format. The second child of the goal is planned separately and depends on nothing here.

Level **L1**: the product's observable behavior changes, so the delta spec is the gate.

## Capabilities

**Modified** `game`: the ladder's weakest rung is named, and the requirements for the
suggested move and the marks say what that level does.

## Impact

`BlzChess.Core`: the level says what help it gives, and the flow applies it when a game
starts and when the level changes. `BlzChess.Web`: the header draws the switches the level
allows, the take-back carries the offer, and the status line says what was taken.
`DESIGN.md`, `CHANGELOG.md`, `README.md`, and the spec follow. Tests in
`tests/BlzChess.Core.Tests`.

## Out of scope

A gentle opponent that declines a capture when it could take, which would change what a
level promises about strength and needs an ADR. A sentence for a refused move, which is
child 02. Speech, a second helping level, and anything stored beyond the level index.

## Approval

- Gate: L1 delta spec (revision 2; revision 1 approved, then superseded by this one after apply found the delta left one mark scenario at the weakest level)
- Approved by: Yauhen Pyl
- Approved at: 2026-12-05
- Artifact: openspec/changes/01-first-game-help/specs/game/spec.md sha256:185a8f4ae946dda1957118b94dc55409ff104af64e7214454ef16cf2ce29ce5c
- Artifact: openspec/changes/01-first-game-help/proposal.md sha256:f18f645d26b4b2be22c48c3a987e49c9661acc196b6bdfdba31d48ef7470b9f9
- Words: "(none)"
