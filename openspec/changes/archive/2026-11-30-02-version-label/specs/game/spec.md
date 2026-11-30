## ADDED Requirements

### Requirement: The page names the build it came from

The page SHALL show the version of the app it is running, in a corner of the page away from
the board, so that someone reporting a problem can say which build they saw. It SHALL name
the release when the page is running a release, SHALL tell one build of a release apart
from another when the page is newer than the last release, and SHALL say that it cannot
name a release rather than name one it cannot know.

#### Scenario: the version shown is the version of the build the page came from

- **WHEN** the app is built from a commit
- **THEN** the version carried is the one that commit's release history gives it, and two builds of the same release carry different versions

### Requirement: The version keeps out of the game

The version SHALL take no click or tap, and SHALL NOT take any room from the board: the
board's size and place SHALL be the same with the version as without it.

#### Scenario: the version is out of the way and cannot be clicked

- **WHEN** any page of the app is shown
- **THEN** the version sits in a corner, the board's size and place are unchanged, and a press on the version reaches whatever is underneath
