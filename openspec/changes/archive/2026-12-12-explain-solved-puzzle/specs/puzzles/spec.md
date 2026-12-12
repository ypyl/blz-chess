## MODIFIED Requirements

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
