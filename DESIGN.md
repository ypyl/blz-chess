# Design

The visual language of the board, and where the pieces come from. The spec states
behavior; this file states look.

## The page

One column, centred, on a dark page. Nothing competes with the board: no
navigation, no sidebar, no footer.

- The board carries its own coordinates like a printed board: the file letters a to h
  from left to right along the bottom rank and the rank numbers 1 to 8 from bottom to
  top along the left file, each in a corner of its edge square in the page's dark ink
  and at the small end of the scale. They are out of flow and take no pointer event,
  so they cannot resize a square or swallow a press meant for it; they are hidden from
  assistive technology because each square already names itself, and they read the
  same in every language. The ink reaches 5.1:1 on the dark square and more on the
  light one. The loading screen keeps its clean board with no text and no number:
  the labels arrive with the game board, so the picture changes without the board
  moving or resizing.

- Page background `#1f1c18`, panels `#262220`, borders `#3a352f`.
- Text `#f4f1e8`, secondary text `#a29c90`, accent `#e8c25a`, deep accent `#c39a35`.
- A mark for a move that gave the game away is `#d96a52`, the one colour the palette did
  not already have. Gold means "the engine likes this" on both arrows and every on-state,
  so a bad move cannot borrow it.
- Board light squares `#f0eed6`, dark squares `#7d945d`.
- The board is square, as wide as the column allows, capped at 34rem, with a soft
  shadow so it sits on the page rather than floating.
- Squares meet with no separator: the two colours are the only division, as on a
  real board. Every cell is the same square whatever stands in it, which is a
  property of the grid, not of the pieces.
- There is no screen between loading and playing: the page opens on a board, and the
  level is a list in the header from the first move. Which level that is belongs to the
  game's behavior, not to this page's shape.
- The header's actions follow the state: "Undo" and "Restart" while a game runs
  (undo is inert at the opening, when there is nothing to take back) and "New game"
  alone once it is over. The pair sits in one slot, so the header has one shape.
- The level list is always enabled: mid-game it changes the opponent's next move,
  after a result it changes the next game's.
- The weakest level, "First game", is the level that helps. It is named for the game and
  not for the player in it: a name that says "child" tells a nine-year-old this is the
  baby one and tells everyone else the bottom rung is not for them. The hint switch opens
  on there, and the marks switch is not drawn at all. Hidden rather than switched off,
  because a child presses every icon on the page, and the one that grades their moves is
  the one this level exists to keep away. The switch that marks moves is the only control
  that comes and goes with the level; the hint switch is the player's once the page has
  opened, and a restart keeps it where they left it.
- When the computer takes a knight or more at that level, the status line says what went
  and the take-back lights up in the accent colour. The words are short on purpose: the
  status is one reserved line with an ellipsis on a narrow window, and "Knight taken.
  Undo?" fits where "Your white knight was taken. Take it back?" does not. The offer adds
  a way back, not a fact: the shelf already shows the piece that went.
- The header holds the level, the language, and the actions, nothing else. The status lives under
  the board, centered, in a slot with its own reserved height, so "Your move",
  "Thinking" and the result take the same room and the board never moves: the shell
  is centred vertically, and a line below the board that grew would shift the board
  above it.
- The language is the header's second list, beside the opponent: a compact list of the codes
  EN, RU, and PL, with the word for "language" as its accessible name. The codes are the same in
  every language, like the names of the squares, and the list is small because the level list
  needs the row. The first visit already opens in the browser's Russian or Polish, so the list is
  for changing the language rather than for finding the page. It uses the level list's styling at
  3.5rem; below 40rem the two lists share the first row and the actions keep the second, because
  one row cannot hold all three without squeezing the level list. A player who reads Russian
  should not have to find the way to it in English. The app's name, the names of the squares, and
  chess notation stay as they are in every language; everything else is translated.
