# Tasks

## 1. The language itself

- [ ] Add `Language` and `Languages` to `BlzChess.Core` with the three codes, the native names, a
      stored-code lookup that returns nothing for a value it does not offer, and a browser-tag
      lookup that answers English for every language the app does not offer.
      Verify: `LanguagesTests` covers `ru-RU`, `pl`, `en-GB`, `de-DE`, `null`, and `xx`; `dotnet
      test` passes.

## 2. The page's fixed words

- [ ] Add `Phrase` and `PageWords` with one table per language for every sentence the page draws
      that is not already owned by a rules class.
      Verify: `PageWordsTests.EveryPhraseIsTranslated` walks every `Phrase` and demands a
      non-empty Russian and Polish word that differs from English; `PageWordsTests` also pins the
      English text of the sentences the page already showed, so the English page does not move.

## 3. The words beside their rules

- [ ] Translate the level names through `Level.NameFor`, keeping `Level.Name` as the stable
      identity the set path is built from.
- [ ] Translate the pieces through `PieceWords`: nominative, tray name, promoted tray name,
      screen-reader name, and the taken phrase, with gender agreement in Polish and Russian.
- [ ] Translate `GameResult.Describe`, `MoveRefusal.Explain`, `MoveQualityWords.Of`, and
      `PuzzleThemes.Describe`/`Explain`, with English remaining the default.
      Verify: `LevelTests.EveryLevelIsTranslated`, `PieceWordsTests.EveryPieceIsTranslated`,
      `GameTests` translated results, `MoveRefusalTests` translated refusals,
      `MoveQualityWordsTests.TheFourWordsAreDifferentInEveryLanguage`, and
      `PuzzleThemesTests.EveryNamedThemeIsTranslated`; every shipped puzzle still names and explains
      its idea in all three languages; `dotnet test` passes.

## 4. Choosing and keeping the language

- [ ] Add `LanguagePreference` in `BlzChess.Web`, register it, and load it in `Program.cs` before
      `host.RunAsync()`.
- [ ] Add `blz-chess.language` to `prefs.js` with `language`, `browserLanguage`, `setLanguage`, and
      `setDocumentLanguage`; keep every storage call guarded.
- [ ] Show the language list in the header, style it beside the level list on both header layouts,
      and add the matching hidden placeholder to the loading shell.
- [ ] Replace every literal in the page, the layout, and the not-found page with the catalog; clear
      the refusal, the puzzle nudge, and the error when the language changes.
- [ ] Translate the host page's few pre-boot words through `data-i18n` and the shell table in
      `prefs.js`.
      Verify: `prefs.test.mjs` proves the choice survives a reload, sets the document language, and
      keeps the level and solved ids untouched; `language.test.mjs` proves the preference is read
      before the app runs, that the language handler mutates no game state, and that the shell
      table covers the markup's `data-i18n` keys; `bash scripts/verify.sh` passes.

## 5. The record

- [ ] Add the scenario tests named by the delta spec: `the page opens in the browser's language`,
      `the player can choose a language`, `the language is kept between visits`, `a language that
      cannot be read is not used`, `choosing a language changes every word`, `the page tells
      assistive technology which language it is in`, `changing the language changes nothing in the
      game`, and `nothing but the level, the language, and the solved puzzles is kept`.
- [ ] Record the language choice, the header's language list, and the translated page in
      `DESIGN.md`; the three languages in `README.md`; and a user-facing entry under `##
      Unreleased` in `CHANGELOG.md`.
      Verify: `bash scripts/check-change.sh` passes, including the scenario-title check, and
      `bash scripts/verify.sh` reports the lint, build, and test results.
