## ADDED Requirements

### Requirement: A solved puzzle is not offered again

While a band has a puzzle the player has not solved, another puzzle from that band SHALL be one
of the unsolved ones. When the player has solved every puzzle in a band the page SHALL say so,
and the band SHALL still offer its puzzles rather than refusing.

#### Scenario: a solved puzzle is not offered again

- **WHEN** the player solves a puzzle and asks for another from the same band
- **THEN** the puzzle offered is one the player has not solved

#### Scenario: the last puzzle of a band says the band is finished

- **WHEN** the player solves the last puzzle the band had not had solved
- **THEN** the page says every puzzle at that level is solved

#### Scenario: a finished band still offers its puzzles

- **WHEN** every puzzle in a band has been solved and the player asks for another
- **THEN** a puzzle from that band is shown, and the page still says the band is finished
