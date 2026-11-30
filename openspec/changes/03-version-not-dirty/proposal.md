# A deployed build does not call itself dirty

L0

## Why

`02-version-label` names the build with `git describe --tags --always --dirty`, and the
deploy workflow rewrites the shell's base path with `sed` before it publishes, because a
file edited after publish cannot match the hash the service worker records. The rewrite
leaves a tracked file modified, so `--dirty` fires on every deploy.

Seen live: the site serving the merge of that change shows `224bbfa-dirty`. The marker is
true in the narrow sense and useless in practice, because it is on every build a player
will ever see. A label that always says dirty teaches whoever reads it to ignore it, which
is the opposite of what the corner is for.

## What Changes

One flag. The build asks git for the description of the commit and no longer asks whether
the working tree has uncommitted changes, so a deployed build names its commit and says
nothing else. The label still names the release when the build is on a release tag and
still adds the commits and the short hash when it is past one, which is what the
requirement asks for.

Nothing a requirement states moves: the spec's two requirements are about the label
naming the build and staying out of the way, and neither mentions a dirty marker. The
marker was an extra this change removes.

## Routing

0. **Observable behavior changes?** No requirement moves. The label keeps its place, its
   look, and its content apart from a suffix that is present on every deploy.
1. **Can it be undone easily?** Yes: one flag in one command, and the same flag in the
   check that mirrors it.
2. **Can a machine prove it?** Yes: the check compares the built app with the description
   git gives, using the same command, so the two cannot drift. Locally, a build from a
   tree with an uncommitted change no longer carries a marker, which is the case that was
   wrong on the live site.
3. **Does anything outside depend on it?** No spec requirement, no ADR, no contract.

Level **L0**: one flag, reversible, no requirement moves, and the proof is the check that
already exists.

## Capability

`game` is untouched, so the change carries `skip_specs: true`. "The page names the build it
came from" holds as written: the version still names the commit, and no scenario mentions
a dirty marker.

## Goal

Third child of `handheld-app`, after `02-version-label`, which it corrects. It is a
follow-up rather than a rework of that change: the archive of `02-version-label` is the
record of what was approved, and this is a defect found after it landed, on the site the
deploy published.

## Assumptions

- Dropping the marker, rather than teaching the deploy to leave the tree clean. The deploy
  rewrites a tracked file on purpose and the version does not need to know about it, so the
  smaller fix is to stop asking.
