## MODIFIED Requirements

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

## ADDED Requirements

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
