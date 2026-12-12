# Proposal

L1. Observable behavior changes: the page gains a language and shows every word in it, which is a
new response from the `game` capability. One commit reverses it, no data is touched, and nothing is
published. A machine can prove it: every phrase the page can draw is one entry in a catalog, so a
test can demand a Russian and a Polish word for each, and can demand that no word is left in the
language before it; the browser shim is tested in a sandbox as the level preference already is.
Nothing outside the change depends on it: no schema, no API, no permission model, and the puzzle
files, the level ladder, and the storage keys of the game itself do not move.

## Why

The page is written in English and offers no other language. A Russian or Polish speaker who wants
a game or one puzzle has to read the instructions, the results, the piece names, and the
explanations in a second language. The product is chess for a casual player, and the words are most
of what a beginner is given: "Your knight cannot go there", "A fork attacks two pieces at once",
the name of the opponent. English-only excludes the players who need those words most.

## What Changes

- The header gains a language list beside the opponent list: **English**, **Русский**, **Polski**.
- A visit opens in the language the player last chose. A first visit opens in the browser's
  language when it is Russian or Polish, and in English for every other browser language.
- Every word the app draws is translated: the levels, the pieces and the squares a screen reader
  hears, the buttons and their titles, the status line, the result, the refusal after a refused
  tap, the tray descriptions, the mark legend, the puzzle status and its explanation, and the
  error sentences.
- A language the app does not offer is treated as no choice, not as a broken page. A browser that
  refuses storage still opens a game, with the language it can detect.
- The page declares the language it is shown in, and the words the host page shows before the app
  boots are translated too.
- The language is the third thing kept between visits, beside the level and the solved puzzles,
  and it is kept in the visitor's browser and nowhere else.

## Capabilities

### New Capabilities

None. This extends the behavior the `game` capability already owns: the page, its words, and what
it keeps between visits. The `puzzles` capability keeps its behavior; its words are translated by
the same page language.

### Modified Capabilities

- `game`: the page gains a language choice, a rule for the language it opens in, a promise that
  every word it shows is in that language, and the language joins the level and the solved puzzles
  as the only things kept between visits.

## Impact

- `src/BlzChess.Core`: a language identity and its native names; one catalog for the page's fixed
  words; translated level names, piece names, result sentences, refusals, mark words, and puzzle
  themes, with English remaining the default so existing callers and tests keep their meaning.
- `src/BlzChess.Web`: the language list in the header; a preference read before the first render,
  like the level; the document language; and the browser shim that reads and writes the choice.
- `src/BlzChess.Web/wwwroot/index.html` and `prefs.js`: the pre-boot language and the few words the
  host page shows before the app exists.
- `tests/BlzChess.Core.Tests` and `scripts/prefs.test.mjs` / `scripts/language.test.mjs`: the
  catalog held complete in all three languages, the translations pinned, and the shim tested.
- `DESIGN.md`, `README.md`, and `CHANGELOG.md`: the header with a language, and what a player can
  now read.
- No new dependency, no new data, no change to the puzzle files, the level ladder's identity, or
  the storage keys that already exist.

## Contract

None that another change could break. The puzzle file format, the set paths, and the level ladder's
stored index are untouched. The only new key is `blz-chess.language`, beside the two the app
already owns.

## Approval

- Gate: L1 delta spec
- Approved by: Yauhen Pyl
- Approved at: 2026-12-12
- Artifact: openspec/changes/add-russian-and-polish/specs/game/spec.md sha256:739dd2439bf7864a9f474d060355c2f641be2964915dec18688bc22fa9aa7912
- Artifact: openspec/changes/add-russian-and-polish/proposal.md sha256:5bf994e2f47d78e836a86b5ea1a2f647004992d6ad95e8ca93a4989ff753fe71
- Words: "(none)"
