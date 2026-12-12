# Proposal

L1. Observable behavior changes: a solved puzzle now explains why its idea works, which is a
new response from the `puzzles` capability. One commit undoes it, no data is touched, and
nothing is published. A machine can prove it: the sentence for each named idea lives in the same
rules class as the idea's name, so a test pins both, and the slice and pack tests already walk
every shipped puzzle to demand a named idea. Nothing outside the change depends on it: no
schema, no API, no permission model, and the puzzle file format does not move.

## Why

Today a solved puzzle says "Solved. A fork." That names the idea and stops there. A casual player
who does not already know what a fork is learns a word, not a reason, at the one moment their
attention is highest and the app has something to teach. The product is chess for someone who
wants one idea to find, so naming the idea is half the job.

## What Changes

- Every idea the app can name gains one sentence, in the page's words, that says why the idea
  works. The sentence is written for a casual player, not for a club player who already knows.
- When a puzzle is solved, the page shows that sentence under the status line, in the row that
  is reserved and empty on a puzzle board today. The status line keeps its "Solved. A fork." and
  the explanation answers "why".
- An idea with no sentence stays silent, exactly as an idea with no name does today. The slice
  and pack tests hold every shipped puzzle to both.
- The band-finished line keeps its place: a solved puzzle that also finishes a band shows the
  explanation first and the band line beside it.

## Capabilities

### New Capabilities

None. This belongs to the behavior the `puzzles` capability already owns.

### Modified Capabilities

- `puzzles`: the solved-puzzle requirement gains an explanation of why the named idea works, as a
  new observable response beside the name it already gives.

## Impact

- `src/BlzChess.Core/PuzzleThemes.cs`: one sentence per named tag, and a way to ask for it.
- `src/BlzChess.Web/Pages/Play.razor`: the explanation in the reserved legend row on a solved
  puzzle board, announced after the status line.
- `tests/BlzChess.Core.Tests`: the wording pinned, every named idea held to a sentence, and the
  shipped slice and packs held to having one.
- `DESIGN.md`: what the second row says on a solved puzzle. `README.md` and `CHANGELOG.md`
  describe what the player can now read.
- No new dependency, no new data, no change to the puzzle files or the build script.

## Contract

None that another change could break. The puzzle file format is untouched, and no other
capability or consumer reads the theme words.

## Approval

- Gate: L1 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-12-12
- Artifact: openspec/changes/explain-solved-puzzle/specs/puzzles/spec.md sha256:512b0f4d488ff23060796dffa3fcc592de55c3504f7ede7bd0604f48dee333e8
- Artifact: openspec/changes/explain-solved-puzzle/proposal.md sha256:e7c60082cd254ed5e18384c15861e7935678d715a7cf5b3931d31d132af1674e
- Words: "(none)"
