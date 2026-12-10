# Proposal

L0. Observable behavior does not change: the site is the site. Undo is one commit. A machine proves
it: the deploy's own smoke step is the check, and it is run against the live site before this change
merges. Nothing outside the change depends on it.

## Why

The .NET 11 merge deployed the site successfully and then failed the deploy job's smoke step with
"the shell names no boot script". The step looked for `_framework/blazor.webassembly.<hash>.js`,
which is the name .NET 10 gave the boot script. .NET 11 names it `_framework/dotnet.<hash>.js`, so
the check failed while the deployed site was serving correctly.

Verified live: `https://ypyl.github.io/blz-chess/` names `_framework/dotnet.v57ivd0cwd.js`, and the
file answers. Nothing was broken for a player, and a red deploy job is how a broken site would go
unnoticed next time.

The check also knows nothing about the puzzle sets this release published for the first time.

## What Changes

- The smoke step reads the boot script's name out of the shell it just fetched, instead of knowing
  a name the SDK is free to change.
- The smoke step fetches one published puzzle set, from the path the page builds, because a level
  that is finished depends on it.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. No requirement moves: this is the check that runs after a deploy, not the product.

## Impact

- `.github/workflows/deploy.yml`, smoke step only.
- `AGENTS.md` **Known escalations**: the published-build rule gains the second incident that argues
  for it.
- No product code, no data, no dependency.

## Contract

None.
