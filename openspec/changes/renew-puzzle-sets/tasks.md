# Tasks

## 1. The rules: a band can hold a set brought in

- [x] 1.1 `PuzzleSets` in `BlzChess.Core`: the set size, the band slugs, `PathOf(level, set)`, and
      `MostSets`. Verified by `PuzzleSetsTests`, 5 tests: the path for "Casual" set 2 is
      `puzzles/casual-set02.csv`, it is relative and holds no `?` or `#`, the six slugs match the
      six level names, and the carried set has no path of its own.
- [x] 1.2 `PuzzleDesk` keeps a band's pool, which is the carried set plus every set brought in
      during the visit, and counts the sets in hand. Verified by `PuzzleDeskTests`: a brought-in
      set's puzzle is offerable, and `Next()` still never repeats the puzzle on the board.
- [x] 1.3 `PuzzleDesk.RenewAsync(load)` scans from the next set upward, passes over a set whose
      puzzles are all solved, and reports `Brought`, `NothingMore`, or `Unreachable`. Verified by
      four scenario tests: the first unsolved set is brought; a solved set is passed over; a 404
      stops the scan; no answer stops it.
- [x] 1.4 A band with nothing more still offers its puzzles, and stops being asked: `NothingMore`
      stays set and `WantsAnotherSet` reads false. Verified by the scenario test, which also proves
      `Next()` still puts a puzzle on the board.

## 2. The data: the extra sets

- [x] 2.1 The dump is fetched into `.tmp/` and the build writes five sets per level:
      `node scripts/build-puzzles.mjs --from .tmp/lichess_db_puzzle.csv.zst --sets 5`, which read
      6,217,719 rows and wrote 1,800 carried puzzles plus 24 sets of 300. Verified by
      `sha256sum src/BlzChess.Web/Data/puzzles.csv` still reading
      `62eff2a4479c3d5495f399b47195a6be279af1fe8c3a83ed2cf2d106df606585`, which proves set 1 did
      not move, and by the six bands naming sets 1 to 5.
- [x] 2.2 `scripts/build-puzzles.mjs` gains `--sets` and `--packs`, chunking each band's rows by
      popularity and writing chunk 0 to the carried file and the rest to `wwwroot/puzzles/`.
      Verified by `node --test scripts/puzzle-sets.test.mjs`, 5 passed: one set writes nothing
      beside the app, three sets write two files named for the level, a short set is dropped, a
      rebuild removes what the previous one wrote, and a bad count is refused.
- [x] 2.3 Every shipped pack is held to the rules: it parses, holds 300 rows, sits inside its
      band, shares no id with another set, and is where the page looks for it. Verified by
      `PuzzlePackTests`, 5 tests against the real files embedded under their published names.
- [x] 2.4 `src/BlzChess.Web/Data/README.md` says what the sets are, how they are rebuilt, how many
      were written, and why a set is 300 or it does not ship. Verified by reading it against the
      build's own summary.

## 3. The page

- [x] 3.1 `HttpClient` is registered against the page's base address, and the loader turns a status
      into the three answers the rules expect. Verified in the browser at
      `http://127.0.0.1:5199/`: after opening a finished level and pressing "Next puzzle", the only
      request was `http://127.0.0.1:5199/puzzles/first-game-set02.csv`, with no query and no header.
- [x] 3.2 Asking for another puzzle at a level that still has an unsolved one sends nothing.
      Verified in the browser: after a reload, opening the puzzles recorded zero `puzzles/`
      requests, and the renewal happened only on the press at a finished level.
- [x] 3.3 The three sentences land in the two reserved rows. Verified in the browser: the legend
      read "Next puzzle brings in another set." at a finished level, then emptied when the set
      arrived; with the site killed under a loaded page, the status read "Another set needs a
      connection.", the legend kept "Every puzzle at this level is solved.", and the board still
      drew its 64 squares.
- [x] 3.4 A reload after renewing shows the carried set's finished level again. Verified in the
      browser: the reload offered the next set again and asked for nothing, and a second press
      brought set 2 in a second time.

## 4. Docs

- [x] 4.1 `README.md`: a level brings in another set when it is finished and the page is online,
      the carried set still works offline, and the credits name the published sets.
- [x] 4.2 `ARCHITECTURE.md`: the GitHub Pages edge now serves the app and its puzzle sets. One
      edge label, no new container.
- [x] 4.3 `REPO-FACTS.md` is left alone: its own rule wants two independent confirmations and this
      session has one. The provenance of the published sets is in `src/BlzChess.Web/Data/README.md`
      instead, which is where a rebuilt file is described.
- [x] 4.4 `CHANGELOG.md`: what the player can now do, under the existing `## Unreleased`.
- [x] 4.5 The threat model is in `threat-model.md`, and the design keeps its four answers: three
      outcomes from a request, a URL with nothing in it, and the service worker untouched.

## 5. Verify and land

- [x] 5.1 `bash scripts/verify.sh` passes on .NET 11: the invariants, the gate tests, the lint, the
      build with warnings as errors, and 211 tests passing in 0.5 s.
- [x] 5.2 `review-change` ran, including its security checklist. Two findings were fixed in this
      change: a second press while a set was on its way asked for the same set twice, and a level
      that had already been told there is nothing more re-asked on every press instead of offering
      its own puzzles. The second pass over the artifacts alone found the second one.
- [ ] 5.3 Archive, commit `feat` and `chore: archive`, push, watch CI, merge without squashing, push
      trunk.
