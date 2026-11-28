## ADDED Requirements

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

- **WHEN** the player gives away a lot of the position while playing the weakest level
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

The page SHALL offer the switch only while a game is in progress, SHALL have it off when
the page loads, and SHALL NOT keep its state between visits. While the switch is off the
app SHALL NOT ask the engine anything on the marks' behalf. Switching it off SHALL take
the mark on the board away, and switching it on SHALL leave the moves already played
unmarked.

#### Scenario: no move is marked until the switch is on

- **WHEN** the page loads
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
