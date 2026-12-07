# 0004. Puzzles are a second thing this app does

- Status: Accepted
- Date: 2026-12-07

## Context

The product was defined by what it is not: chess for casual players, one board,
one opponent, and explicitly no puzzles. That boundary has now been lifted by the
person who owns it, after a request to add them.

The material exists and is free. Lichess publishes 6,217,718 rated, themed
puzzles under CC0, updated monthly, as a 311 MB compressed CSV. Every puzzle
carries the position before the opponent's move, the whole solution line in UCI,
a rating, and theme tags. The solution's player moves are "only moves", with one
exception: a mate in one may have several.

Three facts shape the decision. The set cannot be shipped and cannot be fetched
at play time: the app loads only from its own host, works offline, and sends
nothing anywhere. A puzzle has no opponent, so it has no strength and no turn
order to promise. And the app has one header row that four controls already fill
on a phone.

## Decision

We will add puzzles as a mode beside the game, not as a level. One control in the
header switches the board between the game and a puzzle, and back.

While the board shows a puzzle, the level list chooses a difficulty band rather
than an opponent, using the same six names, and the band is not remembered: the
mode opens at the band of the level in play, so the promise that the browser
keeps the level and nothing else still holds. Hints and marks are not offered,
because the computer is not involved: the opponent's replies come from the
solution line, so a puzzle is instant and cannot disagree with itself.

A wrong move is taken back and the player looks again. There is no failure, no
score, and no rating; solving says so and says what the puzzle was about.

The app vendors a fixed slice of the licensed set, pinned by hash and rebuilt by
a script, and never asks the network for a puzzle.

## Consequences

The product is no longer one thing, and the documents that say what it is change
with this decision: the README, and **What this is** in `AGENTS.md`.

The slice is a library that ages. New puzzles arrive only when someone runs the
rebuild script and commits its output, which is a deliberate cost: the app has no
server to refresh a cache and no request goes out on a visit.

Puzzles bring no new stored data and no new network traffic, so the privacy
promise is unchanged in substance.

The board now has a second meaning, and the header changes meaning with it. That
is confined to the mode: the game keeps every control it has.

## Alternatives

- **Ship the whole published set:** 311 MB compressed, against an app that caches
  everything it loads and installs on a phone.
- **Fetch puzzles from lichess at play time:** breaks the rule that the app loads
  only from its own host, breaks offline play, and tells a third party the
  visitor's address.
- **Put puzzles in the level list as a seventh entry:** a level is an opponent on
  a strength ladder with a promise, and a puzzle has neither an opponent nor a
  strength.
- **Keep a puzzle rating:** the product has no ratings, and it would be a second
  thing stored between visits.
- **Show lichess's daily puzzle:** one puzzle a day, fetched from the network, and
  gone the moment the tab is offline.
