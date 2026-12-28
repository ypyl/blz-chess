// The board's file letters and rank numbers, proved against the markup and stylesheet the app
// ships. A component cannot be unit tested from Node, and the rules behind the board are tested in
// C#; what is left is the picture the page draws: which squares carry which label, that the labels
// stay out of the board's geometry and the square's accessible name, and that their colour reads
// on both square colours.
//
//   node --test tests/web/coordinates.test.mjs

import { test } from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../..");
const page = readFileSync(path.join(ROOT, "src", "BlzChess.Web", "Pages", "Play.razor"), "utf8");
const css = readFileSync(path.join(ROOT, "src", "BlzChess.Web", "wwwroot", "css", "app.css"), "utf8");
const index = readFileSync(path.join(ROOT, "src", "BlzChess.Web", "wwwroot", "index.html"), "utf8");

const between = (text, from, to) => {
  const start = text.indexOf(from);
  const end = text.indexOf(to, start);
  assert.ok(start >= 0 && end > start, `the source has no ${from} before ${to}`);
  return text.slice(start, end);
};

const board = between(page, '<div class="board"', "<div class=\"tray\"");
const coordRule = (css.match(/\.square \.coord\s*\{[^}]*\}/) || [""])[0];

test("the board names every file and rank", () => {
  assert.match(board, /for \(var rank = 7; rank >= 0; rank--\)/, "the board does not walk ranks top to bottom");
  assert.match(board, /for \(var file = 0; file < 8; file\+\+\)/, "the board does not walk files left to right");
  assert.match(
    board,
    /@if \(rank == 0\)\s*\{\s*<span class="coord file" aria-hidden="true">@\(\(char\)\('a' \+ file\)\)<\/span>/,
    "the bottom rank carries no file letter from a to h",
  );
  assert.match(
    board,
    /@if \(file == 0\)\s*\{\s*<span class="coord rank" aria-hidden="true">@\(rank \+ 1\)<\/span>/,
    "the left file carries no rank number from 1 to 8",
  );
});

test("the labels read the same in every language", () => {
  const labels = between(board, "@if (rank == 0)", "</button>");
  assert.match(labels, /'a' \+ file/, "the file letter is not drawn from notation");
  assert.match(labels, /rank \+ 1/, "the rank number is not drawn from notation");
  assert.doesNotMatch(labels, /\bW\(|Phrase\.|Lang\b/, "a label goes through the page's translations");
});

test("the labels are not read twice", () => {
  assert.match(board, /aria-label="@SquareLabel\(square\)"/, "the square no longer names itself");
  const coordSpans = [...board.matchAll(/<span class="coord [^"]*"[^>]*>/g)].map((match) => match[0]);
  assert.equal(coordSpans.length, 2, "the board should declare two label shapes");
  for (const span of coordSpans) {
    assert.match(span, /aria-hidden="true"/, `the label is exposed to a screen reader: ${span}`);
  }
  assert.doesNotMatch(board, /<span class="coord[^"]*"[^>]*aria-label/, "a label names itself beside the square");
});

test("the labels do not change the board", () => {
  assert.match(coordRule, /position:\s*absolute;/, "a label is in flow and can resize a cell");
  assert.match(coordRule, /pointer-events:\s*none;/, "a label can swallow a press meant for the square");
  // Both labels sit inside the button that owns the square, so a press that lands on one still
  // reaches the square's handler, and the rule is out of flow so the grid keeps its 64 equal cells.
  const button = between(board, "@onclick=\"() => OnSquareAsync(square)\">", "</button>");
  assert.match(button, /<span class="coord file"/, "the file label is outside the square button");
  assert.match(button, /<span class="coord rank"/, "the rank label is outside the square button");
  assert.doesNotMatch(coordRule, /(^|[\s;{])(width|height)\s*:/, "the label takes room from the square");
});

test("the labels are readable on both square colours", () => {
  const value = (name) => {
    const match = css.match(new RegExp(`--${name}:[ \\t]*(#[0-9a-fA-F]{6})`));
    assert.ok(match, `the stylesheet has no --${name} colour`);
    return match[1];
  };
  const channel = (c) => {
    const v = parseInt(c, 16) / 255;
    return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4);
  };
  const luminance = (hex) =>
    0.2126 * channel(hex.slice(1, 3)) + 0.7152 * channel(hex.slice(3, 5)) + 0.0722 * channel(hex.slice(5, 7));
  const ratio = (a, b) => {
    const [high, low] = [luminance(a), luminance(b)].sort((x, y) => y - x);
    return (high + 0.05) / (low + 0.05);
  };

  const color = value("page");
  assert.match(coordRule, /color:\s*var\(--page\);/, "the label does not use the page ink its contrast is checked with");
  for (const square of ["board-light", "board-dark"]) {
    const reached = ratio(color, value(square));
    assert.ok(reached >= 4.5, `the label reaches ${reached.toFixed(1)}:1 on ${square}, under the 4.5:1 floor`);
  }
});

test("the loading board stays clean", () => {
  const loading = between(index, '<div class="loading-board"', "</div>");
  assert.doesNotMatch(loading, /coord|class="[^"]*\b(file|rank)\b/, "the loading board draws a coordinate");
  assert.doesNotMatch(loading, /aria-hidden="true">[a-h1-8]<\/span>/, "the loading board shows a letter or number");
});