- A phone gets a phone's type size. The page's type scale is derived from the board's width
  so that type and board stay in proportion on a narrow window, and on a phone it lands on
  its floor: 12.8-pixel words inside finger-sized boxes, which read as small whatever the
  boxes do. A coarse pointer is the one signal that says "phone", so there the root size is
  one rem, and everything the scale sizes grows with it: the words, the glyphs, the status
  line, the legend, the shelves. The board does not grow, because it is sized from the
  window.
- Everything a thumb has to hit is at least 48 pixels square while the pointer is coarse:
  the level list, the two switches, and the two words. That rule is in pixels and not in
  rem, the one measurement in the stylesheet that does not scale with the page, because a
  finger is the same size whatever the type scale comes to. 48 is Android's number and it is
  one square of the board on a phone, 49.4 on the Pixel this was measured on, so a control
  is never smaller than a square. Two of them are at least 8 pixels apart, which is Google's
  spacing number and in pixels for the same reason. The board is the one place that stops: a
  square is 46.8 on a 390-pixel phone, because eight of them at 48 need 384 pixels, and a
  chessboard's squares touch each other by definition, which is the case the guidance names
  when it says close-together targets cannot be expanded without overlapping. On the 411
  pixel phone this was measured on a square is 49.4. Below 640 pixels of window width the
  header gives up its one row and takes two, the level and the language across the first and
  the actions under them: a finger-sized list beside a finger-sized language list and four
  finger-sized actions does not fit one row, and the control that gets squeezed is the one to
  be hit. The one link in the app, on the not-found page, gets the same 48-pixel box as a
  button, with its text centred in it.
- The build names itself in the bottom right corner: the release when the build is exactly a
  release, and the release plus what came after it when the build is newer, in the muted
  grey of the status line at the smallest size on the scale. Fixed to the corner rather than
  a last row of the column, because a row would be a fifth reserved line on a page whose
  height has been fought over twice. It takes no pointer event: a label that swallows a drag
  is worse than no label. A build that cannot read a release tag says so instead of naming
  one.
- Selected square: inset accent ring. Legal destination: a small dark dot, or a
  ring when the destination holds a piece.
- The computer's last move is drawn over the board as an arrow in the accent colour,
  from the centre of the square the piece left to the centre it landed on, with a
  head on the destination. The overlay is a child of the board, so its coordinate
  system is the board's: `inset: 0` against a sibling would have spanned the window
  and pinned the arrow to the middle of the page instead. It stays through the player's whole turn and is cleared by
  the player's own move, a take-back, a restart, or a new game. It never takes a
  click.
- Two trays of taken pieces flank the board: the computer's above it, on the side of
  the pieces it still has, and the player's below. Each is one reserved line tall
  whether or not it holds anything, so a capture cannot change the shell's height and
  push the board: the shell is centred, and a row that appeared would move the board
  up. Pieces are listed smallest first and drawn smaller than a piece on the board, so
  the board stays the thing you look at. The shelf is the light square colour, not the
  page: a taken black piece on a near-black page is a black shape on black, which is
  how it shipped once. A black piece reads at 17.9:1 on the shelf, and a white piece
  keeps the dark outline its artwork carries. Each shelf
  carries the total value of the pieces on it, at its right end, pushed by the row rather
  than positioned: the number a player wants is "who is ahead", and the pieces to work it
  out are already on the shelf. A pawn counts 1, knight and bishop 3, rook 5, queen 9.
  An empty shelf shows no number, so an opening board stays quiet.
  A taken piece that a pawn had become carries a small triangle in its corner, in the page's
  ink: a captured second queen is otherwise the same picture as the queen still on the board,
  which is how a player read the shelf as "my queen is gone". The mark sits in the corner
  rather than on the piece, so it cannot pass for the artwork, and it is a triangle and not a
  disc because a disc is the language of the move marks on the board. The shelf has room for
  a corner, not for a word; the words are in the shelf's spoken description, which says
  "promoted". A promoted piece still in play gets no mark: the board already shows it, and a
  second mark on a square would compete with the verdict mark there.
