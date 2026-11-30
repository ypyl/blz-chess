# A phone gets a phone's type size

L0

## Why

Measured on a real Pixel 9a over USB, with remote debugging, on the live site: the CSS
viewport is 411 by 841, the pointer is coarse, and the root font is 12.8 pixels. The level
list is 395 by 44, both switches are 44 by 44, and the words are 55.7 and 67.1 wide by 44
tall, which meets the 44-pixel floor. The labels inside them are 12.8 pixels and the glyphs
17.3, beside a board of 395.

So the boxes are finger-sized and the page still reads as small, which is the report: 44
pixels around a 12.8-pixel word is a big empty button, not a big button. The type scale is
the cause. It is derived from the board's width, `clamp(0.8rem, 96vw / 34, 1rem)`, so on
every phone narrow enough for the board to be the width of the screen it sits on its
0.8rem floor. That floor was chosen to keep type readable on a very narrow window, and on a
phone it is what makes the whole page look miniature.

## What Changes

On a coarse pointer the page uses the full type size, one rem, instead of the proportional
scale. Everything the type scale sizes grows by a quarter: the words (12.8 to 16), the
glyphs (17.3 to 24), the status line, the legend, the shelves, the gaps. The board does not
grow, because it is sized from the window and not from the type.

The controls grow with the words: 44 to 48 pixels, which is one square of the board on the
phone measured and the number Android asks for. 48 is written in pixels for the same reason
44 was: a finger is not a type size.

The gap between the shell's rows and its bottom padding give back the height the bigger
type takes: 8.8 pixels between rows instead of 11.2, and 16 pixels of bottom padding instead
of 19.2. Measured with the change: a 375x667 phone still holds its whole height (654 of 667)
and so does every size above it, which is where the page fitted before. A 320x568 phone now
scrolls 34 pixels where it fitted by 2, and that is the trade the recorded decision already
made: the board keeps its size and a short window scrolls.

## Routing

0. **Observable behavior changes?** No requirement moves. Same controls, same places, same
   words, at sizes a phone can read. No requirement names a size, a font, or a gap.
1. **Can it be undone easily?** Yes: one media block in one stylesheet, and the notes that
   describe it.
2. **Can a machine prove it?** Yes: the same measurement as before, taken on the phone in
   the report through remote debugging (root font, control boxes, glyph boxes, board box,
   page height against the window), and at the emulated sizes the earlier changes used.
   Before: root 12.8, labels 12.8, 44-pixel boxes. After: root 16, labels 16, 48-pixel
   boxes, with the board unchanged and the page still whole.
3. **Does anything outside depend on it?** No spec, no ADR, no contract.

Level **L0**: presentation, one media block, reversible, and the difference is measurable.

## Capability

`game` is untouched, so the change carries `skip_specs: true`. Every requirement holds as
written: the controls are the same, the board is the same size, and the shell still keeps
its own height.

## Goal

Fourth child of `handheld-app`. `01-phone-targets` made the boxes finger-sized; this makes
what is inside them readable, on the phone its author tested it on.

## Assumptions

- One rem on a coarse pointer, not a bigger floor: the proportional scale exists so type
  keeps its proportion with the board on a narrow *window*, and a phone is not a narrow
  window. A tablet is already at one rem, so nothing above a phone changes.
- 48 pixels, not 44. A board square is 49.4 pixels on the phone measured, and 48 is what
  Android's own controls use, so a control is at least a square of the board.
- The shelves stay at 2.25rem. They grow with the type, which is wanted: a taken piece was
  the smallest thing on the page.
