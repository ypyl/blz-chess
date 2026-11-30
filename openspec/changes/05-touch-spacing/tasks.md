# Tasks

## The spacing

- [x] 1.1 On a coarse pointer the actions and the header's two rows are 8 pixels apart.
      Proved by 3.1.
- [x] 1.2 The buttons stay 48 pixels and the actions still fit one row at 320 pixels of
      width. Proved by 3.1.

## The link

- [x] 2.1 The not-found page's link has a 48-pixel box with its text centred. Proved by 3.2.

## The record

- [x] 2.2 `DESIGN.md` records the 8-pixel rule beside the 48-pixel one, and the board square
      limit. Proved by reading the file.
- [x] 2.3 `CHANGELOG.md` needs no new entry: the page's controls are the same size, and the
      release notes already say "big enough for a thumb". Proved by `bash scripts/verify.sh`.

## Prove it

- [x] 3.1 Measure the action gap, the row gap, the number of action rows, and every control's
      box in a browser with a coarse pointer at 320x568, 375x667, 390x844, and 411x841: gaps 8,
      controls 48 or more, one action row.
- [x] 3.2 Measure the not-found page's link: 48 tall, text centred, and nothing else on the
      page moved.
- [x] 3.3 `bash scripts/verify.sh`: every check passes, plus lint, build, and the tests.