- Two switches in the header are symbols rather than words: a light bulb for hints and a
  speech bubble with a tick for the marks. A switch you hold on is a state, and a word for
  it costs width the header does not have beside the level list on a phone. Each is square
  and carries its name on the button, so a screen reader still hears what the glyph means;
  the header's 44-pixel rule above decides its size. Undo and Restart stay words: they are
  momentary verbs, and the two that stay on when pressed are the two that shrink.
- The hints switch turns on a suggested move: the engine's best move for the player, drawn
  as a dashed, thinner, dimmer version of the same arrow, so "it played there" and "you
  could play there" cannot be confused, including for a reader who cannot separate the two
  colours. Asked at the coach's strength, never the opponent's. The switch is off on load
  and not remembered; a hidden line names the move for a screen reader, because an arrow
  says nothing aloud.
- The board shows one of two things, and the header says which. A puzzle piece at the far end
  of the actions row turns the board into a puzzle and back; it is as far from `Restart` as the
  row allows, because a mis-tap there would end a game. While a puzzle is showing, the level
  list chooses a difficulty band, `Restart` reads `Next puzzle`, and the hint and marks
  switches are not drawn: the engine is not involved in a puzzle, and a control that asks it
  would be a lie. It is the one glyph in the app that is not a chess piece, which is exactly
  what it says.
- A solved puzzle is remembered and not offered again, so the puzzle board has to say when a
  level is finished: the legend row, which is reserved and empty on a puzzle board, carries
  "Every puzzle at this level is solved." in the secondary text colour. It costs no room and it
  answers the one question a finished level raises. There is no count anywhere: a tick that
  says "done" is a bookmark, a number that goes up is a score, and this app has no score.
- On a puzzle board the status line carries the puzzle's words in the row that already carries
  "Your move.": "Not that move. Look again." after a wrong move, and "Solved. A mate in one."
  once it is done, with the idea named in the page's words rather than the published tag. The
  row under it explains the idea in one sentence, "A mate in one ends the game at once: the king
  is attacked and cannot escape.", so a player who does not know the word learns the reason too.
  The sentence may wrap to a second line on a phone, which grows the reserved row once, when the
  puzzle is solved and the board is no longer in play. The band-finished line keeps its place
  beside it. The tray rows stay, empty: a puzzle is one position and has no shelf, and the rows
  are what keeps the board from moving between the two boards.
- The marks switch turns on a verdict on each of your moves: a filled disc in the top corner
  of the square the piece landed on, holding a glyph in the page colour. Best is a star on
  the accent gold, good a tick on the secondary grey, dubious a question mark on the deep
  accent, bad a cross on the brick red. Disc and glyph, rather than a coloured glyph: the
  ratio then does not depend on whether the square underneath is light or dark. The
  four shapes differ, so the marks survive a greyscale screenshot and a colour-blind
  eye, which `DESIGN.md` already required of everything on the board. The disc sits over the computer's arrow and not under it, because the arrow is a
  line and the mark is the thing being read. It is out of flow, so it cannot resize a cell,
  and it carries no words: the board says nothing about the verdict aloud, which is the
  price of a glyph with no text.
- What the four marks mean is said once, under the status, in one row: a small disc and the
  word it stands for, in the secondary text colour. The row keeps its height whether or not
  it holds anything, the way each tray does and for the same reason, so turning the marks on
  cannot move the board; it stays empty while they are off, so a page that never marks a move
  stays quiet. The words are the page's own text, so the four are read aloud, and the discs
  beside them are decorative. This is the line that answers "what is that cross", and it is
  always there rather than behind a hover or a question mark, because a finger has no hover
  and the question arrives while the player is looking at the mark.
