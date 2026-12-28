// The puzzle mode's page, proved against the markup it ships. A component cannot be unit
// tested from Node, and the rules behind the board are tested in C#; what is left is the one
// wire only the page holds: the control that turns the board into a puzzle, and the promise
// that choosing a band writes nothing down.
//
//   node --test tests/web/puzzles.test.mjs

import { test } from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../..");
const page = readFileSync(path.join(ROOT, "src", "BlzChess.Web", "Pages", "Play.razor"), "utf8");

const between = (from, to) => {
  const start = page.indexOf(from);
  const end = page.indexOf(to, start);
  assert.ok(start >= 0 && end > start, `the page has no ${from}`);
  return page.slice(start, end);
};

test("One control turns the board into a puzzle", () => {
  assert.match(page, /aria-label="@W\(Phrase\.Puzzles\)"/, "no control offers the puzzles");
  assert.match(page, /@onclick="TogglePuzzles"/, "the control does nothing");
  assert.match(page, /aria-pressed="@\(_puzzling/, "the control does not say which board is showing");
  assert.match(page, /class="ghost icon @\(_puzzling \? "on" : null\)"/, "the control shows no state");

  // The engine belongs to the game: on a puzzle board the switch that asks it is not drawn.
  assert.match(page, /@if \(!_puzzling\)\s*\{\s*<button type="button"\s*class="ghost icon @\(_flow\.Hints/, "hints are drawn in puzzle mode");
});

test("Turning to puzzles ends the game in progress", () => {
  const toggle = between("private async Task TogglePuzzles()", "private PuzzleDesk? OpenDesk()");

  // Leaving the puzzles builds a game from scratch, so the one that was in progress is gone
  // rather than paused, and the desk keeps nothing either.
  assert.match(toggle, /_desk\?\.Close\(\)/, "leaving the puzzles keeps the desk");
  assert.match(toggle, /_flow = new GameFlow\(Engine, _levelInPlay\)/, "leaving the puzzles does not start a fresh game");
  assert.doesNotMatch(toggle, /_flow\.Restart\(\)/, "a restart would keep the game in progress");
});

test("The solved puzzles are kept in the browser and nowhere else", () => {
  // Every keep goes through the shim: the page itself never touches localStorage, so there is
  // one place where a refusal is handled and one place a test has to hold.
  assert.doesNotMatch(page, /localStorage/, "the page reads or writes storage itself");
  assert.match(page, /await SolvedPuzzles\.RememberAsync\(run\.Puzzle\.Id\)/, "a solved puzzle is not remembered");
  assert.match(page, /await SolvedPuzzles\.LoadAsync\(\)/, "the solved puzzles are never read");
});

test("The band is not remembered", () => {
  const handler = between("private async Task OnLevelChangedAsync", "private async Task UndoLastMove");

  // The puzzle branch chooses a band for this visit and returns before anything is written.
  const branch = handler.slice(handler.indexOf("if (_puzzling)"), handler.indexOf("if (_flow.ChangeLevel"));
  assert.match(branch, /_desk\?\.Choose\(/, "the list does not choose a band while a puzzle is showing");
  assert.doesNotMatch(branch, /RememberAsync/, "choosing a band writes the level to the browser");
});
