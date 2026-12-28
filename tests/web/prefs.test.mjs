// The browser shim the page reads the remembered level, the solved puzzles, and the language
// through. It is a plain script, not a module, because index.html loads it beside the pointer
// one, so the test runs it in a sandbox with a stub window and a stub storage instead of a
// browser.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import vm from 'node:vm';

const here = new URL('.', import.meta.url);
const source = readFileSync(new URL('../../src/BlzChess.Web/wwwroot/js/prefs.js', here), 'utf8');
const page = readFileSync(new URL('../../src/BlzChess.Web/wwwroot/index.html', here), 'utf8');

// A storage as the shim sees it: the two methods it calls, and nothing else.
function shim(localStorage, extras = {}) {
  const window = {};
  vm.runInNewContext(source, { window, localStorage, ...extras });
  return window.blzPrefs;
}

function memory(initial = {}) {
  const items = new Map(Object.entries(initial));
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

test('A solved puzzle is remembered once and only once', () => {
  const storage = memory();
  const prefs = shim(storage);

  assert.deepEqual([...prefs.solved()], [], 'nothing solved yet');

  prefs.addSolved('0LkeS');
  prefs.addSolved('0LkeS');
  prefs.addSolved('04YLh');

  assert.deepEqual([...prefs.solved()], ['0LkeS', '04YLh']);
  assert.equal(storage.items.get('blz-chess.solved'), '0LkeS,04YLh');
});

test('The solved list stops growing past its limit', () => {
  const storage = memory();
  const prefs = shim(storage);

  for (let index = 0; index < 10005; index++) {
    prefs.addSolved(String(index).padStart(5, '0'));
  }

  const ids = [...prefs.solved()];
  assert.equal(ids.length, 10000, 'the list grew past its limit');
  assert.equal(ids[0], '00005', 'the oldest ids are the ones that go');
  assert.equal(ids[ids.length - 1], '10004');
});

test('A refused solved list costs a mark, not a puzzle', () => {
  const refusal = {
    getItem() {
      throw new Error('The operation is insecure.');
    },
    setItem() {
      throw new Error('The operation is insecure.');
    },
  };
  const prefs = shim(refusal);

  assert.deepEqual([...prefs.solved()], []);
  assert.doesNotThrow(() => prefs.addSolved('0LkeS'));
});

test('The language is kept between visits', () => {
  const storage = memory();
  const first = shim(storage);

  assert.equal(first.language(), null, 'nothing chosen yet');

  first.setLanguage('pl');

  const next = shim(storage);

  assert.equal(next.language(), 'pl');
  assert.equal(storage.items.get('blz-chess.language'), 'pl');
});

test('The page tells assistive technology which language it is in', () => {
  const document = {
    documentElement: { lang: 'en' },
    querySelectorAll: () => [],
  };
  const prefs = shim(memory(), { document, navigator: { language: 'ru-RU' } });

  assert.equal(document.documentElement.lang, 'ru', 'the browser language is used on a first visit');

  prefs.setLanguage('pl');

  assert.equal(document.documentElement.lang, 'pl', 'the chosen language is declared at once');
});

test('A language that cannot be read is not used', () => {
  const document = {
    documentElement: { lang: 'en' },
    querySelectorAll: () => [],
  };

  shim(memory({ 'blz-chess.language': 'de' }), { document, navigator: { language: 'pl-PL' } });

  assert.equal(document.documentElement.lang, 'pl', 'a value the page does not offer falls back to the browser');
});

test('Nothing but the level, the language, and the solved puzzles is kept', () => {
  const storage = memory();
  const prefs = shim(storage);

  prefs.setLevel(4);
  prefs.setLanguage('ru');
  prefs.addSolved('0LkeS');

  assert.deepEqual(
    [...storage.items.keys()].sort(),
    ['blz-chess.language', 'blz-chess.level', 'blz-chess.solved'],
    'a key the app does not need was written',
  );

  const reloaded = shim(storage);

  assert.equal(reloaded.level(), '4');
  assert.equal(reloaded.language(), 'ru');
  assert.deepEqual([...reloaded.solved()], ['0LkeS']);
});

test('The shell is translated before the app boots', () => {
  const keys = [...page.matchAll(/data-i18n="([^"]+)"/g)].map((match) => match[1]);
  assert.ok(keys.length > 0, 'the host page marks none of its words');

  const english = {};
  for (const code of ['en', 'ru', 'pl']) {
    const elements = keys.map((key) => ({ dataset: { i18n: key }, textContent: `untranslated:${key}` }));
    const document = { documentElement: { lang: 'xx' }, querySelectorAll: () => elements };

    shim(memory({ 'blz-chess.language': code }), { document, navigator: { language: 'de-DE' } });

    assert.equal(document.documentElement.lang, code);

    for (const element of elements) {
      const key = element.dataset.i18n;
      assert.notEqual(element.textContent, `untranslated:${key}`, `${code} has no word for ${key}`);
      if (code === 'en') {
        english[key] = element.textContent;
      } else {
        assert.notEqual(element.textContent, english[key], `${code} still says the English ${key}`);
      }
    }
  }
});

test('The page loads the shim', () => {
  // Without this line nothing is ever remembered, and every other test here would still
  // pass, because they run the file rather than the page.
  assert.match(page, /<script src="js\/prefs\.js"><\/script>/);
});
