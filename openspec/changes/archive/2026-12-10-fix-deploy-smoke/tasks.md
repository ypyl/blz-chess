# Tasks

## 1. The smoke step

- [x] 1.1 The boot script is read from the shell's own markup, whatever the SDK names it, and that
      one file is fetched. Verified by running the step's commands against the published output
      under a local static server at a `/blz-chess/` sub-path: the old pattern found nothing, which
      is the failure the deploy had, and the new one found `_framework/dotnet.7owti8mhvl.js`, which
      answered 200. Against the live site the same line names `_framework/dotnet.v57ivd0cwd.js`.
- [x] 1.2 The smoke fetches `puzzles/first-game-set02.csv`, the path a finished level asks for.
      Verified both ways: 200 from the live site and 200 from the local publish through the static
      server, beside the engine byte and the icons.

## 2. The record

- [x] 2.1 `AGENTS.md` **Known escalations**: the published-build rule names this incident, with its
      date and reason, beside the one already there. Verified by reading the entry.

## 3. Verify and land

- [ ] 3.1 `bash scripts/verify.sh` passes, and the smoke commands are run locally against `.tmp/dist`
      with a static server, so the step is proved before a deploy spends it.
- [ ] 3.2 Archive, commit `feat` and `chore: archive`, push, watch CI, merge, and read the deploy run
      that follows: a green smoke is what this change is for.
