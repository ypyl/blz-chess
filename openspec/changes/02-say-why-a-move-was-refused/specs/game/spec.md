## ADDED Requirements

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
