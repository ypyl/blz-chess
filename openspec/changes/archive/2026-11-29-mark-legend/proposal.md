# Say what the marks mean

L1

## Why

The four marks ship as pictures and nothing else. A player who has never seen a chess site's
move annotations sees a tick, a question mark, and a cross appear on their own squares and
has to guess. The switch is called "Marks", which says that something is being marked and
not what a cross means. The glyphs were a deliberate call, and the call was made before
anyone looked at four unfamiliar discs on a board.

The same gap has an accessibility side: a picture of a verdict is not a verdict for a
player using a screen reader. The square's name still says only "d4, white pawn".

## What Changes

One line under the board, under the status, saying what each mark means, in words, next to
the mark itself: star best, tick good, question mark dubious, cross bad. The line's height is
reserved the way each tray's is, so turning the marks switch on cannot move the board, and
it stays empty while the marks are off. It reads as words on the page, so it also tells a
screen reader what the marks on the squares mean.

The four words live with the rest of the app's words, in Core, where a test can pin them,
and the mark is drawn by one component used both on the square and in the line, so the
legend cannot drift from the thing it explains.

Nothing about how a move is judged changes, and the mark itself still carries no words.

## Routing

0. **Observable behavior changes?** Yes. The page gains a line explaining the marks, in
   words, and it is read out loud. A new requirement in the spec.
1. **Can it be undone easily?** Yes: one branch, no stored data, no dependency, no contract.
2. **Can a machine prove it?** Partly, and the split is honest. The four words, and that no
   two marks share one, are Core tests. That the line appears only while the marks are on,
   that it is text rather than a picture, and that turning the switch on moves nothing, are
   measured in a browser and recorded in the tasks, the way the arrow's look was.
3. **Does anything outside depend on it?** No. The delta spec is the only contract and this
   change extends it.

Level **L1**: observable behavior changes, what can be proven by a machine is proven, and
what cannot is a visual check with the numbers written down.

## Capabilities

`game`. One added requirement: the page says what the marks mean, with two scenarios.

## Impact

`MoveQuality` gains its words, in Core, beside the grader. The page gains a component for the
mark, used on the square and in the line, and the explanation row under the status.
`DESIGN.md` gains the row and its reserved height; `CHANGELOG.md` the user-facing line.

The other contract is none: no schema, no API, no permission model.

## Assumptions

- Always on, not behind a "?" or a hover tooltip. The moment a player wonders what a cross
  means is the moment the line should already be there, and a tooltip is not available to a
  finger or to a screen reader.
- The words are the plain ones: best, good, dubious, bad. They were chosen when the four
  verdicts were chosen, and the line is not the place to rename them.
- The line does not appear while the marks are off. Its height is reserved either way, so
  the board is still, and a page that never turns the marks on stays quiet.

## Approval

- Gate: L1 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-11-29
- Artifact: openspec/changes/mark-legend/specs/game/spec.md sha256:b699b417e5bad98469af8009b46908dddc8a46ced40c715104b981e69f0602d1
- Artifact: openspec/changes/mark-legend/proposal.md sha256:d754727ccdfc4ec39a244a571499c7125f2ed2a977369871a564a5fe8ec9ccdb
- Words: "(none)"
