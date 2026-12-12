# game Specification

## Purpose
TBD - created by archiving change play-against-stockfish. Update Purpose after archive.

## Requirements

### Requirement: The player moves pieces on the board

The app SHALL let the player move a piece two ways: by selecting it and then choosing
a destination square, or by dragging it to a destination square and letting go. Both
SHALL work with a mouse and with a finger, and both SHALL be available whenever the
player is to move. The app SHALL refuse a move the rules do not allow without passing
the turn, and SHALL promote a pawn that reaches its last rank to a queen.

#### Scenario: an illegal move is refused

- **WHEN** the player selects a white pawn and a square two ranks straight ahead
- **THEN** the piece stays where it was, the move is not recorded, and it is still the player's turn

#### Scenario: an illegal move leaves the king in check

- **WHEN** the player selects a piece whose move would expose the player's own king
- **THEN** the move is refused and the position does not change

#### Scenario: a pawn reaching the last rank becomes a queen

- **WHEN** a white pawn moves to the eighth rank
- **THEN** the square holds a white queen

#### Scenario: a piece dragged to a legal square moves there

- **WHEN** the player drags a piece and lets go on a square that piece may move to
- **THEN** the piece is on that square, the move is recorded, and the computer answers

#### Scenario: a piece dropped where it may not go returns to its square

- **WHEN** the player drags a piece and lets go on a square that piece may not move to
- **THEN** the piece is on the square it started from, no move is recorded, and it is still the player's turn

#### Scenario: a drag on the computer's piece lifts nothing

- **WHEN** the player presses on a piece the computer owns and drags it
- **THEN** no piece is lifted, no destination is offered, and the position does not change

#### Scenario: a tap still moves a piece without dragging

- **WHEN** the player taps a piece and then taps a square it may move to
- **THEN** the move is played exactly as it was before dragging existed

### Requirement: The computer answers at the chosen level

After every player move the computer SHALL move with Stockfish, and its strength
SHALL follow the chosen level: "First game" mostly plays random legal
moves, and "Expert" plays the engine's best move for the position. A level SHALL
never play weaker than any level below it in the same position with the same
random seed.

#### Scenario: the weakest level often misses the best move

- **WHEN** the level is "First game" and the same position is played five times
- **THEN** at least two of the five replies differ from the engine's best move

#### Scenario: the strongest level plays the engine choice

- **WHEN** the level is "Expert"
- **THEN** the reply is the engine's best move for that position

### Requirement: Nothing leaves the browser

The game SHALL run entirely in the browser tab, SHALL send no position, move, or result to
any server, SHALL keep no game across a refresh, and the computer's side SHALL only ever be
Stockfish. The app SHALL ask no address other than the one the page was loaded from, and a request
for puzzles SHALL ask for nothing but puzzles. The level the player chose, the language the player
chose, and the puzzles the player has solved SHALL be kept in the visitor's browser and nowhere
else, and they SHALL be the only things kept between visits.

#### Scenario: a refresh loses the game

- **WHEN** the player reloads the page mid-game
- **THEN** the page shows the starting position with White to move and the moves from before the reload are gone

#### Scenario: nothing but the level and the solved puzzles is kept

- **WHEN** the player has chosen no language, solves a puzzle, chooses another band, and reloads the page
- **THEN** the level and the solved puzzle are as they were, and the band is not

#### Scenario: the solved puzzles are kept in the browser and nowhere else

- **WHEN** a puzzle is solved
- **THEN** its id is kept in the visitor's browser and no request leaves the tab

#### Scenario: the only address the app asks is its own

- **WHEN** the app brings in another puzzle set
- **THEN** the request goes to the address the page was loaded from, asks for one set of puzzles,
  and carries nothing about the player

### Requirement: The player can restart the game in progress

While a game is in progress the page SHALL offer a restart, and restarting SHALL
replace the game with a fresh one at the same level with White to move, and SHALL
record no result. Once a game has finished the page SHALL offer a new game instead,
which starts a fresh game at the level shown.

