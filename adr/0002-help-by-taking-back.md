# 0002. Help by giving the move back, not by playing worse

- Status: Accepted
- Date: 2026-12-05

## Context

BlzChess is for casual players, and its weakest level is "First game", the one a beginner
or a seven-year-old opens. That level helps: hints are on, nothing grades the player's
moves, and the last move is offered back when a real piece is taken.

The obvious next step is a gentle opponent, one that declines a capture it could make so a
child is not routed by move eight. The pieces are already there to build it. The engine
shim sends `position fen` and `go depth`, Stockfish accepts `searchmoves`, so the app could
ask for the best move that takes nothing. Swapping a capture for a random non-capturing
move would be cheaper still.

Two constraints decide it. The spec says the computer's side SHALL only ever be Stockfish,
and the ladder promises a level is never weaker than the level below it in the same
position. An opponent that declines captures is still Stockfish, but it is not the level it
says it is: "First game" would mean "first game, and it will not take your queen", a rule
the player has to discover and can read as the app being broken.

And it teaches the wrong lesson. A capture is the one moment a beginner can see the
consequence of their own move.

## Decision

We will help by giving the move back, not by making the engine play worse. The engine
always plays the move its own strength chooses. The help is the suggested move, the
sentence that explains a refused tap, the take-back offered when a real piece is taken, and
the level ladder itself.

## Consequences

A child can still be beaten by a capture they did not see coming. The answer is the
take-back: one tap, always offered at the helping level, and it teaches the mistake instead
of hiding it.

No future change may restrict the engine's search, or replace its move with a weaker one,
to make a level feel kinder. A level that should be weaker is weaker in its own settings,
and the ladder's ordering stays true.

The hint and the verdicts stay at full strength for the same reason. A hint that recommends
what the opponent would play, or a grade that depends on the opponent, would tell the
player something untrue about their own move.

## Alternatives

- **Restrict the search to non-capturing moves:** the engine still answers, but the player
  learns a hanging queen is safe, and the level stops matching its name.
- **Take a random non-capturing move instead:** the same lesson, and a random move is often
  a worse blunder than the capture it replaced.
- **One free pass per game:** the child cannot see when it happens or why, so it reads as
  the app losing track rather than as mercy.
- **Make "First game" weaker still:** it already plays mostly random legal moves; below it
  is a level that hands over its pieces, which is the same doping by another route.
- **A separate "kind" level above "First game":** two rungs that mean the same thing to a
  beginner, and the list would have to explain the difference.
