# Solve puzzles

L2

## Why

The app plays one kind of chess: a game against Stockfish, from the opening, with two
players who both have a turn. A beginner who has just learned how a knight moves has a
different need, which is one position and one idea, with the answer already known. Lichess
publishes exactly that: six million rated, themed puzzles under a licence that asks nothing
of us.

The product said no puzzles. That was a boundary, not an accident, and lifting it is what
this change is mostly about: the app becomes a game and a practice board, and the documents
that define what it is have to say so.

The decision is recorded in `adr/0004-puzzles-are-a-second-thing.md`: puzzles are a mode
beside the game, not a level; a wrong move is taken back; the puzzles are a vendored slice
and never come from the network.

## What Changes

One control in the header turns the board into a puzzle board and back. A puzzle opens with
the opponent's move already played, the player moves, and a move that is not the solution is
taken back with a sentence asking them to look again. Completing the line says it is solved
and names what the puzzle was about, in words, because the point of the exercise is the
idea, not the moves.

While the board shows a puzzle, the level list chooses a difficulty band with the same six
names, and nothing about puzzles is stored: the band comes from the level in play, so the
browser still keeps the level and nothing else.

The computer is not involved. The opponent's replies come from the solution line, so puzzle
mode needs no engine, answers instantly, and cannot contradict itself.

The product statement changes in `README.md` and **What this is** in `AGENTS.md`: the app is
no longer only a game.

## Routing

0. **Observable behavior changes?** Yes, and more than a feature: the app gains a second
   thing it can be, reachable from the game's own header, and its product statement stops
   saying "no puzzles".
1. **Undoable in one commit?** Reverting the branch restores everything: no data is
   migrated, nothing is stored, and no published contract changes. The vendored data file
   is committed, so a revert removes it.
2. **A machine can prove it?** Yes: the puzzle loader, the band filter, and the solve loop
   are in `BlzChess.Core` and tested against a handful of real puzzle lines. Each scenario
   in the delta spec has a test whose name contains its title.
3. **Does anything outside depend on it?** The product statement is the contract, and it is
   in two documents that ship with this change. The vendored data is a new artifact with a
   licence and a hash, which is a decision, not a dependency: it is committed, not fetched.

Level **L2**: a capability boundary moves, the product becomes two things, and new data of
someone else's authorship is vendored. The gates are the ADR, then the delta spec:

```
node scripts/gate.mjs solve-puzzles --gate adr
node scripts/gate.mjs solve-puzzles --gate spec
```

## Capabilities

**Added** `puzzles`: a new capability, because nothing in `game` owns it. The game has an
opponent, a level, and a result; a puzzle has a position, a known solution, and none of
those. Writing it into `game` would make every game requirement conditional on which board
is showing.

`game` is unchanged. A fresh visit still opens on a game at the remembered level.

## Impact

`BlzChess.Core`: the puzzle, the slice, and the solve loop. `BlzChess.Web`: the mode switch,
the puzzle board, and the vendored data file. `DESIGN.md`, `README.md`, the product
statement in `AGENTS.md`, `CHANGELOG.md`, and `openspec/specs/puzzles`. Tests in
`tests/BlzChess.Core.Tests`.

## Out of scope

A hint during a puzzle, which would need its own decision about what it reveals. Choosing a
puzzle by theme, which the data would allow and which is a picker of its own. A puzzle
rating, a score, a streak, or anything kept between visits. Refreshing the slice on a
schedule: the rebuild is a script someone runs.

## Approval

- Gate: L2 ADR
- Approved by: Yauhen Pyl
- Approved at: 2026-12-07
- Artifact: adr/0004-puzzles-are-a-second-thing.md sha256:2b2cdcaaf8c3699be2724fbaed54b7e3de24b4f02b2a059552ee8fdcb743a060
- Artifact: openspec/changes/solve-puzzles/proposal.md sha256:6f8ece0e2494889896eec896f2295c270fb8c6e313a2c36a9613efa44b8a3750
- Words: "(none)"

## Approval

- Gate: L2 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-12-07
- Artifact: openspec/changes/solve-puzzles/specs/puzzles/spec.md sha256:6905ee20b85398f65bbcc890d97e95d84fa9230a26dc6c27f6e850b276fa073e
- Artifact: openspec/changes/solve-puzzles/proposal.md sha256:6f8ece0e2494889896eec896f2295c270fb8c6e313a2c36a9613efa44b8a3750
- Words: "(none)"
