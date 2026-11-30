# The page names the build it came from

L1

## Why

Nothing on the page says which build it is. The app updates itself in the background, so
two people can be playing the same release with different fixes in it, and the first
question anyone with a problem is asked, which version are you on, has no answer on the
page. The tag is the only place a version exists here, and a tag cannot be read on a
phone.

Measured on a published build of the current trunk: the page shows the board, the two
shelves, the status line, and the legend, and nothing that identifies the build.

## What Changes

The page names the build it came from, in the bottom right corner, in the muted grey the
status line already uses. The name is the release when the build is exactly a release, and
the release plus what came after it when the build is newer than one, so two builds of the
same release do not look identical. A build that cannot read a release says so instead of
naming one it cannot know.

Nothing about the game moves. The name takes no click or tap, sits out of the page's flow,
and leaves the board's size and its place on the page exactly as they were.

## Routing

0. **Observable behavior changes?** Yes. Every page the app serves gains a visible answer
   to "which build is this". No requirement covers that today, so this change writes the
   one that does.
1. **Can it be undone easily?** Yes: one commit, no data, nothing the app has published
   and cannot retract.
2. **Can a machine prove it?** Yes, and the check exists as part of this change: the
   built app carries the version git reports for the commit, and the shell shows that
   value in a corner it cannot be clicked out of. Publishing was the real risk, since the
   published app is trimmed, so a published build was loaded in a browser before the gate
   and read the label out of the page. It showed `7853d28-dirty`, which is what git
   describes for that commit.
3. **Does anything outside depend on it?** No. The tag convention is in `AGENTS.md` and
   does not change; there is no schema, no ADR, and no published contract.

Level **L1**: behavior a product owner decides, small, reversible, and provable.

## Capability

`game` gains one requirement: "The page names the build it came from". Nothing else in the
spec moves.

## Goal

Second and last child of `handheld-app`, after `01-phone-targets`, which landed the
thumb-sized header. The two share the page and nothing else, and each is valid alone.

## Impact

- `openspec/specs/game/spec.md`: two added requirements, one scenario each.
- `design.md`: where the version comes from, and why not from anywhere else.
- The web project: one build target, one element in the layout, one rule in the
  stylesheet.
- `scripts/version.test.mjs`, run by `scripts/verify.sh`: the check.
- `DESIGN.md` and `CHANGELOG.md`: the look, and what a player can now see.

## Approval

- Gate: L1 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-11-30
- Artifact: openspec/changes/02-version-label/specs/game/spec.md sha256:83d6a9e737b254bc9bb2db5eb087588b7a265f85422d844f4c78e80ecb09740d
- Artifact: openspec/changes/02-version-label/proposal.md sha256:89a01b41f407b9735f8a31838c3d74cb33fcb43e6f00cfcd3e644de9b45b31b5
- Words: "(none)"
