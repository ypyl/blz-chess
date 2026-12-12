#!/usr/bin/env bash
# Runs the whole machine check in one place: the invariants in
# scripts/check-change.sh, then the lint, build, and test commands declared in
# Project facts in AGENTS.md.
#
#   bash scripts/verify.sh
#
# Add a project check here, not in the pre-commit hook. The hook runs only the
# fast half, so a commit stays cheap; this script is what a release candidate
# and a hosted runner execute.
#
# Exit status: 0 when everything passed, 1 when anything failed. A step that
# Project facts does not declare is skipped and reported as skipped.

set -uo pipefail

root=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
cd "$root" || exit 1

status=0

fact() {
  sed -n "s/^- $1:[[:space:]]*//p" AGENTS.md 2>/dev/null | head -1
}

run() {
  local label=$1 cmd=$2
  printf '\n==> %s: %s\n' "$label" "$cmd"
  bash -c "$cmd" || { printf '  FAIL %s\n' "$label"; status=1; }
}

bash scripts/check-change.sh || status=1

# The skills OpenSpec owns are the CLI's own files, and nothing here pins a version: the only
# honest question is whether the installed CLI would change them now. It takes seconds, so it
# belongs here and not in the pre-commit hook.
if ! command -v openspec >/dev/null 2>&1; then
  printf '\n==> Generated skills: openspec is not installed, skipped\n'
else
  planned=$(openspec update --dry-run --json 2>/dev/null)
  if [[ $? -ne 0 ]]; then
    printf '\n==> Generated skills: openspec update --dry-run failed, skipped\n'
  elif printf '%s' "$planned" | grep -q '"action"'; then
    printf '\n==> Generated skills: the installed OpenSpec CLI would change them\n'
    printf '  FAIL run "openspec update" and commit what it writes\n'
    status=1
  else
    printf '\n==> Generated skills: the installed OpenSpec CLI would change nothing\n'
  fi
fi

if command -v node >/dev/null 2>&1 && [[ -f scripts/gate.test.mjs ]]; then
  run "Gate page" "node --test scripts/gate.test.mjs"
else
  printf '
==> Gate page: node or the test file is missing, skipped
'
fi

# The level the player chose is one thing the page keeps between visits. It lives in browser
# storage, behind a shim whose failure mode is a page that will not start, so the shim is tested
# in a sandbox rather than trusted. The same shim keeps the language and the solved puzzles.
if command -v node >/dev/null 2>&1 && [[ -f scripts/prefs.test.mjs ]]; then
  run "Remembered level" "node --test scripts/prefs.test.mjs"
else
  printf '
==> Remembered level: node or scripts/prefs.test.mjs is missing, skipped
'
fi

# The puzzle mode's page: the control that turns the board into a puzzle, and the promise
# that choosing a band writes nothing down. The rules behind it are tested in C#.
if command -v node >/dev/null 2>&1 && [[ -f scripts/puzzles.test.mjs ]]; then
  run "Puzzle mode" "node --test scripts/puzzles.test.mjs"
else
  printf '
==> Puzzle mode: node or scripts/puzzles.test.mjs is missing, skipped
'
fi

# The sets a release publishes beside the app are chunked by the same build script that writes the
# one the app carries. A set is 300 puzzles or it is not published, and that is arithmetic the page
# depends on, so it is held here rather than trusted.
if command -v node >/dev/null 2>&1 && [[ -f scripts/puzzle-sets.test.mjs ]]; then
  run "Published sets" "node --test scripts/puzzle-sets.test.mjs"
else
  printf '
==> Published sets: node or scripts/puzzle-sets.test.mjs is missing, skipped
'
fi

# The page draws a game on its first render, so the value it draws from has to exist before
# the component is built. An initialization that waits renders once without a game, which is
# an unhandled error on the deployed site rather than a placeholder, and `dotnet run` cannot
# show it: there the interop answer arrives in the same tick.
if command -v node >/dev/null 2>&1 && [[ -f scripts/boot.test.mjs ]]; then
  run "Page boot" "node --test scripts/boot.test.mjs"
else
  printf '
==> Page boot: node or scripts/boot.test.mjs is missing, skipped
'
fi

# The language is read before the page exists, like the level, and choosing one must change only
# words. The load order and the handler's reach are what a static check can hold.
if command -v node >/dev/null 2>&1 && [[ -f scripts/language.test.mjs ]]; then
  run "Language" "node --test scripts/language.test.mjs"
else
  printf '
==> Language: node or scripts/language.test.mjs is missing, skipped
'
fi

# --- project checks --------------------------------------------------------

