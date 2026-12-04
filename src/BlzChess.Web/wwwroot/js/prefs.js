// The one thing the app keeps between visits: the level the player chose, as its index
// on the ladder in BlzChess.Core. The C# side treats anything it cannot read as the
// weakest level, so a stale value costs a browser key and not a game.
const storageKey = 'blz-chess.level';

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
};
