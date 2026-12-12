# Design

How the page gets a second and a third language without a new dependency, a culture change, or a
second source of truth for what the app says.

## The words have one owner

Every word the app draws already lives in `BlzChess.Core`, beside the rule that makes it true, so a
test can pin it: `GameResult.Describe`, `MoveRefusal.Explain`, `PuzzleThemes`, `MoveQualityWords`,
`PieceFiles.AltText`, and `Level.Name`. The change keeps that shape and adds a language argument to
those words rather than moving them into markup or resources.

- `Language` is an enum: `English`, `Russian`, `Polish`. An enum and not a record because it is an
  optional parameter's default, and `Language.English` is a compile-time constant.
- `Languages` answers the rest: the code (`en`, `ru`, `pl`), the name each language calls itself
  (`English`, `Русский`, `Polski`), the language a stored code names (or nothing when it names
  none), and the language a browser tag names (`ru-RU` is Russian, `de-DE` is English).
- English is the default on every translated method, so existing call sites and tests keep the
  meaning they had and an untranslated new call cannot silently be blank.

## The fixed words are one catalog

The markup's own sentences — the buttons, the status line, the tray descriptions, the errors, the
not-found page — become `Phrase` values in `PageWords`. One table per language, and `PageWords.Of`
and `PageWords.Format` read it. A phrase with values keeps `{0}` and `{1}` in the table.

That shape is what makes the promise testable: a test walks every `Phrase` and demands a non-empty
Russian and Polish word that differs from the English one. A language with a missing phrase is a
failing test, not a sentence that falls back to English unnoticed.

Words that need grammar are not built from English templates:

- `Level.NameFor(language)` translates the six names. `Level.Name` stays the stable English
  identity, because `PuzzleSets.PathOf` builds a published set's path from it and the stored level is
  an index. Translating the display name must not move a file.
- `PieceWords` carries one row per piece with the nominative, the tray name, the promoted tray
  name, the screen-reader name, and the phrase the status line uses when the piece is taken. Polish
  and Russian agree gender with the piece, so a template with a noun hole would read wrong:
  "Skoczek zabrany" beside "Wieża zabrana", "Конь взят" beside "Ладья взята".
- `MoveRefusal` keeps English's exact sentences as templates and uses the translated nominative for
  the other two, without a possessive: "Skoczek nie może tam pójść.", "Конь не может пойти туда."
- `PuzzleThemes` keeps the tag order and adds a translated `(words, why)` pair per tag. A tag with
  no translation falls back to English, and a test refuses that for every tag the app names.

## The choice is read before the first render

`LanguagePreference` lives in `BlzChess.Web` beside `LevelPreference` and is loaded in `Program.cs`
before `host.RunAsync()`. The page's first render therefore uses the right language and the
`OnInitialized` expression that builds the game stays synchronous; the boot test keeps holding
that.

- The stored code is `blz-chess.language` in the same shim that owns the level and the solved ids.
- No stored value, or one that is not a language, falls through to `navigator.language` through
  `blzPrefs.browserLanguage()`. A refusal to read storage falls through to the same place, so the
  game still opens.
- Choosing a language writes the choice and sets `document.documentElement.lang` through
  `blzPrefs.setLanguage`. The preference updates in memory first, so a browser that refuses the
  write still shows the chosen language for this visit.

## Nothing stays in the old language

Most text is rebuilt from the current language on every render, so a language change updates it
with no extra work. Three sentences are captured as strings when something happens: the refusal
after a refused tap (`GameFlow.Refusal`), the puzzle's wrong-move nudge (`_puzzleSays`), and the
engine or puzzle error (`_error`). The language handler clears all three, and `GameFlow` gains
`ClearRefusal()` for the first. Clearing a sentence is not a game change: no position, move, level,
result, or switch moves. The language handler touches nothing else, which a static test pins.

## The header and the host page

- The language list is the second `select` in the header, using the level list's styling with a
  fixed width, so the level list keeps the flexible share. The header grid gains one column; on a
  phone the level and language share the first row and the actions keep the second. The loading
  shell in `index.html` carries a matching hidden placeholder, so the board does not move when the
  app takes over.
- The loading shell's visible words are split in two. The app's words are the `PageWords` catalog.
  The few the host page draws before the app exists — the hidden placeholders, the framework's
  crash bar, and its reload link — are translated by the same `prefs.js` bootstrap from a small
  shell table, because they are drawn before any C# runs. A test holds the shell table to the keys
  the markup asks for. They are the only words with two owners, and `index.html` marks them with
  `data-i18n` so the set is visible.
- `<html lang>` is set by the bootstrap at load and by `setLanguage` on a change. Square names and
  the app's name are not translated, and the spec says so.

## Not doing

- No `Microsoft.Extensions.Localization`, no `.resx`, no satellite assemblies, and no ICU data.
  Resource localization in a trimmed WebAssembly PWA means loading culture data and a resource
  assembly set for a page that needs three hand-written dictionaries, and a runtime culture switch
  that reaches formatting this app does not use. It is a new platform commitment for the same
  result.
- No translation of the puzzle data files. A puzzle's tags stay as published; the words for them
  live in the catalog.
- No language in the release tag, the manifest, or the level's identity.

## Decisions to revisit

- The browser's first language decides the opening language; a browser listing German first and
  Russian second opens in English. Revisit if the first list of supported languages grows past
  three, where matching the first supported preference becomes worth the rule.
- The language picker is a list in the header, not a flag or a menu. Revisit if the header runs out
  of room at 320 pixels, which the fixed width is chosen to avoid.
