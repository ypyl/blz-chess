# Design

## Where the fact lives

The board cannot answer "was this queen a pawn", so it is not derived from the board: a
position with two white queens has no way to say which one arrived late. It is recorded when
it happens and carried forward, which means the game already owns it: a take-back replays
the moves through the same `Apply`, so a fact recorded on apply survives a take-back
correctly instead of needing a second rule that could drift.

`Game` keeps the squares holding a promoted piece. `Apply` does four things with it:

- adding a move's promotion square, because a pawn became something there;
- moving the flag from a move's origin to its destination, because the piece moved;
- dropping the flag of a piece taken on the destination square, because that piece is gone;
- keeping the flag off a captured pawn taken in passing, which is always a pawn.

The record of what a side took becomes `CapturedPiece(Piece Piece, bool Promoted)`.
`Material.Taken` sums `Piece`, so the value and every existing behaviour stay as they were.
Nothing outside `BlzChess.Core` reads the old `Piece` list except the page and its tests.

## The mark

A small triangle in the corner of the piece, in the page's ink. It sits in the corner rather
than on the piece, so it cannot be mistaken for the artwork, and it is a triangle rather
than a disc because the disc is the language of move marks on the board and a second
meaning for the same shape is worse than a plain mark. Up is also the direction a promotion
travels.

The shelf is one reserved line and the pieces are not much bigger than a thumb, so a
triangle is a few pixels. It carries a `title`, and the shelf's own spoken description says
"promoted", which is what a screen reader and a long press get.

The shelf's height, order, and value are untouched: the mark is drawn inside the space the
piece already takes, so a promotion cannot move the board.

## Not done

Marking a promoted piece still on the board. It is the same fact, but the board is already
saying who has what by showing the piece, and a mark on a piece in play would compete with
the verdict marks on the same squares.
