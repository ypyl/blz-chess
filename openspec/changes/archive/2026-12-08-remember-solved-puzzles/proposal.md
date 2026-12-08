# Remember which puzzles were solved

L2

## Why

A solved puzzle is gone with the tab. The next visit offers puzzles the player has already
done, with no sign that they were done, and a band that has been finished looks exactly like a
band that has not been started. A mark is the one thing a puzzle set is expected to carry, and
the app currently has nowhere to put one.

The promise in the way is deliberate: the app keeps one thing between visits, the level. So
this is a promise change before it is a feature, and the decision is recorded in
`adr/0005-remember-solved-puzzles.md`: keep the solved puzzle ids, and nothing that looks like a
score.

## What Changes

The puzzles now carry a mark: a puzzle the player has solved is not offered again while its
band has unsolved puzzles left, and when a band is finished the page says so and keeps offering
them rather than becoming a dead end. The ids are kept in the visitor's browser beside the
level, capped well past the size of the slice, and sent nowhere.

No count, no streak, no rating, and nothing about the player. A browser that refuses storage
loses the marks and keeps the puzzles.

The `game` requirement that nothing leaves the browser changes in one sentence: two things are
kept, not one.

## Routing

0. **Observable behavior changes?** Yes. A solved puzzle stops being offered, a finished band
   says so, and the browser keeps a second thing.
1. **Undoable in one commit?** Yes. Reverting removes the second key; browsers that hold it
   keep an unread key, which costs bytes and nothing else. No data is migrated and nothing is
   published.
2. **A machine can prove it?** Yes: the picking rule and the finished-band rule are in
   `BlzChess.Core` and tested, and the storage shim is the one the level already uses, with a
   node test for reading, writing, refusing, and the cap.
3. **Does anything outside depend on it?** The `game` spec's storage requirement and the
   product statement are the contract, and both ship with this change. The browser's storage
   key is written by this app only.

Level **L2**: a stored-data contract changes, so a decision is gated before the behavior. There
is no delta spec for the decision; the spec gate is the storage requirement and the puzzle
rules.

```
node scripts/gate.mjs remember-solved-puzzles --gate adr
node scripts/gate.mjs remember-solved-puzzles --gate spec
```

## Capabilities

**Modified** `game`: the "Nothing leaves the browser" requirement says the level and the solved
puzzle ids are kept, and still nothing else.

**Modified** `puzzles`: a solved puzzle is not offered again, and a finished band says so.

## Impact

`BlzChess.Core`: the picking rule prefers an unsolved puzzle and can report a finished band.
`BlzChess.Web`: the storage shim grows a second key, the page reads it when the puzzles are
first opened and writes a puzzle's id when it is solved. `DESIGN.md`, `README.md`,
`CHANGELOG.md`, `adr/`, and the two specs. Tests in `tests/BlzChess.Core.Tests` and
`scripts/prefs.test.mjs`.

## Out of scope

A count of solved puzzles on the page, a streak, a rating, and any mark that a solved puzzle
carries when it is shown again after its band is finished. Downloading more puzzles, from any
host: the slice is rebuilt and shipped rather than fetched.

## Approval

- Gate: L2 ADR
- Approved by: Yauhen Pyl
- Approved at: 2026-12-08
- Artifact: adr/0005-remember-solved-puzzles.md sha256:6f14de0abfd35fbff7d6731c4b9b2344a5737dde4ff8a9157724eac5450d90ff
- Artifact: openspec/changes/remember-solved-puzzles/proposal.md sha256:2cabdd38787028a5f04526ebd57830e4b2303080741c7825cad01fa9efd821b3
- Words: "(none)"

## Approval

- Gate: L2 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-12-08
- Artifact: openspec/changes/remember-solved-puzzles/specs/game/spec.md sha256:2aac6af074a93692d96ca3bd25668a84011173b7b7b46445897761f411292446
- Artifact: openspec/changes/remember-solved-puzzles/specs/puzzles/spec.md sha256:7c469a777016bbd431eae6bd607ff74d8b4aad5a28d29b99f94a57fa6f37a6e9
- Artifact: openspec/changes/remember-solved-puzzles/proposal.md sha256:2cabdd38787028a5f04526ebd57830e4b2303080741c7825cad01fa9efd821b3
- Words: "(none)"
