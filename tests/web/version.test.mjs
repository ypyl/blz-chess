// The two requirements about the version, proved against what the build produced: the app
// carries the version git gives its commit, and the shell shows that value in a corner it
// cannot be clicked out of. The template's verify.sh runs the repository tests before the
// Build step, so this test builds the web app first to read a fresh assembly.
//
//   node --test tests/web/version.test.mjs

import { test } from "node:test";
import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { readFileSync, readdirSync, statSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../..");

// The product's tag prefix, the same one `AGENTS.md` gives the release tag. The build
// strips it so the corner reads `v0.1.0` and not `blz-chess-v0.1.0`.
const PRODUCT = "blz-chess-";

const versionInTheBuild = () => {
  const described = execFileSync("git", ["describe", "--tags", "--always"], {
    cwd: ROOT,
    encoding: "utf8",
  }).trim();
  return described.startsWith(PRODUCT) ? described.slice(PRODUCT.length) : described;
};

// The newest web assembly the build produced, whatever configuration was built.
const builtAssembly = () => {
  // Build first so the assembly carries this commit's version, not an earlier build's.
  execFileSync("dotnet", ["build", "src/BlzChess.Web", "--no-restore", "-warnaserror"], {
    cwd: ROOT,
    stdio: "pipe",
  });
  const bin = path.join(ROOT, "src", "BlzChess.Web", "bin");
  const candidates = [];
  for (const configuration of readdirSync(bin, { withFileTypes: true })) {
    if (!configuration.isDirectory()) {
      continue;
    }
    // The target framework names itself, and it moves with the SDK, so it is read rather
    // than written down: a check that names one fails the day the project moves to the next.
    for (const framework of readdirSync(path.join(bin, configuration.name), { withFileTypes: true })) {
      if (!framework.isDirectory()) {
        continue;
      }
      const file = path.join(bin, configuration.name, framework.name, "BlzChess.Web.dll");
      try {
        candidates.push({ file, written: statSync(file).mtimeMs });
      } catch {
        // A framework that was never built has no assembly, which is not a failure of this
        // check: another one does.
      }
    }
  }
  candidates.sort((left, right) => right.written - left.written);
  if (!candidates.length) {
    throw new Error("no BlzChess.Web.dll under src/BlzChess.Web/bin; build the app before this check");
  }
  return candidates[0].file;
};

test("the version shown is the version of the build the page came from", () => {
  const expected = versionInTheBuild();
  const assembly = builtAssembly();
  const carries = readFileSync(assembly).includes(Buffer.from(expected, "utf16le"));
  assert.ok(
    carries,
    `${path.relative(ROOT, assembly)} carries no "${expected}", so the page would either show another build's version or say it cannot name one`,
  );
});

test("the version is out of the way and cannot be clicked", () => {
  const layout = readFileSync(path.join(ROOT, "src", "BlzChess.Web", "Layout", "MainLayout.razor"), "utf8");
  assert.match(layout, /class="version"/, "the layout shows no version, so the page names no build");
  assert.match(
    layout,
    /AssemblyInformationalVersionAttribute/,
    "the layout does not read the version the build carries, so it would show a number of its own",
  );

  const css = readFileSync(path.join(ROOT, "src", "BlzChess.Web", "wwwroot", "css", "app.css"), "utf8");
  const rule = css.match(/\.version\s*\{[^}]*\}/);
  assert.ok(rule, "the stylesheet has no rule for the version, so it sits in the page's flow");
  assert.match(rule[0], /position:\s*fixed/, "the version is in the page's flow, so it can move the board");
  assert.match(rule[0], /pointer-events:\s*none/, "the version takes a click, so a drag that starts on it is lost");
});
