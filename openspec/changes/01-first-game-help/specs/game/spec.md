## MODIFIED Requirements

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

## ADDED Requirements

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
