# Tasks

## 1. The toolchain

- [x] 1.1 `global.json` pins `11.0.101` with `rollForward: disable` and `allowPrerelease: false`.
      Verified by `dotnet --version` printing `11.0.101` in the repository.
- [x] 1.2 The three projects target `net11.0`: `src/BlzChess.Core`, `src/BlzChess.Web`, and
      `tests/BlzChess.Core.Tests`. Verified by the build producing `net11.0` only and by
      `dotnet test` running the `net11.0` assembly.
- [x] 1.3 `Microsoft.AspNetCore.Components.WebAssembly` and
      `Microsoft.AspNetCore.Components.WebAssembly.DevServer` are `11.0.1`. Verified by the restore
      naming `11.0.1` for both.
- [x] 1.4 `dotnet workload install wasm-tools` for .NET 11. Verified by the install naming SDK
      feature band 11.0.100 and by the publish running wasm-opt from the 11.0.1 packs.
- [x] 1.5 Both lock files are re-evaluated by `dotnet restore --force-evaluate`, and a second
      `dotnet restore --locked-mode` succeeds against them. Verified by running both: the diff is
      the framework key and nothing else, and the locked restore then restored all three projects.

## 2. The code the new analyzers found

- [x] 2.1 Six call sites became build errors under the .NET 11 Blazor analyzers, because warnings
      are errors here: five unguarded JavaScript interop calls in the pointer drag and the engine,
      and one render the framework already does. Each interop call is guarded with the failure it
      can have, in the pattern the rest of the app already used, and the redundant
      `StateHasChanged` is gone. Verified by `dotnet build -warnaserror` succeeding and by the
      behavior being unchanged: the engine interface already said "no answer" with a null, and a
      failed pointer measurement already left the last one standing. `CONVENTIONS.md` states the
      rule the analyzers enforce.

## 3. The docs and the facts

- [x] 3.1 `README.md` and `ARCHITECTURE.md` name .NET 11 and `net11.0`. Verified by a search for
      `net10` and `.NET 10` outside the archive and the ADRs that record the past: nothing in the
      live docs.
- [x] 3.2 `AGENTS.md` Project facts: the stack and toolchain lines read .NET 11 and `11.0.101`, and
      the Repository checks line reads ".NET 11 SDK". Verified by reading the section against
      `global.json`.
- [x] 3.3 `adr/0007-dotnet-11.md` is linked from `adr/README.md`, and `adr/0001` is untouched.
      Verified by `git diff --stat adr/0001-blazor-wasm-on-github-pages.md` printing nothing.

## 4. Verify and land

- [x] 4.1 `bash scripts/verify.sh` passes with the new SDK first on `PATH`: the invariants, the
      gate tests, the lint, the build with warnings as errors, and the tests. Result:
      `verify: all checks passed`, 197 tests, 99 scenario titles with a test.
- [x] 4.2 The deploy still builds what it publishes: `dotnet publish src/BlzChess.Web -c Release`
      into `.tmp/dist`, then the deploy's own node check of every asset hash. Result: 71 assets,
      0 mismatches, 13 MB of site.
- [ ] 4.3 Archive, commit `feat` and `chore: archive`, push, watch CI, merge without squashing, push
      trunk.
