# Mark how good each of the player's moves was

## The engine call returns its own score

`IEngine` today has one method, `BestMoveAsync`, and it returns a `Move`. The engine has
been sending more than that all along: every `info` line before `bestmove` carries
`score cp <n>` or `score mate <n>`, and `engine.js` reads neither.

The method becomes `SearchAsync(fen, level, cancellation)` and returns

```csharp
public sealed record EngineAnswer(int? Cp, int? Mate, Move? Best);
```

with the score exactly as the engine states it: from the side to move. One method, not
two, because a second call that repeats the same search for the score would double the
engine's work for a number the first search already produced. `BestMoveAsync` disappears;
`GameSession` reads `.Best` and keeps its existing fallback to a random legal move when
the engine answers nothing usable, and `GameFlow`'s hint reads `.Best` the same way.

`StockfishEngine` converts a small JSON shape from the module: `best` as a UCI string,
`cp` and `mate` as numbers or null. `engine.js` keeps the last score it saw for the
request in flight, resets it when the search starts, and returns it with the move. A `cp`
line clears any mate and a `mate` line clears any cp, so a search that changes its mind
between iterations cannot report both.

Four test doubles implement the interface and change with it. That is the honest cost of
widening it: `BlzChess.Core` has one engine abstraction and it is only used inside this
repository.

## The four verdicts, from two scores

```csharp
public enum MoveQuality { Best, Good, Dubious, Bad }

public static class MoveGrader
{
    public static MoveQuality? Grade(EngineAnswer? before, EngineAnswer? after, Move played);
    public static double WinPercent(EngineAnswer answer);
}
```

`before` is the position the player was looking at, so its score is the player's. `after`
is the position the player's move produced, where it is the computer's turn, so its score
is the computer's and has to be turned around: `100 - WinPercent(after)`. Getting this
wrong produces a mark that is confidently backwards, which is worse than no mark.

The unit is winning chances, not centipawns. Centipawns are not linear in what they mean:
300 centipawns off a +900 position is noise, and 300 off a level position is a lost game.
A threshold on raw centipawns therefore scolds a player who is winning comfortably, and
the first time that happens the feature loses its authority. Winning chances come from the
logistic lichess publishes for the same job:

```
WinPercent = 50 + 50 * (2 / (1 + exp(-0.00368208 * cp)) - 1)
```

with a mate score counting as 100 for mate in favour and 0 for mate against. The bands are
winning chances given away: under 10 is good, 10 to under 20 is dubious, 20 and over is
bad. Matching the engine's own move is best regardless of the number, which is why a move
that loses two hundredths of a percent is not called best when the engine preferred
something else.

These bands are a dial, not a law. They start where the arithmetic says they should and
get calibrated against real games before the change lands, because the failure that
matters is not being one band off, it is calling a good move bad often enough that the
player stops believing any of them.

A move that mates is best without asking the engine anything: it ended the game, and no
score can improve on that.

## Determinism, which is the whole feature

`Level.Coach` asks for `depth 12` and `movetime 600`, whichever comes first, which is
right for a hint drawn while the player waits and wrong for a judgement. A time-limited
search answers differently on a slow phone, and the feature's premise is that the player
undoes the move and tries again: the same move has to come back with the same verdict or
the retry teaches that the app is arbitrary.

So marking gets its own strength, `Level.Grader` beside `Level.Coach`: skill 20, depth 12,
and a move time of zero, which `engine.js` reads as "no movetime" and sends `go depth 12`
alone. Same depth, one thread, no hash variety between calls: the same position scores
the same, and the same move grades the same.

## One search per half-move, in the player's idle time

A verdict needs two scores, and a player who retries keeps needing the same ones. The
score belongs to the position, not to the move that reached it, so `GameFlow` keeps

```csharp
private readonly Dictionary<string, Task<EngineAnswer?>> _scores;
```

keyed by the position, holding the task rather than the answer, so a request that is still
running is awaited instead of being sent again. A position is asked for once and answers
every later question about itself, including after a take-back, a restart, or a change of
level.

The schedule falls out of that:

- When the switch goes on, ask for the position on the board. That is the first move's
  baseline.
- After the computer has answered and the marking has run, ask for the position the player
  is now looking at. The player is thinking, the engine is idle, and the answer is ready
  before the next move needs it.
