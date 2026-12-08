// The two things the app keeps between visits: the level the player chose, as its index on
// the ladder in BlzChess.Core, and the ids of the puzzles that player has solved. The C# side
// treats anything it cannot read as the weakest level and as no puzzles solved, so a stale
// value costs a browser key and not a game.
const storageKey = 'blz-chess.level';
const solvedKey = 'blz-chess.solved';

// Bounded well past the slice: eighteen hundred ids are about eleven kilobytes, and a rebuilt
// slice must not be able to grow this without limit. When it is reached the oldest go first,
// which is the least surprising thing a bookmark list can do.
// shortcut: the solved list holds ten thousand ids, raise it when a slice is bigger than that
const solvedLimit = 10000;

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
};
