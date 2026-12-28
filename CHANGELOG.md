# Changelog

One entry per user-facing change, newest first, under `## Unreleased`.

## Unreleased

### Changed

- A solved puzzle now explains the idea it was about in one sentence under the board, so a word
  like "fork" comes with its reason. The status line still names the idea in a few words, and
  nothing else about puzzles changed.

- The weakest opponent is called "First game" and it helps instead of testing. The
  suggested move is on from the first move, the switch that marks your moves is not
  offered, and when the computer takes a knight or more the line under the board says
  what went and the take-back lights up. Its strength has not changed, and the other
  five levels behave as they did. A visitor who has never picked a level now opens
  there.

### Added

- The board now shows its file letters a to h along the bottom and rank numbers 1 to 8 along the
  left, so every square can be named by eye. The labels are chess notation, so they read the same
  in every language, and they stay out of the way of the pieces, the arrows, and the moves.

- Russian and Polish. The header carries a language list beside the opponent list, and the whole
  page is in the language you chose: the buttons, the status, the piece names a screen reader
  hears, the results, the words after a refused tap, and what a puzzle was about and why. A first
  visit opens in your browser's Russian or Polish, and in English for every other browser. The
  choice is kept in your browser beside the level and the puzzles you have solved.

- A puzzle level no longer runs out. Each level holds five sets of three hundred puzzles: the app
  carries the first, and when you have solved it, asking for another brings the next one in from
  the same site, with nothing about you in the request. Offline, the page says another set needs a
  connection and the puzzles you have keep working.

- The puzzles you solve are remembered in your browser, and a solved puzzle is not offered
  again until you have solved its whole level. When a level is finished, the page says so, and
  its puzzles stay available. It is a mark, not a score: no count, no streak, and nothing
  leaves the browser.

- Puzzles. The puzzle piece at the end of the header turns the board into a puzzle and back.
  A puzzle shows a position with the other side's move already played, and the move it is
  about is the one the rules allow; a move that is not it is taken back and the line under
  the board asks you to look again. Solving one says what the idea was, in words. The level
  list chooses how hard the puzzles are, from "First game" to "Expert", and nothing about a
  puzzle is stored. The app carries 1,800 puzzles from the Lichess database, which is free to
  use, so a puzzle needs no network.

- A tap that moves no piece now says why, in the line under the board: your king is in
  check, the piece has nowhere to go, or the piece cannot go there. Before, the tap was
  silent and the piece simply stayed where it was, which read as the app ignoring you.

- The page says which version of the app it is running, in the bottom right corner. It is
  the release when you are on a release, and the release plus what came after it when the
  build is newer, so a problem can be reported against the build it happened on. It takes no
  clicks and does not move the board.
- A "Marks" switch tells you how good each of your moves was: a small mark on the square
  the piece landed on, best, good, dubious, or bad, worked out against the move the engine
  would have played. It is judged at full strength whatever opponent you play, so a weak
  opponent cannot make a bad move look fine. Take the move back and play it again and the
  same mark comes back, which is the point: the app is a place to try the other move. It is
  off unless you turn it on, and the opening is left unmarked because there is nothing here
  to judge it with. Under the board, one line says what the four marks mean, in words, so
  nobody has to guess what a cross is.
- A "Hints" switch shows the move the engine considers best for your position, as a
  dashed arrow on the board. It is asked at full strength whatever opponent you play,
  it never plays the move for you, and it is off unless you turn it on.
- The pieces each side has taken are shown beside the board, the computer's above it
  and yours below, so the material on the board and off it can be read at a glance.
  They sit on a pale shelf, which makes the black ones visible on a phone. Each shelf
  shows the value of the pieces on it, so who is ahead in material needs no arithmetic.
- Pieces can be dragged to their square with a mouse or a finger, as well as tapped.
  A piece's legal destinations appear while it is in the air, and letting go anywhere
  else puts the piece back.

### Changed

