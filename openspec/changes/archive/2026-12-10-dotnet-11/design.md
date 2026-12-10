# Design

The decision is `adr/0007-dotnet-11.md`. This is the order of the edits, because a TFM change
before the restore, or a restore before the new SDK, fails in a way that reads like a code problem.

## The order

1. `global.json` to `11.0.101`. Nothing else can run until the tool on the machine is the one the
   pin names.
2. The three `TargetFramework` values to `net11.0`. This is what makes the restore want new
   packages, including the ILLink one the lock files record.
3. The two Blazor packages to `11.0.1`.
4. `dotnet workload install wasm-tools`, for the publish.
5. `dotnet restore --force-evaluate`, which rewrites both lock files. A plain restore refuses the
   lock files it finds, which is the guard working, and `--force-evaluate` is the documented way to
   say the packages really did move.
6. `dotnet format --verify-no-changes`, `dotnet build -warnaserror`, `dotnet test`.
7. `bash scripts/verify.sh`, which is 1 to 6 plus the invariants.

## What is not touched

- No razor markup, no CSS, no JavaScript, no engine build, no puzzle data. A version bump that
  changes those is a version bump that changed behavior by accident.
- No workflow file. CI and the deploy install the SDK from `global.json`, so the pin is the whole
  change as far as they are concerned.
- `adr/0001`. An accepted ADR is not edited to say a different version; `adr/0007` holds the move
  and the index links it.

## Where the version is named, and where it is not

| Place | Holds | Why |
|---|---|---|
| `global.json` | `11.0.101` | the one place the build reads a version from |
| `README.md` | ".NET 11" | what a person installing it needs to know |
| `ARCHITECTURE.md` | ".NET 11", `net11.0` | the container table names the technology |
| `AGENTS.md` Project facts | the toolchain, the pin | the agent reads it before it builds |
| `.agents/skills/architecture-doc/references` | ".NET 10" | a worked example in a skill's own reference, not this project; changing a skill is its own L2 change and not this one |

## The machine

The installed machine-wide SDK is 10.0.404 and the pinned one is absent, so the local SDK 11 lives
outside it, in `%LOCALAPPDATA%\Microsoft\dotnet`, and `scripts/verify.sh` is run with that directory
first on `PATH`. The project does not record that path: it is a fact about one machine, and
`global.json` already says which version is wanted. CI installs its own from the same file.

## Risks

- **The wasm payload grows or shrinks.** The publish is the only place this shows. It does not break
  the install check, and the app has no size budget in a spec, so it is observed and reported rather
  than gated.
- **A package has no 11.x on the feed.** `Microsoft.AspNetCore.Components.WebAssembly` 11.0.1
  exists, checked before this change started. The test packages are not runtime-bound and stay.
- **The lock files end up with a different ILLink version than the CI runner would pick.** Both read
  the SDK from `global.json`, so both read the same one. This is why the pin is exact.
