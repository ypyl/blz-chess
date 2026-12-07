# 0003. The OpenSpec skills are the CLI's, and nothing pins its version

- Status: Accepted
- Date: 2026-12-05

## Context

The skills under `.agents/skills/` that OpenSpec owns are written by its CLI, not by hand.
`AGENTS.md` recorded the CLI version as a project fact, and `scripts/check-change.sh`
compared that number with a `generatedBy` field in the generated skill. The comparison
passed while the machine ran a newer CLI than the number named, which is what happened: the
pin said one version, the CLI was another, and the files on disk were a third.

The pin cannot be kept true by a machine. It is a sentence someone writes after installing
the tool, it goes stale on the next upgrade, and the check that reads it compares text
rather than behaviour. The newer CLI does not write `generatedBy` at all, so the comparison
now has nothing to read and reports success by accident.

## Decision

We will not pin the OpenSpec CLI version anywhere. The generated skills are the CLI's files:
`openspec update` writes them, upgrading the CLI means running it and committing what it
writes, and no one edits them by hand. Whether they are current is a question only the
installed CLI can answer, so `scripts/verify.sh` asks it (`openspec update --dry-run`) and
fails when the answer is "it would change them". `scripts/check-change.sh` compares no
version and stays the fast half the pre-commit hook runs.

## Consequences

`AGENTS.md` carries no CLI version, so nothing there can be wrong about one. The override
note in `AGENTS.md` stands on its own: where a generated skill and this repository disagree,
this file wins, whatever the CLI's wording is.

A machine without the CLI skips that check and says so. Two machines with different CLI
versions can disagree about what "current" means, and the commit carries whichever machine
ran `openspec update` last; that is visible in the diff, which a stale number never was.

Upgrading the CLI is now a change that touches the generated skills, so it lands as its own
commit with their content in the diff, and a reader can see what the upgrade changed.

## Alternatives

- **Pin the version in `AGENTS.md` and compare it:** this is what was there. It goes stale
  silently, and the field it compared has been removed by the CLI.
- **Install the CLI in CI so the check runs there too:** the CI would then compare against
  whatever release is newest, and an unrelated OpenSpec release would fail a commit that
  changed nothing about OpenSpec.
- **Hand-edit a generated skill:** the CLI treats that as drift and restores it on the next
  update, so the edit lasts until someone runs the tool.
- **Commit the generated skills once and never regenerate:** the skills would describe an
  older CLI's workflow, and the agent following them would run commands that no longer exist.
