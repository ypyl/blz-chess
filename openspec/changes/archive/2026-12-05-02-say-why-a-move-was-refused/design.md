# Design

## Where the words live

The sentence is chosen in `BlzChess.Core`, beside the rules that make it true, and the
page asks for it. The words are the same kind of thing as the words for the four move
marks: text a test can pin, kept out of the markup so the explanation cannot drift from
what it explains. A page that decides its own wording has no test and no single place to
fix an unclear sentence.

## Who remembers it

The flow keeps the sentence, not the page. "It goes when a move is played" is then a rule
with a test rather than a detail of the component's field ordering, and a take-back, a
restart, or a new game clears it in the same place the rest of the turn is reset.

The page calls it once per tap, including the taps that select a piece or play a move: the
call is what clears the previous sentence, so there is no second path that forgets to.

## Which sentence

Three, in this order of precedence, because the most specific one a beginner cannot work
out for themselves wins:

- **The king is in check.** It explains every refused tap in that position at once, and it
  is the one rule a beginner does not know they are breaking.
- **The piece has nowhere to go**, when the player tapped a piece of their own and nothing
  was selected. Pinned, or blocked in, and the piece looks alive.
- **The piece cannot go there**, for every other refused tap of a selected piece.

That third one is deliberately plain. Saying *why* a knight cannot reach a square (it is
not an L, the square is occupied by its own side) is a lesson, and this is an explanation
of a tap. The short sentence is true in every case, which is what an explanation has to be.

## Why it is short

The status line is one reserved line with an ellipsis on a narrow window, so a sentence
that runs past it is cut off rather than wrapped, and half a sentence is worse than none.
Everything here is under thirty characters: "Your knight cannot go there." fits a phone at
the status line's size, "The knight cannot reach that square, because a knight moves in an
L and the square is three files away" does not.

## What is not explained

A drag that lands nowhere. The piece going back to its square is the answer, and the
destinations were on screen while it was in the air. The sentence is for the tap, which
leaves nothing behind to look at.
