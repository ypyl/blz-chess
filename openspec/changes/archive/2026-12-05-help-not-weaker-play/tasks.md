# Tasks

## 1. The decision is written down

- [x] 1.1 `adr/0002-help-by-taking-back.md`, MADR, every section filled, under a page.
      Verified by reading it at the gate.
- [x] 1.2 The row in `adr/README.md`, so an agent that reads the index before proposing a
      level change finds it. Verified by `bash scripts/check-change.sh`, which requires the
      index and every ADR it names.

## 2. Only the decision moved

- [x] 2.1 No source, test, configuration, or changelog file changes. Verified by
      `git diff --stat` naming two files, both under `adr/`.
- [x] 2.2 `bash scripts/verify.sh` passes unchanged. Verified by running it.

## 3. Verify and land

- [x] 3.1 `node scripts/gate.mjs help-not-weaker-play --gate adr`, then the approval block
      with the ADR's hash in the freeze commit.
- [x] 3.2 Archive with `skip_specs`, commit `feat` and `chore: archive`, push the branch,
      watch CI, merge, push trunk.
