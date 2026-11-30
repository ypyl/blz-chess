# Tasks

## The type scale

- [x] 1.1 A coarse pointer gets one rem as the root size, declared after the viewport block
      that would otherwise win. Proved by 3.1 and 3.2.
- [x] 1.2 The controls grow to 48 pixels and the glyphs to 1.5rem with them. Proved by 3.1
      and 3.2.
- [x] 1.3 The shell's row gap and bottom padding give back the height the type took. Proved
      by 3.2.
- [x] 1.4 The block moves to the end of the stylesheet, where a later rule cannot undo it,
      with a comment saying why. Proved by reading the file.

## The record

- [x] 2.1 `DESIGN.md` states the phone's type size, the 48-pixel rule, and the reason it is
      pixels. Proved by reading the file.
- [x] 2.2 `CHANGELOG.md`'s unreleased entry carries the final numbers rather than the first
      ones. Proved by `bash scripts/verify.sh`.

## Prove it

- [x] 3.1 Measure on the Pixel 9a over USB with remote debugging: root font, every control,
      both glyphs, the board, and the page height against the window. Before: 12.8 root,
      12.8 labels, 44-pixel boxes, board 395, page 841 in 841. After: 16, 16, 48, and the
      board untouched.
- [x] 3.2 Measure in a browser at 320x568, 375x667, 390x844, 411x841, 844x390, and a
      tablet with a coarse pointer: every control at least 48 by 48, the board the size it
      was, and the page no taller than the window where it fitted before, which is 375 and
      up.
- [x] 3.3 `bash scripts/verify.sh`: every check passes, plus lint, build, and the tests.
- [x] 3.4 A screenshot of the phone's own screen, before and after, for the human.
