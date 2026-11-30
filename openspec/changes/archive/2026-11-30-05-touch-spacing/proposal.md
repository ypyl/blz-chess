# Space the controls the way Google asks, and give the one link a box

L0

## Why

Google's web guidance, read on 2026-11-30:

- **Accessible tap targets** (web.dev): a recommended minimum of about 48 device-independent
  pixels, because 48 by 48 is about 9 millimetres, the size of a finger pad; targets should
  be spaced about 8 pixels apart, and the media query that should trigger a bigger target is
  `pointer: coarse`.
- **Tap targets audit** (Chrome Lighthouse): "Tap targets that are 48 px by 48 px never fail
  the audit", and 8 pixels between targets is a good starting point.
- **Touch target size** (Android accessibility): at least 48 by 48 dp, "separated by 8dp of
  space or more", "the recommended target size for touchscreen objects is 7-10mm", and the
  touch target may extend beyond the visual bounds, so padding counts.
- **Material 3 type scale**: body large 16, body medium 14, body small 12, button labels at
  label large 14.

Measured against that on the live site at 390x844 with a coarse pointer:

| | Google | this page | |
|---|---|---|---|
| control size | 48 by 48 | 48 by 48 | ok |
| spacing between controls | about 8 | 6.4 | short |
| spacing between the header's two rows | about 8 | 7.2 | short |
| body text | 16 | 16 | ok |
| header labels | 14 (label large) | 16 | ok, one step larger |
| smallest text, legend and version | 12 (body small) | 12.8 | ok |
| the not-found page's only link | 48 tall | 18 tall | short |
| board square | 48 | 46.8 at this width, 49.4 on the Pixel | physical limit, see below |

The two spacing numbers are under the recommended 8, and the link on the not-found page is a
text box 18 pixels tall, 374 wide. Fixing the first is one declaration; the second is one
rule on one element.

A board square cannot be 48 on a narrow phone: eight of them at 48 need 384 pixels and the
board is the width of the screen, 374 at this size. The squares are also adjacent, with no
room to separate them, which is the case Google names when it says very small and
close-together targets cannot be expanded without overlapping. That is a physical limit,
recorded here rather than fixed. At 411, the phone this was measured on, a square is 49.4.

## What Changes

On a coarse pointer, the gap between the header's actions and between its two rows becomes 8
pixels, so every pair of controls is spaced the way Google asks. The buttons stay 48, and the
row still fits one line at 320 pixels of width.

The not-found page's link gets a 48-pixel box, centred on its text, so the one control on that
page is the same size as the ones in the header.

Nothing else moves: no requirement names a gap or a link's height, the game page is unchanged
apart from 1.6 pixels more space between four buttons, and the board is untouched.

## Routing

0. **Observable behavior changes?** No requirement moves. One gap, one link's box.
1. **Can it be undone easily?** Yes: two declarations in the coarse-pointer block and one
   rule beside it.
2. **Can a machine prove it?** Yes: the computed gap, the number of action rows, and the
   link's box, measured in a browser with a coarse pointer at 320, 375, 390, and 411 pixels
   of width. Before: 6.4, 7.2, and an 18-pixel link. After: 8, 8, and 48.
3. **Does anything outside depend on it?** No spec, no ADR, no contract.

Level **L0**: spacing and one link's padding, reversible, and measured.

## Capability

`game` is untouched, so the change carries `skip_specs: true`. Every requirement holds: same
controls, same places, same words, same board.

## Goal

Fifth child of `handheld-app`, after `04-phone-type-scale`. It closes the gap between what the
page does and the guidance it was measured against.

## Assumptions

- 8 pixels in pixels, not rem, for the same reason the target size is: Google's number is a
  distance a finger needs, not a type size, and at 12.8-pixel text 0.5rem would be 6.4.
- The board's squares stay as they are. Eight of them at 48 do not fit a 374-pixel screen, and
  a chessboard whose squares are separated would not be a chessboard.
