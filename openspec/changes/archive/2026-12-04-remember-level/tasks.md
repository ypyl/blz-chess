# Tasks

## 1. Core

- [x] 1.1 `Level.FromStored(string?)` answers the level whose index matches, and the weakest
      level for nothing, text, or an index off the ladder. Verified by a test named for
      "a level that cannot be read is not used", over null, an empty string, text, `0`, `-1`,
      `99`, and `4` answering "Casual".

## 2. Browser storage

- [x] 2.1 `wwwroot/js/prefs.js` reads and writes the level index under
      `blz-chess.level`, and swallows the exception a browser throws when storage is
      refused. Verified by `node --test scripts/prefs.test.mjs`: a round trip, the key, and
      "the game starts anyway when the browser refuses storage".
- [x] 2.2 `index.html` loads the shim beside the pointer script, so the service worker
      caches it with the rest of the site. Verified by the test asserting the script tag,
      and by `scripts/verify.sh` refusing an untracked file under `wwwroot`.

## 3. Page

- [x] 3.1 The page asks for the remembered level before it builds the flow, and starts the
      game there. Verified by a flow test named for "a reload starts at the level last
      chosen", and in the browser: choose "Club", reload, the level reads "Club".
- [x] 3.2 Choosing a level writes it, so the next visit starts there. Verified in the
      browser: choose "Learner", close the tab, open the page, the level reads "Learner".
- [x] 3.3 A game that was in progress is still gone after a reload, and only the level
      comes back. Verified by the test named for "a refresh loses the game".

## 4. Docs

- [x] 4.1 `CHANGELOG.md` says what a player can now do, under `## Unreleased`. Verified by
      reading it, and by `scripts/check-change.sh` finding the Unreleased heading.

## 5. Verify and land

- [x] 5.1 `bash scripts/verify.sh`, `node scripts/gate.mjs remember-level --verify`, and
      `review-change` with its security checklist, because this change touches what the
      browser stores.
- [x] 5.2 Archive, commit `feat` and `chore: archive`, push, watch the CI run, merge, push
      trunk.
