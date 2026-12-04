## MODIFIED Requirements

### Requirement: The app starts a game as soon as it loads

The app SHALL start a game when it loads, with White to move, and SHALL NOT ask the player
to choose a level before the first move. It SHALL start at the level the player last chose
and at the weakest level, "Random", when no level has been chosen before. The page SHALL
name the level in play. A level that cannot be read back SHALL NOT stop the game from
starting.

#### Scenario: the app starts a game on load

- **WHEN** the app loads and no level has been chosen before
- **THEN** the board shows the starting position with White to move and the level reads "Random"

#### Scenario: a reload starts at the level last chosen

- **WHEN** the player has chosen "Casual" and reloads the page
- **THEN** the board shows the starting position with White to move and the level reads "Casual"

#### Scenario: a level that cannot be read is not used

- **WHEN** the browser holds a value that is not a level
- **THEN** the game starts at "Random" rather than failing or refusing to start

#### Scenario: the game starts anyway when the browser refuses storage

- **WHEN** the browser refuses to store or return the choice
- **THEN** the game still starts, at "Random"

### Requirement: Nothing leaves the browser

The game SHALL run entirely in the browser tab, SHALL send no position, move, or result to
any server, SHALL keep no game across a refresh, and the computer's side SHALL only ever be
Stockfish. The level the player chose SHALL be kept in the visitor's browser and nowhere
else, and it SHALL be the only thing kept between visits.

#### Scenario: a refresh loses the game

- **WHEN** the player reloads the page mid-game
- **THEN** the page shows the starting position with White to move and the moves from before the reload are gone
