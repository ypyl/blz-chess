# Make the documented CI trigger work

L0

## Why

The CI block in `AGENTS.md` gives `gh workflow run ci.yml --ref <branch>` as the command
that starts a run. It fails with HTTP 422: `ci.yml` declares `on: push` and `on:
pull_request`, and has no `workflow_dispatch`, so there is nothing to dispatch. A push
starts the run anyway, so the loop works by accident; the documented command does not work
at all, and an agent follows the block.

## What Changes

`ci.yml` gains a `workflow_dispatch` trigger, one line. Nothing else about the workflow
changes: the same jobs, the same steps, and a push still starts it.

## Routing

0. **Observable behavior changes?** No. No page, requirement, or stored value moves.
1. **Undoable in one commit?** Yes, one line.
2. **A machine can prove it?** Yes, after merge: `gh workflow run ci.yml --ref master`
   starts a run instead of answering 422. That is the check, and it is the command the
   block gives.
3. **Does anything outside depend on it?** The CI block in `AGENTS.md`, which becomes true
   rather than being rewritten to describe the accident.

Level **L0**: configuration wiring, one commit, machine-checkable, nothing published.

## Capabilities

None. `game` keeps **The computer answers at the chosen level** and every other
requirement untouched; no spec is written because no behavior changes.

## Impact

`.github/workflows/ci.yml`. No code, no spec, no `CHANGELOG.md` entry.

## Out of scope

The rest of the CI block, the deploy workflow, and the OpenSpec CLI version drift the same
report found (1.17.0 pinned, 2.3.0 installed). That one regenerates the generated skills
and is an L2 decision of its own.
