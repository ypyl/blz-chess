## MODIFIED Requirements

### Requirement: Nothing leaves the browser

The game SHALL run entirely in the browser tab, SHALL send no position, move, or result to
any server, SHALL keep no game across a refresh, and the computer's side SHALL only ever be
Stockfish. The app SHALL ask no address other than the one the page was loaded from, and a request
for puzzles SHALL ask for nothing but puzzles. The level the player chose and the puzzles the
player has solved SHALL be kept in the visitor's browser and nowhere else, and they SHALL be the
only things kept between visits.

#### Scenario: a refresh loses the game

- **WHEN** the player reloads the page mid-game
- **THEN** the page shows the starting position with White to move and the moves from before the reload are gone

#### Scenario: nothing but the level and the solved puzzles is kept

- **WHEN** the player solves a puzzle, chooses another band, and reloads the page
- **THEN** the level and the solved puzzle are as they were, and the band is not

#### Scenario: the solved puzzles are kept in the browser and nowhere else

- **WHEN** a puzzle is solved
- **THEN** its id is kept in the visitor's browser and no request leaves the tab

#### Scenario: the only address the app asks is its own

- **WHEN** the app brings in another puzzle set
- **THEN** the request goes to the address the page was loaded from, asks for one set of puzzles,
  and carries nothing about the player
