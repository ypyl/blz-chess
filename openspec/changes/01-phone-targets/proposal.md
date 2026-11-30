# The controls fit a thumb

L0

## Why

On a phone the header's controls are sized from the page's type scale, and that scale
sits at its floor from 320 to 453 pixels of window width. The root font is then 12.8
pixels, so the two switches come out 32 pixels square and the level list 25.6 pixels
tall. Measured in a browser with a coarse pointer at 375x667, 390x844, and 412x915, the
three sizes agree: 32, 32, and 25.6.

A thumb covers about 9 millimetres. Apple asks for 44 points and Android for 48. The
board already gives 45 pixels a square on the narrowest of those phones, so the board is
not the problem: the header is the only part of the page a finger has to find, and it is
the part under the floor.

No requirement names a size, so nothing a spec promises moves. This is the same controls
in a bigger box, and it is the defect that makes the app tiring to use one-handed.

## What Changes

Every control a thumb has to hit gets a 44-pixel box while the pointer is coarse: the
level list, the two switches, and the two words. 44 pixels is written in pixels and not
in rem, because it is a finger's size and not a type size. It is the one measurement in
the stylesheet that does not scale with the page, and it says so where it is written. The
glyph inside a square switch grows with its box, from 14.7 to 17.3 pixels, so a 44-pixel
button does not read as an empty one.

Below 480 pixels of window width the header takes two rows: the level list across the
first, the actions under it and to the right. One row cannot hold a 44-pixel level list
beside four 44-pixel actions at that width, and squeezing them back under a finger's size
is the defect. The loading screen's placeholder controls carry the same classes, so they
take the same rows and the board does not move when the app takes over.

The board keeps its size. The shell is centred and the extra row comes out of the space
the page had: the page still holds its whole height at every phone size measured, and it
scrolls only where it already scrolled.

| at 390x844 | before | after |
|---|---|---|
| level list | 86.1 x 25.6 | 374.4 x 44 |
| Hints, Marks | 32 x 32 | 44 x 44 |
| Undo | 53.1 x 32 | 56.9 x 44 |
| Restart | 63.7 x 32 | 67.6 x 44 |
| header | one row, 32 tall | two rows, 93.8 tall |
| shell height | 571.4 | 633.2 |
| board | 374.4 | 374.4 |

The page still holds its whole height at 320x568, 375x667, 390x844, and 412x915, where
it held it before. A landscape phone scrolls, as it did before: the board keeps its size
and the page scrolls, which is the recorded decision for a short window.

## Routing

0. **Observable behavior changes?** No. Every control is where it was and does what it
   did, at the same level and the same wording. No requirement states a size, so nothing
   the spec promises moves.
1. **Can it be undone easily?** Yes: one media block, and two more declarations, in one
   stylesheet, plus a note in `DESIGN.md`.
2. **Can a machine prove it?** Yes, and the proof exists before the edit: the box of every
   control in the header, measured in a browser at five window sizes with a coarse
   pointer, and the page's height against the window's. Before: 25.6 and 32 against a 44
   floor. After: every control at 44 or more, and the page still whole.
3. **Does anything outside depend on it?** No spec, no ADR, no contract document.

Level **L0**: presentation, one stylesheet, reversible, and the difference is a number.

## Capability

`game` is untouched, so the change carries `skip_specs: true`. "The player moves pieces
on the board" holds: both ways of moving are the same, and the board grew no smaller.

## Goal

First of the two changes in `handheld-app`. This one is the page a thumb can drive; the
second, `02-version-label`, adds the version in the corner and ships after it. They share
the page and nothing else, and each is valid on its own.

## Assumptions

- 44 pixels, not Android's 48. 44 is the smaller of the two platform numbers and the
  board already sits at 45, so the header joins the page rather than setting a new scale.
  Revisit if a phone with a coarse pointer ever gets a 48-pixel rule from the platform.
- The pointer decides the target size and the window width decides the layout. A narrow
  desktop window gets two rows with mouse-sized controls, which is harmless; a tablet
  gets one row with finger-sized controls, which is the case that matters.
- The sizes are in pixels in this one place. `DESIGN.md` records why, so the next person
  to make the whole page scale does not "fix" it back into rem.