- A tap that moves nothing says why, in the status line: "Your king is in check.", "Your
  knight has nowhere to go." when the tapped piece is pinned or blocked in, or "Your
  knight cannot go there." for every other refused tap of a selected piece. The check wins
  because it explains every refused tap in the position at once and it is the rule a
  beginner does not know they are breaking; the piece's own trouble is next, because a
  pinned piece looks exactly like a free one; the rest is deliberately plain, since a
  lesson is not an explanation. All three are under thirty characters, because the status
  line is one reserved line with an ellipsis and half a sentence is worse than none. A tap
  that selects a piece, plays a move, or lands on nothing of the player's says nothing, and
  the sentence goes with the next move. A drag that lands nowhere still says nothing: the
  piece going back is the answer.
- A piece can be picked up and dropped on its destination. Pressing one of the
  player's own pieces takes hold of it once the pointer has travelled 6 CSS pixels,
  and its legal destinations light up while it travels; letting go on one plays the
  move, and letting go anywhere else puts the piece back. The piece in the air is
  drawn under the pointer, centred on it, at the board's own cell size, and the square
  it came from stays visible with its piece dimmed. A press that never travels stays a
  tap, so tapping a piece and tapping its destination works exactly as before.

The app has one size. Everything in the stylesheet is in rem, and the root font-size is
that size. Width decides it and only width, so the board never hands back a smaller square
to make room for the frame: a short window scrolls instead. The floor at 0.8 keeps type
readable and controls tappable on a very narrow screen. So the board, the header, the
buttons, the type, and the shelves scale together rather than the board shrinking inside a
frame built for a bigger one.

Type is the system sans stack. Headings are letterspaced tight; nothing else is
bold except the result line and the level name.

## Mobile

The same column at 96vw. The board takes the full width, the header wraps the status
onto its own row, and nothing needs a horizontal scroll at 390px. The board is also
capped by the viewport height in dynamic units, so a landscape phone holds the whole
board without scrolling either.

The app installs as a PWA: the manifest carries the name, the standalone display,
the app's colours, and the three icon sizes an install prompt asks for.

## The loading screen

Before the app boots, the page shows the board being set up: an empty board of the
app's cream and green, and the thirty-two pieces arriving one at a time from the
white back rank outward, like someone placing them. At the end the board is set,
which is the position the game starts from, so the loading screen and the game share
one picture. The pieces are the indicator; there is no text, no number, nothing else
on the page.

The loading view is laid out as the game view: the same shell, a header row whose
three slots — the level, the language, and the action — are invisible placeholders, and the same
board. Its squares follow the
same parity as the game board, a8 light and a1 dark, because nothing derives it for
the static markup. So the board is the
same size and in the same place before and after the app takes over, and nothing
jumps or resizes at the moment loading ends.

Blazor publishes its progress as a custom property on the document. A short inline
loop reads it, places that share of the thirty-two pieces, and stops the moment
Blazor replaces the loading markup. The pieces are the ones already preloaded for
the board, so nothing extra is fetched.

The elements are the page's own markup in `index.html`, not a component: Blazor
replaces that subtree when it takes over, which is exactly when the wait ends.

## The mark

The icon is the knight from the same piece set, cream on the board's green, filling
the tile so it still reads at 16 pixels in a tab. It is drawn once as
`wwwroot/icon.svg` and rendered from that file to `icon-32.png` (tab),
`icon-180.png` (apple-touch), `icon-192.png` and `icon-512.png` (manifest). The SVG
is the source; the PNGs are output and can be regenerated from it at any time.

No new artwork and no second identity: the app is its pieces.

## Pieces

The Cburnett set, twelve files in `wwwroot/pieces` named `wK.svg`, `wN.svg`, and so
on. Cburnett is CC BY-SA 3.0, compatible with this repository's GPLv3, and the
files come from the Lichess piece sets. Attribution lives in the README and here.

They are flat and drawn for clarity at small sizes, which is why they are used
instead of a 3D set: a board a player looks at for twenty minutes reads better
when the pieces are unambiguous at 40 pixels than when they are pretty at 200.

## Not here yet

Move animations, sound, a theme switch, drag to move, and a
custom-built piece set. Each is a change of its own, and each has to earn its
place on a page that is currently one decision and one board.
