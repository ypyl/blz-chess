// The language is read before the page exists, like the level, and choosing another one changes
// only words. These are the two things a browser test would have to prove and a static test can
// hold: the load order in Program.cs, and a handler that touches no game state.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';

const read = (path) => readFileSync(new URL(path, import.meta.url), 'utf8');
const page = read('../src/BlzChess.Web/Pages/Play.razor');
const program = read('../src/BlzChess.Web/Program.cs');
const index = read('../src/BlzChess.Web/wwwroot/index.html');
const prefs = read('../src/BlzChess.Web/wwwroot/js/prefs.js');

test('The language is read before the app runs', () => {
  const load = program.indexOf('LanguagePreference>().LoadAsync');
  const run = program.indexOf('host.RunAsync');

  assert.ok(load >= 0, 'Program.cs never asks for the remembered language');
  assert.ok(run >= 0, 'Program.cs never runs the host');
  assert.ok(load < run, 'the language has to be known before the first render');
});

test('The page offers every language', () => {
  assert.match(page, /class="level-select language-select"/, 'the header has no language list');
  assert.match(page, /Languages\.All/, 'the list does not offer the languages the app has');
  assert.match(page, /OnLanguageChangedAsync/, 'the list does not handle a choice');
  assert.match(page, /LanguagePreference\.Current/, 'the page does not draw the language in play');
});

test('The page declares the language it is shown in', () => {
  assert.match(index, /<html lang="[a-z]{2}"/, 'the shell declares no language');
  assert.match(prefs, /document\.documentElement\.lang/, 'the shim never declares the language');
  assert.ok(
    index.indexOf('js/prefs.js') < index.indexOf('_framework/'),
    'the shell is worded after the app starts, which is a flash of the wrong language',
  );
});

test('Changing the language changes nothing in the game', () => {
  const start = page.indexOf('private async Task OnLanguageChangedAsync');
  const end = page.indexOf('private async Task UndoLastMove');
  assert.ok(start >= 0 && end > start, 'the language handler is not where the test can read it');

  const body = page.slice(start, end);
  const flowCalls = [...body.matchAll(/_flow\.(\w+)/g)].map((match) => match[1]);

  assert.deepEqual(flowCalls, ['ClearRefusal'], 'the language handler touched the game');
  assert.doesNotMatch(body, /_desk|OpenDesk|NextPuzzle|PlayAsync/, 'the language handler touched the puzzle');
});

test('The page draws its words from the catalog', () => {
  // The words that used to be written into the markup. A language change cannot reach a literal
  // left behind, so the plan's promise is only true when these are gone.
  for (const phrase of [
    'Your move.',
    'Thinking…',
    'No puzzle.',
    'Not that move. Look again.',
    'Solved.',
    'Another set needs a connection.',
    'The computer stopped answering. Start a new game.',
  ]) {
    assert.ok(!page.includes(`"${phrase}"`), `Play.razor still holds the literal ${phrase}`);
  }

  for (const word of ['Undo', 'Restart', 'New game', 'Next puzzle', 'Hints', 'Marks', 'Puzzles']) {
    assert.doesNotMatch(page, new RegExp(`>\\s*${word}\\s*<`), `Play.razor still draws ${word}`);
    assert.ok(!page.includes(`aria-label="${word}"`), `Play.razor still names ${word} in English`);
  }
});