# Installability, as a browser sees it: a manifest with the fields and icon sizes an
# install prompt asks for, the icon files really present, and the page linking both
# the manifest and the touch icon. The app has no install server-side; this is the
# whole contract.
if command -v node >/dev/null 2>&1; then
  installability=$(node -e '
const fs = require("fs");
const missing = [];
const manifest = JSON.parse(fs.readFileSync("src/BlzChess.Web/wwwroot/manifest.webmanifest", "utf8"));
if (!manifest.name) missing.push("manifest has no name");
if (!manifest.start_url) missing.push("manifest has no start_url");
if (manifest.display !== "standalone") missing.push("display is not standalone");
const sizes = manifest.icons.map((i) => i.sizes).join(" ");
if (!sizes.includes("192") || !sizes.includes("512")) missing.push("manifest icons lack a 192 and a 512");
for (const icon of manifest.icons) {
  if (!fs.existsSync("src/BlzChess.Web/wwwroot/" + icon.src)) missing.push("missing icon " + icon.src);
}
const index = fs.readFileSync("src/BlzChess.Web/wwwroot/index.html", "utf8");
if (!index.includes("manifest.webmanifest")) missing.push("the page does not link the manifest");
if (!index.includes("apple-touch-icon")) missing.push("the page links no apple-touch-icon");
if (missing.length > 0) {
  for (const line of missing) console.log(line);
  process.exit(1);
}
console.log("manifest, icons, and links all present");
')
  if [[ $? -ne 0 ]]; then
    printf '
==> Installability: the browser would refuse to install
'
    printf '%s
' "$installability" | sed 's/^/  FAIL /'
    status=1
  else
    printf '
==> Installability: %s
' "$installability"
  fi
fi

# The loading board is static markup, so nothing derives its colours the way the game
# board does. Assert the real board's parity here: a square is light when its file and
# rank differ in parity, which makes a8 light and a1 dark. An inverted loading board
# shipped once, and it is invisible until someone looks at it.
if command -v node >/dev/null 2>&1; then
  parity=$(node -e '
const fs = require("fs");
const html = fs.readFileSync("src/BlzChess.Web/wwwroot/index.html", "utf8");
const start = html.indexOf("<div class=\"loading-board\"");
const block = start < 0 ? "" : html.slice(start, html.indexOf("</div>", start));
const cells = [...block.matchAll(/class="(light|dark)"/g)].map((m) => m[1]);
if (cells.length !== 64) {
  console.log("expected 64 squares, found " + cells.length);
  process.exit(1);
}
const expected = (i) => (((7 - Math.floor(i / 8)) + (i % 8)) % 2 === 1 ? "light" : "dark");
const wrong = cells.findIndex((cell, i) => cell !== expected(i));
if (wrong >= 0) {
  console.log("square " + wrong + " is " + cells[wrong] + ", a real board has " + expected(wrong));
  process.exit(1);
}
console.log("64 squares, a8 light and a1 dark");
')
  if [[ $? -ne 0 ]]; then
    printf '
==> Loading board: colours inverted
'
    printf '%s
' "$parity" | sed 's/^/  FAIL /'
    status=1
  else
    printf '
==> Loading board: %s
' "$parity"
  fi
fi

# GitHub Pages does not serve dotfiles, so a dotfile in the site is a 404 in the
# service worker's asset list, and one failed asset fails the whole install: the
# app stops being installable and offline-capable.
dotfiles=$(find src/BlzChess.Web/wwwroot -name '.*' -type f 2>/dev/null)
if [[ -n "$dotfiles" ]]; then
  printf '
==> Web assets: dotfiles in the site
'
  printf '%s
' "$dotfiles" | sed 's/^/  FAIL /'
  status=1
else
  printf '
==> Web assets: no dotfiles the host will not serve
'
fi

# A file the site needs that .gitignore silently swallows never reaches the
# published site: the build is green, the page 404s in the browser. This check
# fails on the file, not on the symptom.
ignored_assets=$(git ls-files -o -i --exclude-standard src/BlzChess.Web/wwwroot 2>/dev/null)
if [[ -n "$ignored_assets" ]]; then
  printf '
==> Web assets: .gitignore swallows files the site needs
'
  printf '%s
' "$ignored_assets" | sed 's/^/  FAIL /'
  status=1
else
  printf '
==> Web assets: every file under wwwroot is tracked
'
fi

# A taken piece has to be visible where it is put. The tray sits on the light square
# colour because a black piece on the page's near-black was a smudge; that is a ratio,
# so a machine can hold it. 4.5:1 is the floor for something you have to recognise at a
# glance, and 4.5:1 is exactly what the old background failed.
if command -v node >/dev/null 2>&1; then
  contrast=$(node -e '
const fs = require("fs");
const css = fs.readFileSync("src/BlzChess.Web/wwwroot/css/app.css", "utf8");
const value = (name) => {
  const match = css.match(new RegExp("--" + name + ":[ 	]*(#[0-9a-fA-F]{6})"));
  return match ? match[1] : null;
};
const channel = (c) => {
  const v = parseInt(c, 16) / 255;
  return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4);
};
const luminance = (hex) => 0.2126 * channel(hex.slice(1, 3)) + 0.7152 * channel(hex.slice(3, 5)) + 0.0722 * channel(hex.slice(5, 7));
const trayBlock = css.match(/\.tray\s*\{[^}]*\}/);
const background = trayBlock ? (trayBlock[0].match(/background:\s*var\(--([a-z-]+)\)/) || [])[1] : null;
const tray = background ? value(background) : null;
if (!tray) {
  console.log("the tray has no background of its own, so a black piece sits on the page colour");
  process.exit(1);
}
const black = 0;
const light = luminance(tray);
const ratio = (Math.max(light, black) + 0.05) / (Math.min(light, black) + 0.05);
if (ratio < 4.5) {
  console.log("a black taken piece on " + tray + " reaches " + ratio.toFixed(1) + ":1, under the 4.5:1 floor");
  process.exit(1);
}
console.log("a black taken piece reaches " + ratio.toFixed(1) + ":1 on " + tray);
')
  if [[ $? -ne 0 ]]; then
    printf '
==> Taken pieces: not readable on their shelf
'
    printf '%s
' "$contrast" | sed 's/^/  FAIL /'
    status=1
  else
    printf '
==> Taken pieces: %s
' "$contrast"
  fi
fi

# A verdict mark is a filled disc with the page colour drawn on it, so the ratio that
# matters is between the disc and the page, and it is the same on a light square and a
# dark one. Four discs, one floor: a mark nobody can read is worse than no mark, because
# it names a move as bad without saying why.
if command -v node >/dev/null 2>&1; then
  marks=$(node -e '
const fs = require("fs");
const css = fs.readFileSync("src/BlzChess.Web/wwwroot/css/app.css", "utf8");
const value = (name) => {
  const match = css.match(new RegExp("--" + name + ":[ \t]*(#[0-9a-fA-F]{6})"));
  return match ? match[1] : null;
};
const channel = (c) => {
  const v = parseInt(c, 16) / 255;
  return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4);
};
const luminance = (hex) => 0.2126 * channel(hex.slice(1, 3)) + 0.7152 * channel(hex.slice(3, 5)) + 0.0722 * channel(hex.slice(5, 7));
const ratio = (a, b) => (Math.max(luminance(a), luminance(b)) + 0.05) / (Math.min(luminance(a), luminance(b)) + 0.05);
const page = value("page");
if (!page) {
  console.log("the page has no colour of its own, so the marks have nothing to sit on");
  process.exit(1);
}
const failures = [];
const reached = [];
for (const name of ["accent", "muted", "accent-deep", "bad"]) {
  const disc = value(name);
  if (!disc) {
    failures.push("the " + name + " disc has no colour");
    continue;
  }
  const mark = ratio(disc, page);
  reached.push(name + " " + mark.toFixed(1) + ":1");
  if (mark < 4.5) {
    failures.push("a mark on " + disc + " reaches " + mark.toFixed(1) + ":1, under the 4.5:1 floor");
  }
}
if (failures.length) {
  console.log(failures.join("\n"));
  process.exit(1);
}
console.log("four marks reach " + reached.join(", "));
')
  if [[ $? -ne 0 ]]; then
    printf '
==> Move marks: not readable on their disc
'
    printf '%s
' "$marks" | sed 's/^/  FAIL /'
    status=1
  else
    printf '
==> Move marks: %s
' "$marks"
  fi
fi

for step in Lint Build Test; do
  cmd=$(fact "$step")
  if [[ -z "$cmd" ]]; then
    printf '\n==> %s: not declared in Project facts, skipped\n' "$step"
  else
    run "$step" "$cmd"
  fi
done

# The page names the build it came from. It reads the assembly the build just produced, so
# it runs after the build and not with the checks above: a check that cannot see its
# subject is a guess.
if command -v node >/dev/null 2>&1 && [[ -f scripts/version.test.mjs ]]; then
  run "Version" "node --test scripts/version.test.mjs"
else
  printf '\n==> Version: node or scripts/version.test.mjs is missing, skipped\n'
fi

printf '\n'
if [[ $status -eq 0 ]]; then
  printf 'verify: all checks passed\n'
else
  printf 'verify: failures above\n'
fi
exit $status
