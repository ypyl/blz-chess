# Tasks

## 1. Read the level before the page exists

- [x] 1.1 `LevelPreference` owns the browser storage: `LoadAsync` sets the opening level from
      whatever the browser holds, and `RememberAsync` writes the level in play. Both treat a
      browser that will not answer as no preference, so neither can stop the app. Verified by
      reading the two call sites in `Program.cs` and `Play.razor`, and by the browser refusing
      storage in `scripts/prefs.test.mjs`.
- [x] 1.2 `Program.cs` awaits `LoadAsync` before `RunAsync`, so the value exists before the
      page is built. Verified by `scripts/boot.test.mjs`.
- [x] 1.3 `Play.razor` builds its game in a synchronous `OnInitialized` from that value and
      writes the chosen level through `LevelPreference`. Verified by `scripts/boot.test.mjs`,
      which fails on an async initialization, and by the page rendering at the remembered
      level with no console error.

## 2. Prove it in the build that shipped it

- [x] 2.1 Reproduce on a published build before the fix: `dotnet publish` to a local folder,
      serve it, open it, and read the console. Verified: `NullReferenceException` in
      `Play.BuildRenderTree` and the error bar visible.
- [x] 2.2 The same published build after the fix: no console error, the error element
      computed `display: none`, and the stored level on the first render. Verified in the
      browser, on the published output, not on `dotnet run`.

## 3. Record what it taught

- [x] 3.1 `CONVENTIONS.md` gets the rule: a page resolves what it draws before it renders,
      and a component never waits in initialization for a value it needs to draw itself.
      Verified by reading it.
- [x] 3.2 `AGENTS.md` **Known escalations** gets the boot-path category, dated, with the
      reason: verification of a boot-path change includes a published build. Verified by
      reading it.
- [x] 3.3 `CHANGELOG.md` is unchanged: the entry for the remembered level already describes
      the behavior, and no release has shipped either state.

## 4. Verify and land

- [x] 4.1 `bash scripts/verify.sh` with the new check, `review-change`, and its security
      checklist, because the change touches what the browser stores.
- [x] 4.2 Archive, commit, push the branch, watch CI, merge, push trunk, watch the deploy and
      the smoke run.