#### Scenario: restarting starts the same level again

- **WHEN** the player restarts in the middle of a game against "Casual"
- **THEN** the board shows the starting position with White to move and the level still reads "Casual"

#### Scenario: a restart records no result

- **WHEN** the player restarts in the middle of a game
- **THEN** the page states no winner and the game in progress is gone

#### Scenario: restart is offered only while a game is in progress

- **WHEN** a game has finished
- **THEN** the page offers no restart

### Requirement: The player can change the opponent level during a game

While a game is in progress the page SHALL let the player choose another level, and
choosing one SHALL change the opponent for its next move without changing the
position, the moves already played, or whose turn it is. The page SHALL name the
level now in play.

#### Scenario: changing the level keeps the position

- **WHEN** the player changes the level from "Casual" to "Expert" in the middle of a game
- **THEN** the pieces, the moves played, and the side to move are unchanged, and the page names "Expert"

#### Scenario: the new level answers

- **WHEN** the player changes the level and the computer moves next
- **THEN** that move is chosen at the level just chosen

### Requirement: The app starts a game as soon as it loads

The app SHALL start a game when it loads, with White to move, and SHALL NOT ask the player
to choose a level before the first move. It SHALL start at the level the player last chose
and at the weakest level, "First game", when no level has been chosen before. The page SHALL
name the level in play. A level that cannot be read back SHALL NOT stop the game from
starting.

#### Scenario: the app starts a game on load

- **WHEN** the app loads and no level has been chosen before
- **THEN** the board shows the starting position with White to move and the level reads "First game"

#### Scenario: a reload starts at the level last chosen

- **WHEN** the player has chosen "Casual" and reloads the page
- **THEN** the board shows the starting position with White to move and the level reads "Casual"

#### Scenario: a level that cannot be read is not used

- **WHEN** the browser holds a value that is not a level
- **THEN** the game starts at "First game" rather than failing or refusing to start

#### Scenario: the game starts anyway when the browser refuses storage

- **WHEN** the browser refuses to store or return the choice
- **THEN** the game still starts, at "First game"

### Requirement: The game ends and names the result

The app SHALL detect checkmate, stalemate, threefold repetition, the fifty-move
rule, and insufficient material, SHALL accept no further moves once one applies,
and SHALL name the result on the page. A "New game" action SHALL start a new game at
the level shown, with no result carried over.

#### Scenario: checkmate ends the game

- **WHEN** the player delivers checkmate
- **THEN** the page states that the player won and the board accepts no further moves

#### Scenario: a new game starts again at the same level

- **WHEN** the player chooses "New game" after a result
- **THEN** the board shows the starting position with White to move, and the level still reads the same name

### Requirement: The player can take back the last move

While a game is in progress the page SHALL let the player take back their last move,
and taking a move back SHALL also un-play the computer's answer, so it is the
player's turn again. The position, the moves played, and any repetition state SHALL
be exactly what they were before the taken-back move was made.

#### Scenario: taking back the move restores the position

- **WHEN** the player has moved a pawn and the computer has answered, and the player takes the move back
- **THEN** the board shows the position before the pawn moved, it is the player's turn, and the taken-back moves are not in the game's history

#### Scenario: there is nothing to take back at the start

- **WHEN** no move has been played and the player tries to take a move back
- **THEN** the position does not change and no move disappears

#### Scenario: the take-back is not offered once the game is over

- **WHEN** a game has finished
- **THEN** the page offers no way to take a move back

### Requirement: The page shows the pieces each side has taken

The page SHALL show, for each side, the pieces that side has taken from the board, and
SHALL show each of them once. A piece SHALL leave that list when the move that took it is
taken back, and SHALL be shown as the piece it was when it was taken. A taken piece that a
pawn had become SHALL be marked as promoted, so that a queen in the list is not read as the
queen still on the board. The pieces one side has taken SHALL be shown nearest that side, so
that a glance at the board says who has taken more.

