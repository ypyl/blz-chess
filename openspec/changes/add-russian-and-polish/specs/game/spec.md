## ADDED Requirements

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

## MODIFIED Requirements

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
