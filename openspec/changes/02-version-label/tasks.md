# Tasks

## The build names itself

- [ ] 1.1 The web project asks git for the description before the assembly metadata is
      generated, trims the product prefix, and falls back to `0.0.0-unknown`. Proved by
      4.1.
- [ ] 1.2 The layout renders that value in the corner. Proved by 4.1 and 4.2.
- [ ] 1.3 The stylesheet fixes it to the bottom right, muted, unable to take a pointer
      event or a selection. Proved by 4.2.

## The check

- [ ] 2.1 `scripts/version.test.mjs` proves the built app carries the version git reports
      for the commit, with the test named after the scenario. Proved by running it.
- [ ] 2.2 `scripts/version.test.mjs` proves the layout reads that value and the corner
      rule is fixed and clickless, with the test named after the scenario. Proved by
      running it.
- [ ] 2.3 `scripts/verify.sh` runs the file after the build, since it reads the build's
      output. Proved by `bash scripts/verify.sh` failing when the label is removed from
      the layout.

## The record

- [ ] 3.1 `DESIGN.md` states where the version sits and why it is not a row. Proved by
      reading the file.
- [ ] 3.2 `CHANGELOG.md` says what a player can now see, under `## Unreleased`. Proved by
      `bash scripts/verify.sh`.

## Prove it

- [ ] 4.1 `node --test scripts/version.test.mjs`: both scenarios pass.
- [ ] 4.2 Publish the app, serve it, and read the label in a browser at 1280x809 and at
      390x844: the version shown is the one git describes, the corner is where it is, and
      the board's box is the same as it was before the change.
- [ ] 4.3 `bash scripts/verify.sh`: every check passes, plus lint, build, and the 119
      tests.
