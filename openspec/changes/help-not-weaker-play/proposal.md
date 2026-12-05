# Help by giving the move back, not by playing worse

L2

## Why

The child-mode work shipped two things: the weakest level became "First game", which shows
hints, refuses to grade, and offers the last move back when a real piece is taken; and every
level now says why a refused tap moved nothing. The one item still open from that survey is
a gentle opponent, one that declines a capture it could take.

It was left open rather than built, and an open decision is the kind that gets built by
accident later. The engine shim is ours, Stockfish accepts a search restricted to
`searchmoves`, and the change would be small. Without a record, the next person to notice
that a child loses their queen on move six will build it in an afternoon.

This change records the decision instead of the feature: `adr/0002-help-by-taking-back.md`.

## What Changes

Nothing the player can see. The ADR says how the app helps, forbids restricting or
replacing the engine's move to make a level feel kinder, and gives the reasons. It is the
durable answer to "should the opponent go easy on a child", which has now been asked
twice.

The requirement this work leaves intact is **The computer answers at the chosen level**:
the computer still moves with Stockfish after every player move, and its strength still
follows the level chosen. No delta spec is written, because no behavior moves.

## Routing

0. **Observable behavior changes?** No. The ADR records a decision and constrains future
   changes. Nothing the player can see, read, or store moves.
1. **Undoable in one commit?** Yes, and there is nothing to undo: one file added, one row of
   an index, no code and no data.
2. **A machine can prove it correct?** No, and that is the point of the gate: a decision is
   judged by a person. What a machine can do is prove nothing else moved, which
   `scripts/verify.sh` and `scripts/check-change.sh` do, and this change carries no code for
   them to disagree with.
3. **Does anything outside depend on it?** `adr/README.md` lists it, and every future change
   to a level now has to argue against it. That is the dependency.

Level **L2**: no behavior moves, but the decision fixes what a level may do, which is a
capability boundary. L0 would let an agent settle a product question silently, and this is
exactly the question the human has to settle. The gate is the ADR:

```
node scripts/gate.mjs help-not-weaker-play --gate adr
```

There is no spec gate: `skip_specs: true`, because no requirement changes.

## Capabilities

None modified. `game` keeps **The computer answers at the chosen level** exactly as it is:
the ADR says what the engine may be asked to do, not what the spec promises.

## Impact

`adr/0002-help-by-taking-back.md` and its row in `adr/README.md`. No code, no spec, no
configuration, and no `CHANGELOG.md` entry, because a decision is not something a player
can notice.

## Out of scope

Any change to the engine, the shim, the level settings, the hint, the verdicts, or the
take-back. If the decision turns out to be wrong, a new ADR supersedes it and links both,
and the change that needs it carries that ADR.

## Approval

- Gate: L2 ADR
- Approved by: Yauhen Pyl
- Approved at: 2026-12-05
- Artifact: adr/0002-help-by-taking-back.md sha256:8e22af30db880973e93aab8539f87fd0fdd672e519b23794ddede4ec1642445d
- Artifact: openspec/changes/help-not-weaker-play/proposal.md sha256:6ab25479b7f45c2a34665d4a138df5fce91ab2a7317441d8ba93ecbd6a24ef4f
- Words: "(none)"
