# Tasks

## 1. The generated skills are the CLI's

- [ ] 1.1 `openspec update` on the branch, nothing hand-edited afterwards. Verified by
      `openspec update --dry-run --json` reporting no action.
- [ ] 1.2 The new `openspec` skill and its references are committed with the six that
      changed. Verified by `git status` naming exactly those paths.

## 2. The contract names no version

- [ ] 2.1 `AGENTS.md`: the Project facts line, the override paragraph, and the skills table
      row that `openspec` now falls under. Verified by reading it, and by
      `grep -n 'openspec' AGENTS.md` showing no digit in a version.
- [ ] 2.2 `bootstrap` asks for no particular version, so it cannot install an older one.
      Verified by reading the step.

## 3. The check follows

- [ ] 3.1 `scripts/check-change.sh` compares no version. Verified by `grep` finding none.
- [ ] 3.2 `scripts/verify.sh` fails when the installed CLI would change the generated
      skills. Verified by appending a line to a generated skill, watching the check fail,
      and running `openspec update` to make it pass again.
- [ ] 3.3 `bash scripts/verify.sh` passes on the committed state.

## 4. Verify and land

- [ ] 4.1 `node scripts/gate.mjs openspec-no-version-pin --gate adr`, then the approval
      block with the ADR's hash in the freeze commit.
- [ ] 4.2 Archive with `skip_specs`, commit `feat` and `chore: archive`, push, watch CI,
      merge, push trunk.
