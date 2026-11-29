# Tasks

## 1. The words

- [ ] 1.1 The four verdicts get their words, in Core beside the grader: best, good, dubious,
      bad. Verified by `dotnet test`.
- [ ] 1.2 Tests: every verdict has a word, and no two share one. The two scenario titles.
- [ ] 1.3 The mark's picture moves into one component used both on the square and in the
      explanation, so the two cannot drift apart. Verified by the mark still appearing on
      the square in a browser, and by one place in the tree holding the four glyphs.

## 2. The line

- [ ] 2.1 A line under the status saying what each mark means, filled while the marks are
      on and empty while they are off. Verified in a browser.
- [ ] 2.2 The line's height reserved whether or not it holds anything, so turning the marks
      switch on cannot move the board. Verified by measuring the board's position before and
      after the switch goes on, as the trays were.
- [ ] 2.3 The words are text a screen reader reads; the glyphs beside them stay decorative,
      and a hidden lead-in says what the four words are about. Verified by reading the
      accessible name of the line in the browser.
- [ ] 2.4 `DESIGN.md` gains the line and its reserved height. Verified by reading it back.

## 3. Verify and land

- [ ] 3.1 390x844 and 1280x800: the header, the board, and the new line fit, with the board
      keeping its size. The numbers go in the results.
- [ ] 3.2 `bash scripts/verify.sh`, with the commands and results recorded below.
- [ ] 3.3 `CHANGELOG.md` gains the user-facing line under `## Unreleased`.
- [ ] 3.4 `review-change`, then `feat`, `chore: archive`, merge `--no-ff`, push, `ci` green.

## Results

Filled in as the tasks complete.
