# Design

## Where the sentence goes

The status line is one reserved line, nowrap, with an ellipsis, and `DESIGN.md` already says
half a sentence is worse than none. The row under it, the legend row, is reserved and empty on a
puzzle board except for the band-finished line, it wraps, and it already carries secondary text
in the game. The explanation goes there. It is additive: the status line keeps its
"Solved. A fork."

On a phone the sentence can wrap to a second line, so the reserved row grows by one line once,
at the moment the puzzle is solved. The board is no longer in play at that moment, and the
alternatives are truncating the explanation or reserving two empty lines on every puzzle. The
band-finished line already grows that row in the same place, so this is not a new kind of
movement. The CSS does not change.

## One sentence per idea

The words live in `PuzzleThemes` beside the short name, so the page cannot invent copy and a test
pins the wording. The list order decides the idea for both the name and the sentence: a puzzle
tagged a mate in one and a fork gets the mate sentence. The sentence says why the idea works,
not only what it is called: "A fork attacks two pieces at once, so one of them is lost."

A known tag without a sentence is a bug caught by a test, not a fallback the page invents.
Unknown tags stay silent for both, as they do today. The slice and pack tests already refuse a
shipped puzzle whose tags name no idea, and they gain the same rule for the sentence, so a
solved puzzle that is on the board always has something to explain.

The sentence is written for a casual player and kept near seventy characters, which is one line
on a desktop board and at most two on a phone.

## Accessibility

The explanation stays in the page while a puzzle is showing, as a polite live region, and its
text fills when the puzzle is solved. A screen reader hears "Solved. A fork." from the status
line and then the sentence. The region exists before it has text, so the announcement is a
change to a live region rather than a region that appears with its content. The band-finished
line is not a live region and does not announce, which is how it behaves today.

## What was rejected

- **The status line.** One line, nowrapped, and ellipsized. A sixty-character explanation would
  be cut on a phone.
- **Per-puzzle prose.** The published slice carries positions, lines, ratings, and tags, and no
  explanation text. Writing 1,800 sentences by hand is neither small nor maintainable.
- **Generated analysis of the final position.** It can detect a fork in the final position but
  not the idea the whole line was about, and it would put chess commentary in the page's mouth
  with no fixed wording for a test to pin.
