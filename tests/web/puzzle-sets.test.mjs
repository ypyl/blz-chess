// The build that writes the puzzle sets a release publishes beside the app. What matters is the
// chunking: a set is 300 puzzles or it is not published, because the page works out which set is
// next from the ids it has solved, and that arithmetic assumes a set is whole. What also matters
// is that asking for one set changes nothing about the file the app carries.
//
//   node --test tests/web/puzzle-sets.test.mjs

import { test } from "node:test";
import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from "node:fs";
import { zstdCompressSync } from "node:zlib";
import os from "node:os";
import path from "node:path";
import { fileURLToPath } from "node:url";

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../..");
const SCRIPT = path.join(ROOT, "scripts", "build-puzzles.mjs");

const FEN = "1k3Qnr/ppp4p/8/3r4/3P4/8/Pq4PP/R4RK1 b - - 1 17";
const MOVES = "d5d8 f8d8";

/** A dump row in the published shape: eight columns, popularity and plays above the floor. */
const row = (id, rating) => `${id},${FEN},${MOVES},${rating},80,95,500,hangingPiece mate mateIn1`;

/**
 * The published file is a seekable zstd archive: a skippable frame before each ordinary frame.
 * One of each is the smallest thing the reader accepts, and it is what the script decodes.
 */
function dump(csv) {
  const table = Buffer.from([0x50, 0x2a, 0x4d, 0x18, 0, 0, 0, 0]);
  return Buffer.concat([table, zstdCompressSync(Buffer.from(csv, "utf8"))]);
}

/** A work folder under .tmp, so a failing test leaves nothing behind anywhere else. */
function workspace() {
  const base = path.join(ROOT, ".tmp");
  mkdirSync(base, { recursive: true });
  const dir = mkdtempSync(path.join(base, "puzzle-sets-"));
  return {
    dir,
    from: path.join(dir, "dump.csv.zst"),
    to: path.join(dir, "puzzles.csv"),
    packs: path.join(dir, "puzzles"),
    clean: () => rmSync(dir, { recursive: true, force: true }),
  };
}

function build(dumpRows, sets) {
  const at = workspace();
  const lines = ["id,fen,moves,rating,ratingDeviation,popularity,plays,themes", ...dumpRows];
  writeFileSync(at.from, dump(lines.join("\n") + "\n"));
  execFileSync(
    process.execPath,
    [SCRIPT, "--from", at.from, "--to", at.to, "--packs", at.packs, "--sets", String(sets)],
    { cwd: ROOT, stdio: "pipe" },
  );
  return at;
}

const csvRows = (file) => readFileSync(file, "utf8").trim().split("\n").slice(1);
const ids = (rows) => rows.map((line) => line.split(",")[0]);

const learner = (count) =>
  Array.from({ length: count }, (_, at) => row(`L${String(at).padStart(4, "0")}`, 1000 + (at % 299)));

test("One set writes the carried file and nothing beside it", () => {
  const at = build(learner(400), 1);
  try {
    const carried = csvRows(at.to);

    assert.equal(carried.length, 300, "the carried set is not a set");
    assert.throws(() => readdirSync(at.packs), "a release with one set writes no files beside the app");
  } finally {
    at.clean();
  }
});

test("Three sets write the carried one and two beside it", () => {
  const at = build(learner(900), 3);
  try {
    assert.equal(csvRows(at.to).length, 300, "the carried set is not a set");

    const names = readdirSync(at.packs).sort();
    assert.deepEqual(names, ["learner-set02.csv", "learner-set03.csv"], "the sets are not named for the level and the set");

    const carried = csvRows(at.to);
    const all = [carried];
    for (const name of names) {
      const rows = csvRows(path.join(at.packs, name));
      assert.equal(rows.length, 300, `${name} is not a set`);
      all.push(rows);
    }

    const seen = new Set(ids(all.flat()));
    assert.equal(seen.size, 900, "a puzzle is in more than one set");
  } finally {
    at.clean();
  }
});

test("A set the dump cannot fill is not published", () => {
  // Seven hundred rows fill two sets and a hundred puzzles that are not a set.
  const at = build(learner(700), 3);
  try {
    assert.deepEqual(readdirSync(at.packs), ["learner-set02.csv"], "a short set was published");
  } finally {
    at.clean();
  }
});

test("A rebuild writes the sets it is asked for and no others", () => {
  const at = build(learner(900), 3);
  try {
    assert.equal(readdirSync(at.packs).length, 2);

    execFileSync(
      process.execPath,
      [SCRIPT, "--from", at.from, "--to", at.to, "--packs", at.packs, "--sets", "1"],
      { cwd: ROOT, stdio: "pipe" },
    );

    // A file left over from a larger build would be a level offering puzzles this release does
    // not publish.
    assert.throws(() => readdirSync(at.packs), "a set from the previous build survived");
  } finally {
    at.clean();
  }
});

test("A set count outside what the app reads is refused", () => {
  const at = workspace();
  try {
    writeFileSync(at.from, dump(`${"id,fen,moves,rating,ratingDeviation,popularity,plays,themes\n"}${row("L0001", 1100)}\n`));

    for (const count of ["0", "17", "two"]) {
      assert.throws(
        () => execFileSync(
          process.execPath,
          [SCRIPT, "--from", at.from, "--to", at.to, "--packs", at.packs, "--sets", count],
          { cwd: ROOT, stdio: "pipe" },
        ),
        `--sets ${count} was accepted`,
      );
    }
  } finally {
    at.clean();
  }
});