The page SHALL also show the total value of the pieces it shows for each side, counting a
pawn as 1, a knight and a bishop as 3, a rook as 5, and a queen as 9. A side that has
taken nothing SHALL show no value rather than a zero.

The list and its value SHALL NOT change the board's place on the page or its size, before
or after a piece is taken, and the same SHALL hold while the app is still loading.

#### Scenario: a taken piece appears beside the board on the side that took it

- **WHEN** the player takes a black knight
- **THEN** the knight is on the player's side of the board and no longer on any square

#### Scenario: no taken piece is shown before the first capture

- **WHEN** a game starts
- **THEN** neither side shows a taken piece

#### Scenario: taking the move back returns the piece to the board

- **WHEN** the player takes back a move that took a piece
- **THEN** that piece is on the board again and no longer shown as taken

#### Scenario: a piece taken in passing leaves the board

- **WHEN** a pawn takes another pawn in passing
- **THEN** the taken pawn is shown as taken, although no piece moved onto its square

#### Scenario: a captured piece is shown as the piece it had become

- **WHEN** a pawn that had become a queen is later taken
- **THEN** the queen is shown as taken, not a pawn

#### Scenario: a taken piece that was promoted is marked as promoted

- **WHEN** a pawn that had become a queen is later taken
- **THEN** that queen carries the promoted mark, and a piece that was never a pawn carries none

#### Scenario: each side shows the value of what it has taken

- **WHEN** one side has taken a pawn, a knight, and a queen
- **THEN** that side shows 13 and the other side shows its own total

#### Scenario: a side that has taken nothing shows no value

- **WHEN** no piece has been taken
- **THEN** neither side shows a value

#### Scenario: the value follows a take-back

- **WHEN** the player takes back a move that took a queen
- **THEN** the taken value drops by 9

### Requirement: The player can see a suggested move

The page SHALL offer a switch that shows or hides a suggested move, and SHALL offer it
only while a game is in progress. The switch SHALL be off when the page loads at a level
that offers no help, and SHALL be on when the page loads at the level that helps. Its
state SHALL NOT be kept between visits.

While the switch is on and it is the player's turn, the page SHALL show the move the
engine considers best in the position on the board, chosen at the engine's full
strength and not at the strength of the opponent being played. The suggested move SHALL
be a move the rules allow the player to play.

A suggested move SHALL never be played, SHALL never change the position, the moves
played, the level, or the result, and SHALL never take a click away from the board. The
page SHALL show no suggestion while the computer is thinking or when the game is over,
and SHALL show a suggestion for the new position once the computer has answered.

#### Scenario: the suggested move is on when the page loads in the first game

- **WHEN** the page loads and the level in play is "First game"
- **THEN** the hint switch is on and a suggested move is shown for the starting position

#### Scenario: no suggested move is shown until the switch is on

- **WHEN** the page loads at a level that offers no help
- **THEN** the switch is off and the board shows no suggested move

#### Scenario: the suggested move is asked for at full strength

- **WHEN** the player turns hints on while playing the weakest level
- **THEN** the engine is asked for its best move at full strength, not at the weakest level's strength

#### Scenario: the suggested move is one the player may play

- **WHEN** a suggestion is shown
- **THEN** it is one of the moves the rules allow in the position on the board

#### Scenario: switching hints off hides the suggested move

- **WHEN** the player switches hints off
- **THEN** no suggested move is shown

#### Scenario: a suggested move changes nothing in the game

- **WHEN** the player turns hints on and ignores the suggestion
- **THEN** the position, the moves played, the level, and the result are exactly what they were

#### Scenario: the suggestion follows the position after the computer answers

- **WHEN** the player moves and the computer answers
- **THEN** a suggestion for the new position is shown and the suggestion for the old one is gone

#### Scenario: no suggestion is offered once the game is over

