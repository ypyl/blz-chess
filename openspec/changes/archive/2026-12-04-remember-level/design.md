# Design

## What is stored, and where

One value: the level's index on the ladder, as a decimal string. It is the ladder's own
identity (`Level.ByIndex` already reads it that way), it is sixteen bytes of the visitor's
browser storage, and it survives a page that is cached by the service worker.

The key is `blz-chess.level`, not `level`. A GitHub Pages site shares its origin with every
other project page the owner publishes, so a bare key would be a name in a namespace the
app does not own.

Browser storage is the only place it goes. Not a cookie (it would be sent to the host on
every request, which is a network round trip for a preference and a second place to keep
the "nothing leaves the browser" promise), not a server (there is none), and not the URL
(a link would carry someone's level to someone else).

## The three pieces

1. `Level.FromStored(string?)` in `BlzChess.Core` reads the value. Anything that is not an
   index on the ladder, including nothing at all, is the weakest level. It is a pure
   function, so the whole decision is a unit test with no browser in it.
2. `wwwroot/js/prefs.js` is the shim that reads and writes the key, and swallows the
   exception a browser throws when storage is refused. It is a plain script beside
   `pointer.js`, loaded from `index.html`, so the service worker caches it with the rest of
   the site.
3. `Pages/Play.razor` asks for the value before it builds the flow, and writes the level in
   play whenever the player picks another one. The start is async because browser storage is
   async in Blazor; the page's first render already waits for the flow, so nothing is drawn
   twice.

The shim has no C# counterpart on purpose. `ProtectedLocalStorage` would encrypt one
integer with a key it has to manage, and it arrives as a NuGet package, which is an L2
dependency for a preference. The plain key is readable by the visitor, who is the only
person it describes.

## Failure modes

- Storage refused (private window, site data blocked, sandboxed iframe): the shim returns
  nothing and the game starts at "Random" as it does today.
- Storage full or read-only: the write fails silently and the choice applies to this visit.
- The storage script missing, or the bridge to it broken: the read answers nothing and the
  game starts at "Random"; the write does not happen and the choice applies to this visit.
- A stale index, a value from another app on the same origin, or hand-edited text: not a
  level, so the weakest one, and the next choice overwrites it.
- Two tabs open at different levels: the last one to change the level is the one that is
  remembered. Nothing else in the app is shared, so nothing else can disagree.

## What is not stored

The game, the moves, the result, the hints switch, and the marks switch. The first three are
the "nothing leaves the browser" promise about a game in progress, and the switches are a
question for the next change if they turn out to be wanted across visits.

## The loading screen

`index.html` holds a placeholder level name for the header row, and the placeholder is
`visibility: hidden`, so it is never shown. It needs no change: the app's own header appears
when Blazor takes over, already at the remembered level.
