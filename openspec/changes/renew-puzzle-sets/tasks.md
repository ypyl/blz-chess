# Tasks

## 1. The rules: a band can hold a set brought in

- [ ] 1.1 `PuzzleSets` in `BlzChess.Core`: the set size, the band slugs, `PathOf(level, set)`, and
      `MostSets`. Verified by `PuzzleSetsTests`: the path for "Casual" set 2 is
      `puzzles/casual-set02.csv`, it is relative, it holds no `?`, and the six slugs match the six
      level names.
- [ ] 1.2 `PuzzleDesk` keeps a band's pool, which is the embedded set plus every set brought in
      during the visit, and counts the sets in hand. Verified by `PuzzleDeskTests`: a brought-in
      set's puzzle is offerable, and `Next()` still never repeats the puzzle on the board.
- [ ] 1.3 `PuzzleDesk.RenewAsync(load)` scans from the next set upward, adds a fully solved set and
      carries on, and reports `Brought`, `NothingMore`, or `Unreachable`. Verified by four tests,
      one per scenario: the first unsolved set is brought; a solved set is passed over; a 404 stops
      the scan; no answer stops it.
- [ ] 1.4 A band with nothing more still offers its puzzles and still says it is finished. Verified
      by the renamed test whose name is the scenario title.

## 2. The data: the extra sets

- [ ] 2.1 The dump is fetched into `.tmp/` and the build writes five sets per level:
      `curl -LO https://database.lichess.org/lichess_db_puzzle.csv.zst` then
      `node scripts/build-puzzles.mjs --from .tmp/lichess_db_puzzle.csv.zst --sets 5`. Verified by
      the script's own summary naming a count per band, and by
      `sha256sum src/BlzChess.Web/Data/puzzles.csv` still reading
      `62eff2a4479c3d5495f399b47195a6be279af1fe8c3a83ed2cf2d106df606585`, which proves set 1 did
      not move.
- [ ] 2.2 `scripts/build-puzzles.mjs` gains `--sets`, chunking each band's rows by popularity and
      writing chunk 0 to the embedded file and the rest to `src/BlzChess.Web/wwwroot/puzzles/`.
      Verified by `node --test scripts/puzzles.test.mjs`, which gains a case for one set and one for
      several, driven by a fixture dump rather than the real one.
- [ ] 2.3 Every shipped pack is held to the slice's rules: it parses, holds 300 rows, sits inside
      its band, and shares no id with another pack. Verified by the embedded-resource test in
      `PuzzleSliceTests`, which globs `wwwroot/puzzles/*.csv` and needs no test for a level that got
      no extra set.
- [ ] 2.4 `src/BlzChess.Web/Data/README.md` says what the extra sets are, how they are rebuilt, and
      how many were written. Verified by reading it against the output of 2.1.

## 3. The page

- [ ] 3.1 `HttpClient` is registered against the page's base address, and the loader turns a status
      into the three answers the rules expect: 2xx with rows, 404 or 410, anything else. Verified in
      the browser: the request in the network panel is `puzzles/casual-set02.csv` under the app's
      own path, with no query and no cookie, and the puzzle arrives.
- [ ] 3.2 Asking for another puzzle at a finished level renews; asking at a level that still has an
      unsolved puzzle sends nothing. Verified in the browser with the network panel open across
      both cases, and by the counting-loader test in 1.3.
- [ ] 3.3 The three sentences land in the two reserved rows: the legend row offers the next set, the
      status row says "Looking for another set…" and then "Another set needs a connection." when
      the loader is offline. Verified in the browser by blocking the file's URL in the dev tools.
- [ ] 3.4 A reload after renewing shows the embedded set's finished level again, not the set
      brought in the visit before. Verified in the browser: reload at a finished level, and the
      legend row offers the next set again.

## 4. Docs

- [ ] 4.1 `README.md`: a level brings in another set when it is finished and the page is online,
      and the puzzles the app carries still work offline.
- [ ] 4.2 `ARCHITECTURE.md`: the GitHub Pages edge now serves the app and its puzzle sets. One edge
      label, no new container.
- [ ] 4.3 `REPO-FACTS.md`: the deploy publishes `wwwroot/puzzles/` with the app, and the sets are
      rebuilt only by hand.
- [ ] 4.4 `CHANGELOG.md`: what the player can now do, under the existing `## Unreleased`.
- [ ] 4.5 `THREAT-MODEL` result is in this folder and nothing in the design contradicts it.

## 5. Verify and land

- [ ] 5.1 `bash scripts/verify.sh` passes: the invariants, the gate tests, the lint, the build
      with warnings as errors, and the tests.
- [ ] 5.2 `review-change`, including its security checklist, since this change touches input from
      the network and a new request path.
- [ ] 5.3 Archive, commit `feat` and `chore: archive`, push, watch CI, merge without squashing, push
      trunk.