- **WHEN** the game has ended
- **THEN** the page offers no switch for hints and shows no suggested move

### Requirement: Each of the player's moves is marked with a verdict

The page SHALL offer a switch that marks the player's moves. While it is on, each of the
player's moves SHALL be marked best, good, dubious, or bad. Best SHALL mean the move the
engine would have played. The other three SHALL mean, in that order, how much the move
gave away against the best move available in the same position, judged at the engine's
full strength whatever level the opponent is playing at. A move that checkmates SHALL be
marked best.

#### Scenario: the move the engine would have played is marked best

- **WHEN** the player plays the move the engine would have played and the marking is on
- **THEN** the mark on the square is best

#### Scenario: a move that gives away little is marked good

- **WHEN** the player plays a move that is not the engine's choice and leaves nearly all
  of the position intact
- **THEN** the mark on the square is good

#### Scenario: a move that gives away something is marked dubious

- **WHEN** the player plays a move that gives away a noticeable part of the position
- **THEN** the mark on the square is dubious

#### Scenario: a move that gives away a lot is marked bad

- **WHEN** the player plays a move that loses most of the position, such as a piece left
  where it can be taken
- **THEN** the mark on the square is bad

#### Scenario: a checkmating move is marked best

- **WHEN** the player's move checkmates the computer
- **THEN** the mark on the square is best and the game is over

#### Scenario: a weak opponent does not make a bad move look good

- **WHEN** the player gives away a lot of the position while playing a weak opponent at a
  level that marks moves
- **THEN** the mark on the square is bad

### Requirement: Some moves are never marked

The page SHALL NOT mark a move the computer made, SHALL NOT mark any of the first eight
half-moves of a game, and SHALL NOT mark a move made in a position where no other move
was legal.

#### Scenario: the computer's moves are not marked

- **WHEN** the computer answers the player's move
- **THEN** no verdict appears on the square the computer's piece landed on

#### Scenario: the first eight half-moves are not marked

- **WHEN** the marking is on from the first move of a game
- **THEN** the app marks none of the first eight half-moves and starts marking with the
  ninth

#### Scenario: a move that was the only legal one is not marked

- **WHEN** the player's position allows one legal move and the player plays it
- **THEN** no verdict appears

### Requirement: A verdict never gets in the way

A verdict SHALL NOT change the position, the moves played, whose turn it is, the level,
the result, or the state of the switch, SHALL never take a click or a drag away from the
board, and SHALL NOT keep the player from playing while it is being worked out. Taking
the last move back SHALL take its verdict with it, and playing the same move again SHALL
produce the same verdict. A verdict that arrives after the board has moved on SHALL be
discarded rather than shown.

#### Scenario: a verdict changes nothing in the game

- **WHEN** a move is marked
- **THEN** the position, the moves played, the level, the result, and the switch are
  exactly what they were before the mark appeared

#### Scenario: a verdict never holds up the next move

- **WHEN** the player moves again before the verdict for the previous move is on the
  board
- **THEN** the move is accepted and the verdict for the previous move is not shown

#### Scenario: taking the move back takes the verdict away

- **WHEN** the player takes the last move back
- **THEN** the mark is gone from the board

#### Scenario: the same move played again gets the same verdict

- **WHEN** the player takes a move back and plays the same move again
- **THEN** the same square carries the same verdict

#### Scenario: a verdict that arrives after the move is gone is discarded

- **WHEN** a verdict is still being worked out and the player takes the move back or
  starts a new game
- **THEN** no mark appears for the move that is no longer on the board

### Requirement: The player can switch the verdicts off

The page SHALL offer the switch only while a game is in progress and only at a level that
marks moves, SHALL have it off when the page loads, and SHALL NOT keep its state between
visits. While the switch is off the app SHALL NOT ask the engine anything on the marks'
behalf. Switching it off SHALL take the mark on the board away, and switching it on SHALL
leave the moves already played unmarked. Choosing a level that offers no marks SHALL take
a mark on the board away.

