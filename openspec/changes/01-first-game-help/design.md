# Design

## Where the help lives

The help is a property of the level, not of the page. The weakest level carries a help
record saying that hints are on when a game starts, that the marks switch is not offered,
and that the last move is offered back when a real piece is taken. Every other level
carries none. The page and the flow ask the level what it allows instead of testing an
index, so a later change can put the same help on the next rung without touching either.

`Coach` and `Grader` carry no help. They are never offered to a player, and a help flag on
a level that is only used to ask questions would be a setting nobody reads.

## When the help applies

At the start of a game: load, restart, and new game. The hint switch takes the level's
default in the same place the game is created, so the arrow the player sees on the first
frame belongs to the position on the first frame.

Changing the level mid-game applies only the part that would otherwise be a lie. A switch
that marks moves cannot stay offered at a level that offers no marks, so choosing the
weakest level turns the marks off and takes the mark off the board. The hint switch is left
exactly where the player put it, because a control that moves itself under a finger is
worse than one that keeps a setting the player made.

## The offer

The offer is worked out from the computer's reply, not from a search. After the engine's
move, if the game captured a piece worth a knight or more, and the level offers the move
back, the flow keeps that piece as the lost piece. Nothing else is asked and nothing is
graded, so the offer cannot be late and cannot disagree with the shelf.

The lost piece is forgotten when the player moves, takes the move back, restarts, or starts
a new game. A finished game keeps no offer: there is no next move to take back into.

## The page

The marks button is not drawn at a level that offers no marks, rather than drawn and
switched off. A child presses every icon on the page, and an icon that grades their play
is the one thing this level exists to keep away from them.

The offer reuses the take-back the page already has: the same action, in the same place,
with the accent on it, and the status line says what was taken. The words are three words
long because the status is one reserved line with an ellipsis on a narrow window: "Knight
taken. Undo?" fits a phone, "Your white knight was taken. Take it back?" does not, and a
truncated sentence is worse than no sentence.

The tray already shows the taken piece, so the offer adds a way back and not a fact.

## Rejected

- **A seventh level.** The weakest rung is the one that exists for someone who cannot play
  yet. Adding another rung beside it would leave the level list with two answers to one
  question.
- **A mode switch.** Remembering a mode means a second stored setting, and the spec keeps
  exactly one thing between visits. The level index already means "the gentlest opponent".
- **A level-index test in the page.** It works today and has to be found and changed on the
  next rung.
- **A gentle opponent that declines a capture.** It changes what a level promises about
  strength, so it needs its own decision. It is out of scope here.