- After the player moves, ask for the new position and grade. Usually the baseline is
  already in the cache, so the mark appears one short search after the reply.

That is one new position per half-move, and the work for the player's own move happens in
the pause the player creates. It never delays the computer's move: the reply search is
queued first, the marking search behind it, and each request carries its own position, so
queue order cannot change an answer.

The cache holds every position of the game plus every position a take-back walked back
through, which is tens of entries for a long game. It is cleared when it passes a few
hundred, with a comment saying why.

## Where the mark attaches

`MoveQuality` is Core's, and the mark is

```csharp
public readonly record struct MoveVerdict(Move Move, MoveQuality Quality);
```

Core decides the verdict and the square, and the page draws it. No sentence belongs to it:
the human asked for a glyph and nothing else, so the verdict is a picture and the page's
existing words are not extended.

`GameFlow` grows `Marks`, `Verdict`, `ToggleMarksAsync`, and `GradeAsync` returning
whether the board has something new to show. `GradeAsync` needs the position before the
last move, which the game does not keep: `TryPlayerMove` stashes the FEN and the applied
move immediately before applying it, and the take-back, the restart, and a new game clear
both. The verdict is cleared when a new move is played, so at most one mark is on the
board and it always describes the move just played.

Staleness gets the same treatment as hints: a token per grading request, and an answer
whose token is no longer current is dropped. A verdict painted for a move that has since
been taken back is worse than no verdict.

`PlayAsync` in the page awaits the reply, which paints, then awaits `GradeAsync`, which
does not hold up the reply. Grading is skipped for the computer's moves, for the first
eight half-moves, when the position offered one legal move, and when the switch is off,
in Core, so every one of those is a test rather than a condition in a `.razor` file.

## The header, with four controls

Hints becomes an icon button and the marks switch arrives beside it, both square, both
sized with the app's root font size so they scale with the board, neither smaller than a
comfortable thumb. Their glyphs are inline, decorative, and hidden from assistive
technology, because the accessible name is on the button.

Undo and Restart stay words. The two toggles are states you hold on and off, and they
already carry an accent border when on; the other two are momentary verbs. Splitting the
row that way keeps the header readable, and a phone at 390 points is the measurement that
decides it, because the level list takes whatever the actions do not.

## The mark on the square

A filled disc in the top corner of the destination square, holding a glyph in the page
colour. Filling the disc with the verdict's colour and drawing the glyph in the page
colour makes the contrast independent of the square underneath it, which is otherwise two
problems, one for light squares and one for dark squares, and it is the idiom the taken
piece counter already uses.

| Verdict | Glyph | Disc |
| --- | --- | --- |
| best | star | accent gold |
| good | tick | muted grey |
| dubious | question mark | deep accent |
| bad | cross | a new brick red |

The shapes differ, so the four survive a colour-blind eye and a greyscale screenshot;
`DESIGN.md` already refuses a distinction carried by colour alone. Bad needs a colour the
palette does not have: gold already means "the engine likes this" on two arrows and every
on-state, so bad cannot borrow it without saying the opposite. One new colour, and
`verify.sh` grows the contrast check the tray's shelf already has, one assertion per disc
against the glyph colour.

The mark is an absolutely positioned child of the square button, next to the piece image
that is already there. It cannot change the cell, because every cell is an equal track and
the mark is out of flow; the last two changes were both about nothing moving the board,
and this must not be the one that does.

The mark is `aria-hidden`, so a screen reader hears exactly what it hears today: the
square and whatever stands on it. The verdict is not announced, which is the cost of a
glyph with no words, and it is recorded in the proposal rather than hidden here. The one
thing that must not happen is the glyph being read out as "*" or "star" in the middle of
the board's square list, which is why it is decorative rather than labelled.

## What is not built

No evaluation bar, no running score, no accuracy percentage, no history of marks, no
"brilliant" or "great" tiers, no explanation of why a move was bad, and no marks for the
computer's moves. Each is a decision bigger than this change, and none of them is needed
to tell a beginner that the move they just made was the one they will regret.

Two ceilings get a `shortcut:` marker in the code with their upgrade trigger: no opening
book, so the first eight half-moves are silent, and a fixed depth of 12, which is the
depth at which a quiet positional move can still be mislabelled.