#### Scenario: the first game offers no switch for the marks

- **WHEN** a game is in progress at the level "First game"
- **THEN** the page offers no switch that marks the player's moves

#### Scenario: choosing the first game takes the mark away

- **WHEN** the player is marking moves and chooses the level "First game"
- **THEN** the marks switch is no longer offered and no mark is on the board

#### Scenario: no move is marked until the switch is on

- **WHEN** the page loads at a level that marks moves
- **THEN** the switch is off and no move is marked

#### Scenario: the switch asks the engine nothing while it is off

- **WHEN** the player plays with the switch off
- **THEN** the engine is not asked for a score on the marks' behalf

#### Scenario: switching the verdicts off takes the verdict away

- **WHEN** the player switches the marks off with a mark on the board
- **THEN** the mark is gone

#### Scenario: switching the verdicts on leaves earlier moves unmarked

- **WHEN** the player switches the marks on partway through a game
- **THEN** the moves already played are unmarked and the next move is marked

### Requirement: The page says what the marks mean

While the marks are on, the page SHALL say what each of the four marks means, in words,
beside the mark it describes. The words SHALL be read as text rather than seen as part of
the picture, and no two marks SHALL share a word.

#### Scenario: every mark has a word

- **WHEN** the marks are on
- **THEN** each of the four marks is shown beside a word saying what it means

#### Scenario: the four words are different from one another

- **WHEN** the marks are explained
- **THEN** no two of the four marks carry the same word

### Requirement: The page names the build it came from

The page SHALL show the version of the app it is running, in a corner of the page away from
the board, so that someone reporting a problem can say which build they saw. It SHALL name
the release when the page is running a release, SHALL tell one build of a release apart
from another when the page is newer than the last release, and SHALL say that it cannot
name a release rather than name one it cannot know.

#### Scenario: the version shown is the version of the build the page came from

- **WHEN** the app is built from a commit
- **THEN** the version carried is the one that commit's release history gives it, and two builds of the same release carry different versions

### Requirement: The version keeps out of the game

The version SHALL take no click or tap, and SHALL NOT take any room from the board: the
board's size and place SHALL be the same with the version as without it.

#### Scenario: the version is out of the way and cannot be clicked

- **WHEN** any page of the app is shown
- **THEN** the version sits in a corner, the board's size and place are unchanged, and a press on the version reaches whatever is underneath

### Requirement: The first game offers the last move back

While a game is in progress at the weakest level, when the computer takes a piece worth a
knight or more from the player, the page SHALL say what was taken and SHALL offer the last
move back as one action. At any other level the page SHALL NOT make the offer, and a piece
worth less than a knight SHALL be taken without one.

#### Scenario: the first game offers the move back after a real piece is taken

- **WHEN** the computer takes the player's knight at the level "First game"
- **THEN** the page says the knight was taken and offers the last move back as one action

#### Scenario: a taken pawn does not offer the move back

- **WHEN** the computer takes a pawn at the level "First game"
- **THEN** the page does not offer the last move back beyond the action it always offers

#### Scenario: another level does not make the offer

- **WHEN** the computer takes the player's knight at the level "Casual"
- **THEN** the page does not offer the last move back beyond the action it always offers

### Requirement: The offer never gets in the way

The offer SHALL take no click or drag away from the board, SHALL be gone once the player
plays another move, takes the move back, restarts, or starts a new game, and SHALL change
nothing else about the game: not the position, the moves played, whose turn it is, the
level, or the result.

#### Scenario: the offer goes when the move is taken back

- **WHEN** the player takes back the offered move
- **THEN** the offer is gone, the knight is on the board again, and it is the player's turn

#### Scenario: the offer goes when the player plays on

- **WHEN** the player plays a move and ignores the offer
- **THEN** the offer is gone and the position, the level, and the result are what the move made them

### Requirement: A tap that moves nothing says why

