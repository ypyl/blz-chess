# Say why a move was refused

L1

## Why

A tap that moves no piece does nothing. No piece moves, no word appears, and the selection
quietly clears. Someone who knows the rules reads that as a mis-tap. Someone who does not
know them reads it as the app being broken, and tries the same move again, or a different
one, until they give up on the piece. The rules already know the reason: the king is in
check, the piece is pinned, or the piece simply does not go that way. The page is the only
thing that does not say it.

This is the second child of the goal `first-game`. It is not part of the first game: every
level has the same silence, so every level gets the same sentence. The first child,
`01-first-game-help`, shipped the level that helps.

## What Changes

When a tap moves nothing, the line under the board says why in one short sentence: your
king is in check, the piece has nowhere to go, or the piece cannot go there. It says
nothing when the tap selected another of your pieces, when it played a move, or when you
had nothing picked up and tapped an empty square. The sentence goes when you next move.

The position, the moves played, the level, the result, and the switches are untouched: the
sentence is a sentence, not a move.

## Routing

0. **Observable behavior changes?** Yes. A tap that used to leave the status line alone now
   puts a sentence in it, at every level.
1. **Undoable in one commit?** Yes. One revert removes the sentence and the one call that
   asks for it. Nothing is stored, nothing is published.
2. **A machine can prove it?** Yes, before apply: tests over the rules that decide the
   sentence, using positions written as FEN, and tests over the flow for when the sentence
   is set, cleared, and set to nothing. The scenario titles are test names.
3. **Does anything outside depend on it?** None. The durable spec gains two requirements
   with this change. No schema, no API, no stored format, no other consumer.

Level **L1**: the product's observable behavior changes, so the delta spec is the gate.

## Capabilities

**Modified** `game`: adds what the page says when a tap moves nothing, and that the
sentence changes nothing else.

## Impact

`BlzChess.Core`: the rules that decide the sentence, and the flow's memory of it.
`BlzChess.Web`: one call per tap and one more thing the status line can say.
`DESIGN.md`, `CHANGELOG.md`, and the spec follow. Tests in `tests/BlzChess.Core.Tests`.

## Out of scope

Explaining a drag that lands nowhere: the piece returning to its square is already an
answer, and a sentence on top of it would narrate the obvious. Explaining the computer's
moves, or a rule the game does not enforce because it does not exist (castling rights lost
for a reason the player missed). A sound, a toast, or anything that takes room from the
board.

## Approval

- Gate: L1 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-12-05
- Artifact: openspec/changes/02-say-why-a-move-was-refused/specs/game/spec.md sha256:a4bf850c3ebcc770f4b1e318c52974fe163697b63b9a24209cb60b7f5e13cf6e
- Artifact: openspec/changes/02-say-why-a-move-was-refused/proposal.md sha256:fd072af15463500dc23ef94032e6ef219cd811780dde420f49990750d032420e
- Words: "(none)"
