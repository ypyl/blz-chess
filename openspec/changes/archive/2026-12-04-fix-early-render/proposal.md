# Draw the page with its game already on it

L0

## Why

The published app opens on a board with "An unhandled error has occurred" across the
bottom of the page. The console names it: a `NullReferenceException` while rendering
`Play`, because the page waits for browser storage during initialization, and a component
that waits renders once before the wait ends. At that first render there is no game yet, so
reading the level off it throws. The board appears a moment later and the game plays, but
the error bar stays until a reload, so every visit to the deployed site is broken.

`dotnet run` never showed it. There the interop answer arrived before the component asked,
so the wait ended in the same tick and there was no first render to fail. The published
build is the one that decides, and it was never opened.

## What Changes

The level is read once at startup, before the app runs and before the page exists, and the
page builds its game from that value in an ordinary synchronous initialization. There is
no await in the page's initialization at all, so there is no render without a game: the
board is drawn once, at the remembered level, which is what the last change promised.

The storage calls move out of the page into the small class that owns them, so the page
does not talk to the browser about a preference.

The behavior in `openspec/specs/game/spec.md` does not move: the app still starts a game at
the level last chosen, "Random" when there is none, and still starts a game when the
browser refuses storage. The change makes the code do what the spec already says.

## Routing

0. **Observable behavior changes?** No requirement moves. The error bar goes away, which is
   the difference between the code and the spec it was approved against, not a new promise.
1. **Undoable in one commit?** Yes. One revert puts the read back inside the page.
2. **A machine can prove it correct?** Yes, and the check is the one that was missing:
   `scripts/boot.test.mjs` fails when the page initializes asynchronously, or when the
   stored level is not read before the host runs. The published build was also opened by
   hand before and after the fix: a `NullReferenceException` and a visible error bar before,
   a clean console and the remembered level on the first render after.
3. **Does anything outside depend on it?** No. `openspec/specs/game/spec.md` stays as it is,
   and no other project or consumer reads the page's initialization.

Level **L0**: it restores approved behavior, it is one commit to undo, nothing outside
depends on it, and the invariant is now machine-checked. No delta spec, no gate.

## Capabilities

None modified. The requirement "The app starts a game as soon as it loads", including its
scenarios "the app starts a game on load" and "the game starts anyway when the browser
refuses storage", is left intact and is what this change restores.

## Impact

`BlzChess.Web`: `Program.cs` reads the stored level before the host runs, the new
`LevelPreference` owns both storage calls and the fallback, and `Pages/Play.razor` builds its
game synchronously from it. `scripts/boot.test.mjs` and `scripts/verify.sh` carry the
invariant. `CONVENTIONS.md` and the escalations in `AGENTS.md` record what the incident
taught.

## Out of scope

What is remembered (still just the level), the storage key, and the behavior of a browser
that refuses storage. The published build was never in this change's scope either; it is
now part of how a boot-path change is checked.
