# Tasks

## 1. The toolchain

- [ ] 1.1 `global.json` pins `11.0.101` with `rollForward: disable` and `allowPrerelease: false`.
      Verified by `dotnet --version` printing `11.0.101` in the repository.
- [ ] 1.2 The three projects target `net11.0`: `src/BlzChess.Core`, `src/BlzChess.Web`, and
      `tests/BlzChess.Core.Tests`. Verified by `dotnet build` naming `net11.0` and producing no
      other target.
- [ ] 1.3 `Microsoft.AspNetCore.Components.WebAssembly` and
      `Microsoft.AspNetCore.Components.WebAssembly.DevServer` are `11.0.1`. Verified by the restored
      package list in `src/BlzChess.Web/obj/project.assets.json`.
- [ ] 1.4 `dotnet workload install wasm-tools` for .NET 11, and `dotnet workload list` names it.
- [ ] 1.5 Both lock files are re-evaluated by `dotnet restore --force-evaluate`, and a second
      `dotnet restore --locked-mode` succeeds against them. Verified by running both and reading
      the diff: the ILLink package version moved, nothing else did without a reason.

## 2. The docs and the facts

- [ ] 2.1 `README.md` and `ARCHITECTURE.md` name .NET 11 and `net11.0`, and no line in either still
      says 10.
- [ ] 2.2 `AGENTS.md` Project facts: the toolchain line reads .NET 11 and the pin `11.0.101`, and
      the Repository checks line reads ".NET 11 SDK". Verified by reading the section against
      `global.json`.
- [ ] 2.3 `adr/0007-dotnet-11.md` is linked from `adr/README.md`, and `adr/0001` is untouched.
      Verified by `git diff --stat adr/0001-blazor-wasm-on-github-pages.md` printing nothing.

## 3. Verify and land

- [ ] 3.1 `bash scripts/verify.sh` passes with the new SDK first on `PATH`: the invariants, the
      gate tests, the lint, the build with warnings as errors, and the tests.
- [ ] 3.2 The deploy still builds what it publishes: `dotnet publish src/BlzChess.Web -c Release -o`
      into `.tmp/`, and the publish's asset-hash check passes. Verified by the same node check the
      deploy workflow runs, against the local publish.
- [ ] 3.3 Archive, commit `feat` and `chore: archive`, push, watch CI, merge without squashing, push
      trunk.
