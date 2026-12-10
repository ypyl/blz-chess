# Proposal

L2, and it carries no delta spec. Observable behavior does not change: the board, the game, the
puzzles, and the words on the page stay exactly as they are. Undo is a revert commit, but it is not
free: the lock files move with the SDK, so an undo is a restore and a relock, not a file edit. A
machine can prove it: `scripts/verify.sh` runs the lint, the build with warnings as errors, and the
whole test suite, and the deploy publishes and smoke-tests what it builds. Something outside the
change consumes it: `global.json` is what CI and the deploy install their SDK from, and both lock
files record the ILLink version this decision moves.

## Why

The project pins its SDK by patch, at `10.0.402`. That pin is now two patches behind its own channel
(`10.0.405`), and the machine the agent works on had already moved past it, so `dotnet build`,
`dotnet test`, and `dotnet format` all refused to run. A pin nobody re-cuts strands the next machine
the same way.

.NET 11 is released and active: SDK `11.0.101`, runtime `11.0.1`, end of support `2028-11-14`, the
same date .NET 10 carries. Moving costs no support and puts the toolchain on the channel that is
being patched now.

## What Changes

- `global.json` pins `11.0.101` with `rollForward: disable`.
- `src/BlzChess.Core`, `src/BlzChess.Web`, and `tests/BlzChess.Core.Tests` target `net11.0`.
- `Microsoft.AspNetCore.Components.WebAssembly` and its DevServer package move to `11.0.1`.
- Both `packages.lock.json` files are re-evaluated by the restore of the new SDK, because the SDK
  patch decides the ILLink version they record.
- The `wasm-tools` workload is installed for .NET 11, which the publish needs to trim.
- The .NET version named in `README.md`, `ARCHITECTURE.md`, and Project facts in `AGENTS.md`
  becomes 11, and the pin becomes `11.0.101`.
- `adr/0001` is not edited: it recorded a stack choice at a moment, and the version it named is
  history. `adr/0007-dotnet-11.md` holds the move.

No workflow file changes: CI and the deploy both read `global.json`.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. No requirement moves: the specs describe what the product does, and a runtime version is not
something a player or a tester can observe. `skip_specs: true` is recorded in `.openspec.yaml`, and
the requirement this work leaves intact is the whole of them, in particular that the page still
names the build it came from, which is what a version bump could plausibly break.

## Impact

- `global.json`, three project files, two lock files, two workflow jobs' behaviour (unchanged code,
  different SDK), and the .NET version named in the docs.
- `adr/0007-dotnet-11.md` (new) and its row in `adr/README.md`.
- `AGENTS.md` Project facts, which the human owns: the toolchain line and the SDK number.
- The machine: a user-local SDK `11.0.101`, because the machine-wide one is 10.
- No product behavior, no stored data, no network, no dependency beyond the version of one already
  referenced.

## Contract

None. There is no schema, API, permission model, or published document another change could break.
The one thing that constrains this change is inside the repository: `scripts/check-change.sh` and the
build, which refuse a lock file that disagrees with the SDK.

## Approval

- Gate: L2 ADR
- Approved by: Yauhen Pyl
- Approved at: 2026-12-10
- Artifact: adr/0007-dotnet-11.md sha256:34ec1453f29891d27e76fda1f1f059f47482f0640a339a900355709308276844
- Artifact: openspec/changes/dotnet-11/proposal.md sha256:df074e46680f5683051729b473a080ba5edf99b119d71df6bc2a658514d8bbcf
- Words: "(none)"
