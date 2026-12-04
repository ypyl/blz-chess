# Remember the level the player chose

L1

## Why

Every visit opens at "Random". A player who picked "Club" or "Learner" picks it again the
next time they open the app, every time, and changing it is the first thing they do. The
level is a preference about who the person wants to play, not a fact about the game in
progress, so losing it with the tab is the app forgetting something it was told.

## What Changes

The page remembers the level the player last chose and opens the next game at it, so a
reload, a cold start, and a return the next day all meet the same opponent. With nothing
remembered, the app opens at "Random" exactly as it does today.

The remembered level is the player's choice and nothing else: not the game, not the
position, not the switches. It is kept in the browser, and a browser that refuses storage
still plays at "Random" instead of failing to start.

## Routing

0. **Observable behavior changes?** Yes. The app opens at the level last chosen instead of
   always at the weakest.
1. **Undoable in one commit?** Yes. A revert removes two call sites and one browser file;
   a key left behind by the newer build is ignored by the older one.
2. **A machine can prove it correct?** Yes. Reading a stored level back is a unit test
   (a level on the ladder, a missing value, nonsense, an index off the ladder), a flow test
   starts a game at the level that came back from storage, and the browser shim has a node
   test for a round trip and for storage that refuses to answer.
3. **Does anything outside depend on it?** `openspec/specs/game/spec.md`: the start-on-load
   requirement moves, and the privacy requirement says what is kept across a refresh.

Level **L1**: the product's observable behavior changes, so the delta spec is the gate. It
is not L2: no dependency, no new service, no schema, no new party. The only data is one
integer in the visitor's own browser, on the visitor's own disk, which the app could drop
at any time and the fallback already treats as absent.

## Capabilities

**Modified** `game`: the start-on-load requirement opens at the remembered level, and the
privacy requirement names the level as the one thing kept in the browser.

## Impact

`BlzChess.Core`: the level ladder learns to read a level index back from a stored value,
with the weakest level as the answer for anything it cannot read.
`BlzChess.Web`: the page starts its game at the remembered level and writes the new one
when the player picks it, through a small browser-storage file the page loads beside the
pointer one. Tests, the changelog, and the spec follow.

## Out of scope

Remembering the game itself, the hints and marks switches, a settings screen, and syncing
anything between browsers or devices. The weakest level stays the first-run opponent
because the app cannot know who is arriving.

## Approval

- Gate: L1 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-12-04
- Artifact: openspec/changes/remember-level/specs/game/spec.md sha256:22061bf378c3b36a610e1d17f86de2c7bc0026f9ed7f130ee7b5f3cdd68959d9
- Artifact: openspec/changes/remember-level/proposal.md sha256:ee05a830c41169c9b214f7aa54a4a34c1b598299fef8f0a228b4a3fed2fe011f
- Words: "(none)"
