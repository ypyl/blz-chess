# 0005. The browser remembers which puzzles were solved

- Status: Accepted
- Date: 2026-12-07

## Context

Puzzles arrived as a mode beside the game, and a solved puzzle vanished with the tab. A player
who finishes twenty of them cannot tell which ones, and the next visit offers the same puzzles
again with no sign that any of them were done. The mark a person expects is "I have done this
one", and there is nowhere to put it: the app has no puzzle list, and it keeps exactly one
thing between visits.

The promise it collides with is deliberate. `AGENTS.md` says nothing is stored outside the
visitor's own browser, the `game` spec says the level the player chose is the only thing kept,
and the puzzle decision said puzzles bring no new stored data. Each of those was written to
keep the app from becoming a profile of its player.

Solved puzzle ids are not a profile of the player. They are five characters of a public puzzle
id, chosen from a set of eighteen hundred, held in the browser that solved them, and compared
to nothing. The size is bounded by the slice: all eighteen hundred ids are about eleven
kilobytes. A browser that refuses storage loses the marks and keeps the game, which is what
that browser is telling us it wants.

## Decision

We will keep the ids of solved puzzles in the visitor's browser, beside the level, and nowhere
else.

A solved puzzle is not offered again while its band has unsolved puzzles left. When a band is
finished the page says so, and the puzzles stay available, because a finished band should not
be a dead end.

We will not keep or show a count, a streak, or a rating. A mark that a puzzle was solved is a
bookmark; a number that goes up is a score, and this app does not have one.

## Consequences

The `game` requirement that nothing leaves the browser now names two things kept: the level and
the solved puzzle ids. Everything else in it stands: nothing is sent, no game survives a
refresh, and the computer's side is only ever Stockfish.

Clearing site data clears the marks, and the level with them. That is the same trade the level
has always had.

Storage is bounded by the slice and capped well past it, so a rebuilt slice cannot grow it
without limit.

The rebuild script and the slice are unchanged: the marks live with the player, not with the
data.

## Alternatives

- **Mark solved puzzles for this visit only:** free and no promise changed, but a child means
  "tomorrow too", and the tab is where the meaning ends.
- **Keep a count only:** smaller, and it is exactly the score the product says it does not
  have.
- **Put the solved puzzle in the URL:** a bookmark per puzzle, a URL change on every solve,
  and the app has one page with no routing.
- **A server or an account:** there is no server, and the product says there will not be one.
