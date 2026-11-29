# Fit the page in the window again

L0

## Why

The legend added a row to the shell and nothing gave the space back. The page needed
822 pixels of height; the window in the report has 809, so the page scrolls by 13
pixels. What sits at the bottom is the legend's reserved line, which is empty while the
marks are off, so the scrollbar appears over nothing: a game page that scrolls reads as
if something is missing, and this is a window size where every other part of the page
already fits.

## What Changes

The space around the board, not the board. The shell's padding drops from 1.5rem and
2.5rem to 0.8rem and 1.2rem, which is 32 pixels, and the gap between its rows drops from
0.9rem to 0.7rem, which is 16 pixels over five gaps. 48 pixels in all.

| | before | after |
|---|---|---|
| board and shelves | 600 | 600 |
| padding and gaps | 222 | 174 |
| **shell height** | **822** | **774** |

The board stays 544 pixels. The three reserved lines (two shelves, the status, the
legend) keep their heights, because their job is to stop the board moving when a capture
or a verdict arrives, and that job is worth more than 60 pixels.

Below a window 776 pixels tall the page still scrolls, and that is deliberate: the
recorded decision is that the board keeps its size and the page scrolls rather than
handing the board a smaller square. The change moves that line down by 48 pixels, so a
laptop window, the one in the report, is now above it. It does not remove the line.

## Routing

0. **Observable behavior changes?** No. The same pieces, the same rows, in the same
   order, at the same board size. Two numbers change: the space above and below the
   rows. No requirement states a distance, and the one requirement about the board's
   place on the page, "The list and its value SHALL NOT change the board's place on the
   page or its size", holds before and after.
1. **Can it be undone easily?** Yes: two declarations in one stylesheet.
2. **Can a machine prove it?** Yes, and the proof existed before the edit: the page's
   `scrollHeight` against the window's `innerHeight`, measured in a browser at fixed
   window sizes. Before: 822 against 809, which is the defect. After: 774 against 809.
3. **Does anything outside depend on it?** No spec, no ADR, no contract.

Level **L0**: presentation, two values, reversible, and the difference is a number.

## Capability

`game` is untouched, so the change carries `skip_specs: true`. The requirement "The page
shows the pieces each side has taken" and "Each of the player's moves is marked with a
verdict" both still hold as written; neither says how far apart the rows sit.

## Assumptions

- The 48 pixels come out of the space around the rows rather than out of a row, so no
  reserved line and no piece shrinks.
- No media query. One set of numbers for every window is easier to keep true than two,
  and the tight end of the range is where the numbers now sit anyway.
