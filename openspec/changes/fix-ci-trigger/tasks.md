# Tasks

## 1. The trigger

- [x] 1.1 `workflow_dispatch:` on the `on:` block of `ci.yml`, nothing else touched.
      Verified by `git diff` naming one file and one line.
- [ ] 1.2 `gh workflow run ci.yml --ref master` starts a run after merge, instead of 422.
      Verified by the command's exit status and the run it prints.

## 2. Verify and land

- [x] 2.1 `bash scripts/verify.sh`, then archive and the two commits.
- [ ] 2.2 Push, watch CI on the branch, merge, push trunk, dispatch once on trunk.
