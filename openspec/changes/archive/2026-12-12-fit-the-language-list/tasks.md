# Tasks

- [x] Show the language as a 3.5rem list of EN, RU, and PL, with the translated "language" as its
      accessible name, and carry the same box in the loading shell.
      Verify: `LanguagesTests.ThePlayerCanChooseALanguage` holds the three codes; the page draws
      them for every language; `node --test scripts/language.test.mjs` passes.

- [x] Move the two-row header from 30rem to 40rem, so the level, the language, and the actions
      never share a row they do not fit.
      Verify: the browser measurement at the Russian Beginner and Club levels shows the level
      select's client width at least its text plus padding; `bash scripts/verify.sh` passes.

- [x] Shorten the three Russian ladder names that wrapped, leaving the English identity and the set
      path alone.
      Verify: `LevelTests.EveryLevelIsTranslated` passes, and the Russian page shows the names in
      full at every level.

- [x] Make the layout's "unversioned" fallback follow a language change.
      Verify: `dotnet build` and `dotnet test` pass; the language handler still touches no game
      state, which `scripts/language.test.mjs` holds.

- [x] Record the compact list and the wrap width in `DESIGN.md`.
      Verify: `bash scripts/verify.sh` passes with the docs in place.
