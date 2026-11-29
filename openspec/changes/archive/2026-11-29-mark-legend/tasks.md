# Tasks

## 1. The words

- [x] 1.1 The four verdicts get their words, in Core beside the grader: best, good, dubious,
      bad. Verified by `dotnet test`.
- [x] 1.2 Tests: every verdict has a word, and no two share one. The two scenario titles.
- [x] 1.3 The mark's picture moves into one component used both on the square and in the
      explanation, so the two cannot drift apart. Verified by the mark still appearing on
      the square in a browser, and by one place in the tree holding the four glyphs.

## 2. The line

- [x] 2.1 A line under the status saying what each mark means, filled while the marks are
      on and empty while they are off. Verified in a browser.
- [x] 2.2 The line's height reserved whether or not it holds anything, so turning the marks
      switch on cannot move the board. Verified by measuring the board's position before and
      after the switch goes on, as the trays were.
- [x] 2.3 The words are text a screen reader reads; the glyphs beside them stay decorative,
      and a hidden lead-in says what the four words are about. Verified by reading the
      accessible name of the line in the browser.
- [x] 2.4 `DESIGN.md` gains the line and its reserved height. Verified by reading it back.

## 3. Verify and land

- [x] 3.1 390x844 and 1280x800: the header, the board, and the new line fit, with the board
      keeping its size. The numbers go in the results.
- [x] 3.2 `bash scripts/verify.sh`, with the commands and results recorded below.
- [x] 3.3 `CHANGELOG.md` gains the user-facing line under `## Unreleased`.
- [x] 3.4 `review-change`, then `feat`, `chore: archive`, merge `--no-ff`, push, `ci` green.

## Results

- `bash scripts/verify.sh`: `dotnet format --verify-no-changes --no-restore` clean,
  `dotnet build --no-restore -warnaserror` clean, `dotnet test --no-build` 119 passed.
  Invariants: 56 durable scenario titles have a test, 5 shortcut markers carry a trigger, the
  taken piece reaches 17.9:1 on its shelf, and the four marks 9.9:1, 6.2:1, 6.5:1 and 5.0:1.
- 1280x800: the legend row is 21px tall and one row, and the board stayed 544x544 at
  `(368, 120.8)` with the marks off and on, so the switch moves nothing. With the marks on
  the row read `best good dubious bad`, its discs 17px each. The document grew by the row:
  it needs 822px where it needed 800, so a window exactly 800 tall now scrolls 22px. That is
  the one cost, and it is the layout's existing rule for a window too short for the page.
- 390x844: one row 17px tall, four discs on it, `.bar` scroll width equal to its client width
  (374), board 374 square at top 220.09, `scrollHeight` equal to `clientHeight` (844), so a
  phone the size of the one this was built for still fits with nothing to scroll.
- The row's own text is the hidden lead-in plus the four words, so a reader hears what the
  marks are about and then the four words; the discs are decorative.
- The four glyphs now live in one component, `Components/MarkGlyph.razor`, rendered by the
  square and by the row, so the picture on the board and the picture in the key cannot
  differ.