When a tap by the player moves no piece, the page SHALL say why under the board in one
short sentence: that the player's king is in check, that the piece has nowhere to go, or
that the piece cannot move to the square tapped. It SHALL say nothing when the tap selects
another of the player's pieces, when it plays a move, or when the player had picked nothing
up and the square holds nothing of theirs.

#### Scenario: a piece that cannot reach the square says so

- **WHEN** the player selects a knight and taps a square the knight cannot move to
- **THEN** the page says that the knight cannot go there and no piece moves

#### Scenario: a piece with nowhere to go says so

- **WHEN** the player taps one of their own pieces that has no legal move
- **THEN** the page says that the piece has nowhere to go and the selection is empty

#### Scenario: a tap while in check says the king is in check

- **WHEN** the player's king is in check and the player taps a piece that cannot answer the check
- **THEN** the page says that the king is in check

#### Scenario: a tap on another of your pieces says nothing

- **WHEN** the player has one piece selected and taps another of their pieces that can move
- **THEN** no sentence appears and the piece tapped is the one selected

#### Scenario: a tap on an empty square says nothing

- **WHEN** the player has picked nothing up and taps an empty square
- **THEN** no sentence appears

### Requirement: The sentence never gets in the way

The sentence SHALL take no click, tap, or drag away from the board, SHALL change nothing
about the game: not the position, the moves played, whose turn it is, the level, the
result, or the switches, and SHALL be gone once the player moves a piece.

#### Scenario: the sentence changes nothing in the game

- **WHEN** the page says why a tap moved nothing
- **THEN** the position, the moves played, the level, the result, and the switches are exactly what they were

#### Scenario: the sentence goes when a move is played

- **WHEN** the player moves a piece after a sentence has appeared
- **THEN** the sentence is gone

### Requirement: The page can be shown in English, Russian, or Polish

The page SHALL offer English, Russian, and Polish and SHALL open in the language the player last
chose. With no choice kept, it SHALL open in the browser's language when that is Russian or Polish,
and in English otherwise. A choice the app cannot read SHALL count as no choice. The choice SHALL be
kept in the visitor's browser and nowhere else.

#### Scenario: the page opens in the browser's language

- **WHEN** the page loads with a Russian or Polish browser and no language has been chosen
- **THEN** the page is shown in that browser's language

#### Scenario: the player can choose a language

- **WHEN** the page is open
- **THEN** the page offers English, Russian, and Polish, and choosing one shows every word in it

#### Scenario: the language is kept between visits

- **WHEN** the player chooses a language and reloads the page
- **THEN** the page is shown in the language chosen, not in the browser's language

#### Scenario: a language that cannot be read is not used

- **WHEN** the browser holds a language the app does not offer
- **THEN** the page opens in its browser's language when that is Russian or Polish, and in English
  otherwise

### Requirement: Every word the page shows is in the language in play

Every word the page shows SHALL be in the language in play, apart from the app's name and chess
notation such as a square's name. That SHALL include the names of the levels and the pieces, the
sentences under the board, the words for what a puzzle was about, the labels and titles of the
controls, and the words a screen reader reads.

#### Scenario: choosing a language changes every word

- **WHEN** the player chooses another language
- **THEN** every word the page shows is in that language, with no word left in the language before
  it apart from the app's name and square names

### Requirement: The page declares the language it is shown in

The page SHALL declare the language it is shown in to assistive technology, and SHALL declare the
new language as soon as the player chooses one.

#### Scenario: the page tells assistive technology which language it is in

- **WHEN** the page is shown in a language
- **THEN** the page declares that language to assistive technology

### Requirement: Changing the language changes nothing else

Choosing another language SHALL change the words the page shows and SHALL NOT change the game, the
puzzles, the moves played, the result, or the switches.

#### Scenario: changing the language changes nothing in the game

- **WHEN** the player chooses another language
- **THEN** the position, the moves played, the level, the result, and the switches are exactly what
  they were
