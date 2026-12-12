# puzzles Specification

## Purpose

TBD - created by archiving change solve-puzzles. Update Purpose after archive.

## Requirements

### Requirement: The player can switch between the game and a puzzle

The page SHALL offer one control that turns the board into a puzzle and the same control to
turn it back into a game. A page that is opened SHALL show a game. Turning the board into a
puzzle SHALL end the game in progress and record no result; turning it back SHALL start a
fresh game at the level in play.

#### Scenario: the page opens on a game

- **WHEN** the app loads
- **THEN** the board shows a game and no puzzle

#### Scenario: one control turns the board into a puzzle

- **WHEN** the player presses the control that offers puzzles
- **THEN** the board shows a puzzle and the control offers the game again

#### Scenario: turning to puzzles ends the game in progress

- **WHEN** the player is halfway through a game and turns to puzzles
- **THEN** the page states no result and the game in progress is gone

#### Scenario: turning back starts a fresh game

- **WHEN** the player turns back from a puzzle to the game
- **THEN** the board shows the starting position with White to move and the level reads as it did

### Requirement: A puzzle is a position with the other side's move already played

A puzzle SHALL be shown after its first move has been played by the other side, so the player
is to move in the position the puzzle is about. The other side's remaining moves SHALL be
played from the puzzle's solution, never chosen by the computer.

#### Scenario: a puzzle opens after the other side's move

- **WHEN** a puzzle appears on the board
- **THEN** the opponent's first move has already been played and it is the player's turn

#### Scenario: the opponent answers from the solution

- **WHEN** the player plays the solution's move and the solution has another move for the opponent
- **THEN** that move is played and it is the player's turn again

### Requirement: Only the puzzle's move is played

When the player's move is the solution's next move, the app SHALL play it and advance the
puzzle. Any other move SHALL be taken back, so the position, the moves played, and the side
to move are exactly what they were, and the page SHALL ask the player to look again. A mate
in one SHALL accept any move that checkmates.

#### Scenario: the solution move is played

- **WHEN** the player plays the move the solution gives
- **THEN** the move is on the board and the puzzle advances

#### Scenario: another move is taken back and says so

- **WHEN** the player plays a move that is not the solution
- **THEN** the piece is back where it was, no move is recorded, it is still the player's turn, and the page asks them to look again

#### Scenario: a different mate in one is accepted

- **WHEN** the puzzle is a mate in one and the player plays a mating move that is not the one the solution names
- **THEN** the puzzle is solved

### Requirement: A solved puzzle says what it was about

When the solution is finished the page SHALL say the puzzle is solved, SHALL name what the puzzle
was about, and SHALL explain in one sentence why that idea works, in words a casual player can
read. When the puzzle has no named idea, the page SHALL say only that it is solved and explain
nothing. It SHALL offer another puzzle, and that offer SHALL be there before the puzzle is
finished too, so a puzzle the player does not want can be left.

#### Scenario: solving says so

- **WHEN** the player completes the solution
- **THEN** the page says the puzzle is solved

#### Scenario: the solved puzzle names its idea

- **WHEN** the player solves a puzzle
- **THEN** the page names what the puzzle was about in words the player can read

#### Scenario: the solved puzzle explains its idea

- **WHEN** the player solves a puzzle whose idea the page can name
- **THEN** the page explains in one sentence why that idea works

#### Scenario: another puzzle can be had at any time

- **WHEN** the player asks for another puzzle, before or after solving one
- **THEN** a different puzzle is on the board

### Requirement: The level list chooses the puzzle's difficulty while a puzzle is showing

While the board shows a puzzle, the level list SHALL choose a difficulty band instead of an
opponent, and the six names SHALL be the bands in that mode. The band SHALL be the one the
level in play belongs to when the puzzle is first shown, and the band the player chooses
SHALL NOT be kept between visits.

#### Scenario: the level list chooses the band

- **WHEN** the player chooses another name in the level list while a puzzle is showing
- **THEN** the next puzzle comes from the band that name stands for

#### Scenario: the band opens at the level in play

- **WHEN** the player turns to puzzles while the level reads "Casual"
- **THEN** the first puzzle is from the band "Casual" stands for

#### Scenario: the band is not remembered

- **WHEN** the player chooses one band, reloads the page, and turns to puzzles again
- **THEN** the band is the one for the level in play, not the one chosen before

### Requirement: A puzzle asks the computer nothing

While the board shows a puzzle the app SHALL NOT ask the engine anything, and a puzzle SHALL
answer a move as soon as it is played. A puzzle SHALL work when the engine does not.

#### Scenario: a puzzle never asks the engine

- **WHEN** the player solves a puzzle from the first move to the last
- **THEN** the engine is asked nothing

#### Scenario: a puzzle works when the engine does not

- **WHEN** the engine cannot start or has stopped answering
- **THEN** puzzles are still shown and still solved

### Requirement: A solved puzzle is not offered again

While a band has a puzzle the player has not solved, another puzzle from that band SHALL be one
of the unsolved ones, whether the band carried that puzzle or brought it in. When the player has
solved every puzzle the band can offer, the page SHALL say so, and the band SHALL still offer its
puzzles rather than refusing.

#### Scenario: a solved puzzle is not offered again

- **WHEN** the player solves a puzzle and asks for another from the same band
- **THEN** the puzzle offered is one the player has not solved

#### Scenario: the last puzzle of a band says the band is finished

- **WHEN** the player solves the last puzzle the band had not had solved
- **THEN** the page says every puzzle at that level is solved

#### Scenario: a finished band still offers its puzzles

- **WHEN** every puzzle in a band has been solved, the address the page was loaded from holds no
  further set for that level, and the player asks for another
- **THEN** a puzzle from that band is shown, and the page still says the band is finished

### Requirement: A finished level brings in another set of puzzles

When the player has solved every puzzle a level has brought and asks for another, the app SHALL
bring in that level's next set from the address the page was loaded from, if that address holds
one, and SHALL show a puzzle from it. A set that arrives SHALL be part of the level for as long as
the page is open, and the level SHALL offer the puzzles it brought in the same way it offers its
own.

#### Scenario: a finished level brings in a set the player has not solved

- **WHEN** the player has solved every puzzle the level has brought and asks for another
- **THEN** a puzzle the player has not solved is on the board, from the set that was brought in

#### Scenario: the page looks only when a level is finished

- **WHEN** the player plays a game, or asks for another puzzle at a level that still has one the
  player has not solved
- **THEN** no request leaves the tab

#### Scenario: another set needs a connection

- **WHEN** the level is finished and the address the page was loaded from cannot be reached
- **THEN** the page says another set needs a connection, and the puzzles already in hand can still
  be shown and solved

#### Scenario: the set that arrives is not kept between visits

- **WHEN** the player brings in a set and then reloads the page
- **THEN** the level again holds only the puzzles the app carries, and it offers to bring in
  another set when the player asks for one

#### Scenario: a level whose sets are all solved says so

- **WHEN** the player has solved every puzzle of every set the address holds for that level
- **THEN** the page says every puzzle at that level is solved