- A piece in the shelf that you had promoted is marked with a small triangle in its corner.
  A captured second queen used to look exactly like the queen still on the board, so the
  shelf read as "my queen is gone". Its value and its place in the row are unchanged.
- The app remembers the level you picked and opens the next game there, so a reload, a
  fresh tab, and a visit tomorrow all start against the same opponent instead of back at
  the weakest one. Nothing else is remembered: the game in progress is still gone when you
  reload, and the choice is kept in your own browser, never sent anywhere.
- The buttons, the level list, and the words in them are big enough for a thumb. On a touch
  screen the level list, both switches, and both actions are at least 48 pixels square,
  where the switches used to be 32 and the list 25.6 pixels tall, and the page now uses a
  phone's type size rather than the smallest one in its scale, so a label in the header is
  16 pixels instead of 12.8. On a phone the level list takes a row of its own and the
  actions sit under it, because a thumb-sized list and four thumb-sized actions do not fit
  one row. The board is the size it was.
- The page fits a laptop window again, without a scrollbar. The space above and below the
  board is tighter, so the board, the shelves, and the status line sit on one screen where
  the line explaining the marks used to push the page past the bottom. Nothing else changed
  size: the board is still as wide as it was, and the page scrolls only on a window shorter
  than about 780 pixels.
- The two switches in the header are icons rather than words, so the level, both switches,
  and both actions still fit one row on a phone. The names are still there for a screen
  reader.
- The board keeps its size and the page scrolls when the window is too short for it. The
  board is the game, so a short window no longer hands it a smaller square to make room for
  the header and the shelves. The whole page scales with the width of the window, so the
  type, the buttons, and the shelves stay in proportion with the board.
- The levels are called Random, Learner, Beginner, Casual, Club, and Expert. The old
  "No idea how to play" made the dropdown as wide as a sentence and took the room the
  buttons needed. Nothing about how they play changed.
- The app starts a game as soon as it opens, at the weakest level, instead of asking
  for a level first. "New game" after a result starts a fresh game at the level shown,
  and the level list in the header can change the opponent at any time.

### Added

- Take back your last move. The computer's answer goes with it, the position and the
  history return to what they were, and it is your turn again.
- Change the opponent level in the middle of a game. The position, the moves played,
  and whose turn it is stay as they are; only the next computer move is chosen at the
  new level.

- Restart a game in progress: the board goes back to the start at the same level,
  and no result is recorded.

### Changed

- The two switches in the header are icons rather than words, so the level, both switches,
  and both actions still fit one row on a phone. The names are still there for a screen
  reader.
- The app has its own icon, a knight on the board's green, instead of the
  default Blazor logo.

### Fixed

- The computer's move is shown as an arrow on the board, from the square the piece
  left to the one it landed on, so a glance is enough to see what the opponent did.
  The arrow is drawn inside the board: it first shipped anchored to the window and
  floated in the middle of the page.
- The status line, "Your move" and the result, moved from the header to under the
  board, where a player looks while playing. The header keeps the level and the
  actions.
- The phone layout was silently broken: a stray brace in the stylesheet stopped
  every rule after it, including the one that gives the status its own row. The board
  is now also capped by the viewport height, so a landscape phone does not scroll.

### Fixed (older)

- The board no longer flashes the words "white pawn" on its squares while the piece
  images load: the images are decorative, the square already has a label, and the
  twelve of them are preloaded with the page.

- Knights were drawn as kings, because the piece image was chosen by the first
  letter of the piece name and Knight and King share it.

### Added

- Play a game against Stockfish. The page opens on six named levels, from "No idea
  how to play" to "Expert", and choosing one starts a game where you are White.
  The rules refuse illegal moves, the game announces checkmate, stalemate,
  repetition, the fifty-move rule, and insufficient material, and "New game"
  returns to the level list.

- The app: a Blazor WebAssembly PWA shell that installs and serves a BlzChess
  page, with a C# chess rules library and a test project behind it.
- A pipeline that builds, tests, and publishes the site to GitHub Pages on every
  push to `main`.
