// The three things the app keeps between visits: the level the player chose, as its index on
// the ladder in BlzChess.Core; the ids of the puzzles that player has solved; and the language
// the page is shown in. The C# side treats anything it cannot read as the weakest level, as no
// puzzles solved, and as no language chosen, so a stale value costs a browser key and not a game.
const storageKey = 'blz-chess.level';
const solvedKey = 'blz-chess.solved';
const languageKey = 'blz-chess.language';

// Bounded well past the slice: eighteen hundred ids are about eleven kilobytes, and a rebuilt
// slice must not be able to grow this without limit. When it is reached the oldest go first,
// which is the least surprising thing a bookmark list can do.
// shortcut: the solved list holds ten thousand ids, raise it when a slice is bigger than that
const solvedLimit = 10000;

// The words the host page draws before the app exists: the hidden loading placeholders and the
// framework's crash bar. Everything the app itself draws comes from the C# catalog, so these are
// the only words with a second owner. index.html marks each one with data-i18n.
const shellWords = {
  en: {
    random: 'Random',
    restart: 'Restart',
    yourMove: 'Your move.',
    error: 'An unhandled error has occurred.',
    reload: 'Reload',
  },
  ru: {
    random: 'Случайно',
    restart: 'Заново',
    yourMove: 'Ваш ход.',
    error: 'Произошла непредвиденная ошибка.',
    reload: 'Перезагрузить',
  },
  pl: {
    random: 'Losowo',
    restart: 'Od nowa',
    yourMove: 'Twój ruch.',
    error: 'Wystąpił nieoczekiwany błąd.',
    reload: 'Odśwież',
  },
};

const languages = ['en', 'ru', 'pl'];

function primary(tag) {
  return String(tag || '').trim().toLowerCase().split('-')[0];
}

// The choice wins. With no choice, a Russian or Polish browser gets its own language and every
// other browser gets English, which is the language the page has always opened in.
function choose(stored, browser) {
  if (languages.includes(primary(stored))) {
    return primary(stored);
  }

  const fromBrowser = primary(browser);
  return fromBrowser === 'ru' || fromBrowser === 'pl' ? fromBrowser : 'en';
}

// Tell assistive technology which language the page is in, and put the host page's few words
// into it. Called before the app boots and again whenever the player chooses a language.
function applyDocumentLanguage(code) {
  if (typeof document === 'undefined') {
    return;
  }

  const language = languages.includes(code) ? code : 'en';
  document.documentElement.lang = language;
  const words = shellWords[language];
  for (const element of document.querySelectorAll('[data-i18n]')) {
    const key = element.dataset ? element.dataset.i18n : null;
    if (key && words[key]) {
      element.textContent = words[key];
    }
  }
}

window.blzPrefs = {
  // The key carries the app's name because an origin can host other sites: a project
  // page shares its storage with every other project page the owner publishes.
  key: storageKey,

  // Nothing is a valid answer, and so is a browser that refuses to answer at all:
  // private windows, site data blocked, a sandboxed frame. The game starts either way.
  level: () => {
    try {
      return localStorage.getItem(storageKey);
    } catch {
      return null;
    }
  },

  // A write that fails leaves the choice in this visit only, which is what a browser
  // that refuses storage is telling us it wants.
  setLevel: (index) => {
    try {
      localStorage.setItem(storageKey, String(index));
    } catch {
      // Nothing to do and nothing to say: the game is not the preference.
    }
  },

  // The puzzles this browser has solved. Ids are five letters and digits, so a comma is a
  // safe separator and no quoting is needed. A refusal reads as none solved, which costs a
  // mark and not a puzzle.
  solved: () => {
    try {
      const stored = localStorage.getItem(solvedKey);
      return stored ? stored.split(',') : [];
    } catch {
      return [];
    }
  },

  // One id at a time, because a puzzle is solved once. A write that fails leaves the mark in
  // this visit only: the puzzle is still solved, the browser just will not remember it.
  addSolved: (id) => {
    try {
      const stored = localStorage.getItem(solvedKey);
      const ids = stored ? stored.split(',') : [];
      if (ids.includes(id)) {
        return;
      }

      ids.push(id);
      localStorage.setItem(solvedKey, ids.slice(-solvedLimit).join(','));
    } catch {
      // Nothing to do and nothing to say: the mark is not the puzzle.
    }
  },

  // The language the player chose, or nothing. A refusal reads as no choice, which is a
  // first visit, and the browser's own language decides.
  language: () => {
    try {
      return localStorage.getItem(languageKey);
    } catch {
      return null;
    }
  },

  browserLanguage: () => {
    try {
      return navigator.language || '';
    } catch {
      return '';
    }
  },

  // The choice applies to this visit even when the browser refuses the write.
  setLanguage: (code) => {
    try {
      localStorage.setItem(languageKey, code);
    } catch {
      // Nothing to do and nothing to say: the language is not the game.
    }

    applyDocumentLanguage(code);
  },

  // The language was resolved before the app ran; this only declares it and words the shell.
  setDocumentLanguage: (code) => applyDocumentLanguage(code),
};

// The shell is the page's own markup, not a component, so its words have to be right before
// Blazor takes over. This runs once, at the bottom of a plain script index.html loads first.
if (typeof document !== 'undefined') {
  const stored = window.blzPrefs.language();
  const browser = typeof navigator !== 'undefined' ? navigator.language : '';
  applyDocumentLanguage(choose(stored, browser));
}
