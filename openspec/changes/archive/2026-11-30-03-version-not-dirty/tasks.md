# Tasks

## The flag

- [x] 1.1 The build asks `git describe --tags --always`, with no `--dirty`, and the
      comment above it says why. Proved by 3.1.
- [x] 1.2 The check asks the same question, so the two cannot drift. Proved by 3.1.

## Prove it

- [x] 3.1 `node --test scripts/version.test.mjs` passes with the working tree dirty,
      which is the case that broke on the live site.
- [x] 3.2 `bash scripts/verify.sh`: every check passes, plus lint, build, and the tests.
- [x] 3.3 After the deploy, the live site's corner names a commit and does not end in
      `-dirty`.
