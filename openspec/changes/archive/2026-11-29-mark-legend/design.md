# Say what the marks mean

## One place draws the mark

The four glyphs live in `Play.razor` today, inside the square's markup. The line needs the
same four, and two hand-kept copies are a drift waiting to happen: one of them gets a new
colour and the other does not. They move into a component, `Components/MarkGlyph.razor`,
which takes a `MoveQuality` and draws the disc. The square and the line both render it, and
the stylesheet moves the disc where the context wants it: absolute in the square's corner,
inline in the line.

## The words are Core's

`MoveQuality` gains its word, beside the grader, the way `GameResult.Describe` holds the
sentences the page shows. Core is where a test can pin the copy, and the page cannot invent
a fifth word or miss one: it walks the enum and asks for each.

## The line, and the height it costs

Under the status, one centred row of four items, each a disc and its word, at the secondary
text colour. Empty while the marks are off, and its height reserved whether or not it holds
anything, which is what the trays already do and for the same reason: the shell is centred,
so a row that appeared would move the board up. The reserved row costs about one line of
page height at the bottom of the shell. The phones measured for this change have that to
spare, and a window too short for it scrolls, which is the layout's rule already.

The words are real text, so the row is read aloud; the discs beside them stay decorative.
A hidden lead-in names what the four words are about, because "best good dubious bad" is not
a sentence on its own.

## What is not built

No tooltip, no hover card, no popover behind the switch, no second copy of the words on the
status line, and no explanation of scoring or of why a move was judged the way it was. The
line answers one question, once, in the smallest space that answers it.
