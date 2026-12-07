#!/usr/bin/env node
// Builds the puzzle slice the app carries from the published Lichess dump.
//
//   node scripts/build-puzzles.mjs [--from <lichess_db_puzzle.csv.zst>] [--to <out.csv>]
//
// The dump is CC0 and about 311 MB compressed; the slice it writes is a few hundred
// kilobytes and is committed, because the app loads nothing from anyone else's host and has
// no server to refresh a cache. The rules are here so the slice is reproducible: the same
// dump always produces the same file.
//
// A row is kept when it is a good puzzle of a length a person will sit through, the solver is
// White (this app has one board orientation), and it falls in one of the six bands the level
// names stand for. The best-liked rows of each band are taken, then each band is written from
// its easiest puzzle to its hardest, so walking a band gets harder as you go.

import { openSync, readSync, closeSync, writeFileSync, statSync } from 'node:fs';
import { zstdDecompressSync } from 'node:zlib';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');

const args = process.argv.slice(2);
const option = (name, fallback) => {
  const at = args.indexOf(`--${name}`);
  return at >= 0 && args[at + 1] ? args[at + 1] : fallback;
};

const from = option('from', path.join(ROOT, '.tmp', 'lichess_db_puzzle.csv.zst'));
const to = option('to', path.join(ROOT, 'src', 'BlzChess.Web', 'Data', 'puzzles.csv'));

// Must match PuzzleBands in BlzChess.Core: the app's test holds the slice to that table.
const BANDS = [
  { name: 'First game', atLeast: 0, below: 1000 },
  { name: 'Learner', atLeast: 1000, below: 1300 },
  { name: 'Beginner', atLeast: 1300, below: 1600 },
  { name: 'Casual', atLeast: 1600, below: 1900 },
  { name: 'Club', atLeast: 1900, below: 2200 },
  { name: 'Expert', atLeast: 2200, below: Number.MAX_SAFE_INTEGER },
];

const PER_BAND = 300;
const MIN_POPULARITY = 90;
const MIN_PLAYS = 500;
const MAX_PLAYER_MOVES = 4;

/* ---------- reading the dump ---------- */

// The published file is a seekable zstd archive: a skippable frame (a seek table) before each
// ordinary zstd frame. Node's streaming decoder stops at the first skippable frame, and the
// whole dump decompressed at once is over a gigabyte, so each frame is decoded on its own.
// The offsets of those frames are the skippable frame magics, which is all this needs.
const SKIPPABLE_MAGIC = Buffer.from([0x50, 0x2a, 0x4d, 0x18]);

function frameTables(file) {
  const fd = openSync(file, 'r');
  const { size } = statSync(file);
  const chunk = Buffer.alloc(1 << 24);
  const tables = [];
  let at = 0;
  let carry = 0;
  try {
    while (at < size) {
      const read = readSync(fd, chunk, carry, chunk.length - carry, at);
      if (!read) break;
      const filled = carry + read;
      let hit = chunk.indexOf(SKIPPABLE_MAGIC);
      while (hit >= 0 && hit + 8 <= filled) {
        tables.push({ at: at - carry + hit, size: chunk.readUInt32LE(hit + 4) });
        hit = chunk.indexOf(SKIPPABLE_MAGIC, hit + 4);
      }
      at += read;
      carry = Math.min(3, filled);
      chunk.copy(chunk, 0, filled - carry, filled);
    }
  } finally {
    closeSync(fd);
  }
  return tables;
}

function* dumpRows(file) {
  const fd = openSync(file, 'r');
  const { size } = statSync(file);
  const tables = frameTables(file);
  let carry = '';
  try {
    for (let i = 0; i < tables.length; i++) {
      const start = tables[i].at + 8 + tables[i].size;
      const end = i + 1 < tables.length ? tables[i + 1].at : size;
      if (end <= start) continue;
      const compressed = Buffer.alloc(end - start);
      readSync(fd, compressed, 0, compressed.length, start);
      const text = carry + zstdDecompressSync(compressed).toString('utf8');
      const lines = text.split('\n');
      carry = lines.pop();
      yield* lines;
    }
  } finally {
    closeSync(fd);
  }
  if (carry.length > 0) yield carry;
}

/* ---------- choosing ---------- */

const bandOf = (rating) => BANDS.findIndex((band) => rating >= band.atLeast && rating < band.below);

/** The slice is sorted by popularity, then id: a total order the same dump replays into. */
const byPopularity = (a, b) => b.popularity - a.popularity || (a.id < b.id ? -1 : a.id > b.id ? 1 : 0);
const byRating = (a, b) => a.rating - b.rating || (a.id < b.id ? -1 : a.id > b.id ? 1 : 0);

const kept = BANDS.map(() => []);
let rows = 0;

for (const line of dumpRows(from)) {
  rows++;
  // The dump's own field count moved when a DailyDate column was added, so the first eight
  // are read and anything shorter is not a row.
  const f = line.split(',');
  if (f.length < 8) continue;

  const [id, fen, moves, rating, , popularity, plays, themes] = f;
  const rated = Number(rating);
  const liked = Number(popularity);
  const played = Number(plays);
  if (!Number.isFinite(rated) || liked < MIN_POPULARITY || played < MIN_PLAYS) continue;

  // The board has one orientation and the player is always White, so the side to move in the
  // published position has to be Black: the puzzle is then shown after its setup move.
  if (fen.split(' ')[1] !== 'b') continue;

  const halfMoves = moves.split(' ').filter(Boolean);
  if ((halfMoves.length - 1) / 2 > MAX_PLAYER_MOVES) continue;

  const band = bandOf(rated);
  if (band < 0) continue;

  kept[band].push({ id, fen, moves, rating: rated, themes, popularity: liked });
  if (kept[band].length > PER_BAND * 8) {
    kept[band].sort(byPopularity);
    kept[band].length = PER_BAND;
  }
}

const out = ['id,fen,moves,rating,themes'];
const counts = [];
for (let band = 0; band < BANDS.length; band++) {
  const best = kept[band].sort(byPopularity).slice(0, PER_BAND).sort(byRating);
  counts.push(`${BANDS[band].name}: ${best.length}`);
  for (const row of best) {
    out.push([row.id, row.fen, row.moves, row.rating, row.themes].join(','));
  }
}

writeFileSync(to, `${out.join('\n')}\n`, 'utf8');

console.log(`read ${rows} rows`);
for (const line of counts) console.log(`  ${line}`);
console.log(`wrote ${out.length - 1} puzzles to ${path.relative(ROOT, to).split(path.sep).join('/')}`);
