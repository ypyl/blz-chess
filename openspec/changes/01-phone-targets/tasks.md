# Tasks

## The stylesheet

- [x] 1.1 A 44-pixel box for the level list, both words, and both switches while the
      pointer is coarse. Proved by 3.1.
- [x] 1.2 Two header rows below 480 pixels of window width, the level list across the
      first and the actions under it. Proved by 3.1 and by looking at the page.
- [x] 1.3 The level list's arrow follows the middle of the list instead of a fixed
      pixel offset from the top, so the taller list keeps its arrow centred. Proved by
      looking at the list at 390x844.
- [x] 1.4 The square switches' glyph grows with its box. Proved by looking at the header
      at 390x844.

## The record

- [x] 2.1 `DESIGN.md` states the 44-pixel rule, that it is in pixels on purpose, and the
      two-row header. Proved by reading the file.
- [x] 2.2 `CHANGELOG.md` says what a player can now do, under `## Unreleased`. Proved by
      `bash scripts/verify.sh`.

## Prove it

- [x] 3.1 Measure every header control in a browser at 320x568, 375x667, 390x844,
      412x915, and 844x390 with a coarse pointer: each control at least 44 by 44, the
      board the size it was, and the page's height against the window's no worse than
      before. Proved by the numbers in `proposal.md`.
