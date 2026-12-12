# Proposal

L0. No requirement moves: the page still offers English, Russian, and Polish, still shows every
word in the language in play, and still names the level in play. One commit undoes it, no data is
touched, and nothing is published by this change. A machine proves it with the existing catalog,
level, and preference tests, and `scripts/language.test.mjs` holds the compact language box and the
header's wrap; the browser measurement at every Russian and Polish level then shows the level name
in full. Nothing outside the change depends on it: no schema, no API, no permission model.

## Why

The language list that landed with `add-russian-and-polish` showed each language's full name at a
fixed 8rem. Beside the level list and five actions, inside a 34rem shell, it left the level list
about 88 pixels wide, and the deployed Russian page clipped its own level name to "Первая п…". The
level name is the one control that says what is being played, so a clipped one is a defect, not a
style preference. The header also needed a wider window than 480 pixels before it wrapped, which
squeezed the level list on a narrow desktop before the phone layout took over.

## What Changes

- The language list is a compact list of the codes EN, RU, and PL, 3.5rem wide, with the translated
  word for "language" as its accessible name. The codes read the same in every language, like the
  names of the squares; the first visit already opens in the browser's Russian or Polish, so the
  list is for changing the language rather than finding the page.
- The header wraps to two rows below 40rem, not 30rem, so the level, the language, and the actions
  never squeeze the level list on a narrow desktop. The loading shell's placeholders take the same
  rows.
- The Russian ladder names are shortened where they wrapped: Learner is "Ученик", Beginner is
  "Новичок", and Club is "Клуб". The English identity of every level, and the path a published set
  is fetched from, are unchanged.
- The build's "unversioned" fallback follows a language change, because the layout is its own
  render tree and a page that changes the language does not re-render its parent.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. `skip_specs` is set. The requirement the work leaves intact is **The page can be shown in
English, Russian, or Polish** in `openspec/specs/game/spec.md`: the three languages are still
offered, and the choice is still kept. **Every word the page shows is in the language in play**
also still holds: the codes and the square names are notation, which the requirement already
excepts.

## Impact

- `src/BlzChess.Web/Pages/Play.razor`, `wwwroot/index.html`, and `wwwroot/css/app.css`: the compact
  list, the 40rem wrap, and the matching loading placeholder.
- `src/BlzChess.Core/Languages.cs` and `Level.cs`: the unused display names are removed, and the
  three Russian names are shortened.
- `tests/BlzChess.Core.Tests` and `scripts/language.test.mjs`: the list is held to the three codes,
  and the header keeps its one shape.
- `DESIGN.md`: the compact language list and the new wrap width.
- No new dependency, no new data, no change to the stored keys, the puzzle files, or the level
  ladder's identity.

## Contract

None. The storage keys, the published set paths, and the level's stored index are untouched.
