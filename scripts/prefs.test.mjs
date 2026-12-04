// The browser shim the page reads the remembered level through. It is a plain script,
// not a module, because index.html loads it beside the pointer one, so the test runs it
// in a sandbox with a stub window and a stub storage instead of a browser.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import vm from 'node:vm';

const here = new URL('.', import.meta.url);
const source = readFileSync(new URL('../src/BlzChess.Web/wwwroot/js/prefs.js', here), 'utf8');
const page = readFileSync(new URL('../src/BlzChess.Web/wwwroot/index.html', here), 'utf8');

// A storage as the shim sees it: the two methods it calls, and nothing else.
function shim(localStorage) {
  const window = {};
  vm.runInNewContext(source, { window, localStorage });
  return window.blzPrefs;
}

function memory() {
  const items = new Map();
  return {
    items,
    getItem: (key) => (items.has(key) ? items.get(key) : null),
    setItem: (key, value) => items.set(key, value),
  };
}

test('The level a player chose comes back on its own', () => {
  const prefs = shim(memory());

  assert.equal(prefs.level(), null, 'nothing stored yet');

  prefs.setLevel(4);

  assert.equal(prefs.level(), '4');
});

test('The key belongs to the app, not to the origin', () => {
  // A project page shares its storage with every other project page on the origin, so
  // a bare "level" would be a name in someone else's namespace.
  const storage = memory();
  const prefs = shim(storage);

  prefs.setLevel(2);

  assert.deepEqual([...storage.items.keys()], ['blz-chess.level']);
});

test('The game starts anyway when the browser refuses storage', () => {
  const refusal = {
    getItem() {
      throw new Error('The operation is insecure.');
    },
    setItem() {
      throw new Error('The operation is insecure.');
    },
  };
  const prefs = shim(refusal);

  assert.equal(prefs.level(), null, 'a refusal reads as nothing remembered');
  assert.doesNotThrow(() => prefs.setLevel(3), 'a refusal must not reach the page');
});

test('The page loads the shim', () => {
  // Without this line nothing is ever remembered, and every other test here would still
  // pass, because they run the file rather than the page.
  assert.match(page, /<script src="js\/prefs\.js"><\/script>/);
});
