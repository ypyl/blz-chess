# Design

The behavior is the spec's. This file is where the version comes from, and why it comes
from there.

## Where the version comes from

`git describe --tags --always --dirty`, asked once per build. On a release tag it answers
with the tag, three commits later it appends the count and the short hash, and with
uncommitted work it appends `-dirty`. This repository has no tag yet, so today it answers
with the short hash alone, which is honest: there is no release to name.

The product prefix is trimmed where the version is produced, so the corner reads
`v0.1.0-3-ga1b2c3d` and not `blz-chess-v0.1.0-3-ga1b2c3d`. A build that cannot run git, a
source drop for example, produces `0.0.0-unknown`, so the page says it cannot name a
release instead of borrowing one.

Two alternatives were rejected:

- **A version file the release commit writes.** That is a third place the version lives,
  beside the tag and the changelog heading, and it goes stale the moment a commit lands on
  top of a release: the page would name a release it is no longer running. That is the one
  thing the label must never do, and it is the rule `AGENTS.md` already states, that the
  version belongs to a release and not to a commit.
- **Fetching it from somewhere at runtime.** The app has no server, and a file that had to
  be fresh on every visit could not be cached by the service worker that makes the app work
  offline, so it would be a request that is wrong exactly when it matters.

## How it reaches the page

The build target sets the assembly's informational version from what git answered, and
the layout reads that attribute off the assembly the browser is already running, so the
label cannot disagree with the code. Nothing is fetched, nothing is copied into the
published site, and the label updates with the app because it is part of it.

The published app is trimmed, which was the one real risk: an attribute that the linker
drops would show the fallback in production and the real version in a debug build. A
published build was loaded in a browser before the gate and read the label out of the
page, and it showed the commit. Reading an attribute through a statically typed
`GetCustomAttribute<T>` is a shape the trimmer understands, which is why it survives, and
the browser check is what proves it rather than a claim.

## Where it is drawn

Fixed to the bottom right of the window, outside the page's flow, in the muted grey of the
status line at the smallest size on the page's scale. Fixed rather than the last row of
the column: a row would be a fifth reserved line on a page whose height was already fought
over, and the corner is the one place the board never reaches. It takes no pointer events,
so it cannot swallow a drag that starts under it, and it cannot be selected, so a stray
click on the board cannot leave a selection behind.

It shows on every page the app renders, including the not-found page, because it is part
of the layout and not part of the game. The loading screen is the one page without it: the
runtime has not run yet, so there is no assembly to read, and a static guess there would
be the wrong version.

## Cost

One `git` process per build, about ten milliseconds, and git is already required to work
in this repository. No package, no new file in the published site, no request at runtime.

## What the deploy needs

The deploy workflow clones shallow by default, and a shallow clone cannot reach a tag, so
`git describe` would answer with the commit hash alone and the deployed page would never
name a release. That checkout is deep for this reason. The CI workflow is left shallow: it
publishes nothing and the hash is enough there.
