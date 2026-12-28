// The page draws a game on its first render, so every value it draws from has to exist
// before the component is created. A component that waits in initialization renders once
// before the wait ends, and that render is an unhandled error rather than a placeholder:
// a published build shipped exactly that, with the error bar over a working board, while
// `dotnet run` hid it because interop answered in the same tick there.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';

const read = (path) => readFileSync(new URL(path, import.meta.url), 'utf8');
const page = read('../../src/BlzChess.Web/Pages/Play.razor');
const program = read('../../src/BlzChess.Web/Program.cs');

test('The page builds its game before it renders', () => {
  assert.doesNotMatch(
    page,
    /OnInitializedAsync/,
    'an initialization that waits renders the page once, before the game it draws exists',
  );
  assert.match(
    page,
    /protected override void OnInitialized\(\)\s*=>\s*_flow = new GameFlow\(/,
    'the page must build its game in the synchronous initialization',
  );
});

test('The remembered level is read before the app runs', () => {
  const load = program.indexOf('LoadAsync');
  const run = program.indexOf('RunAsync');

  assert.ok(load >= 0, 'Program.cs never asks for the stored level');
  assert.ok(run >= 0, 'Program.cs never runs the host');
  assert.ok(load < run, 'the level has to be known before the host renders the page');
});
