# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 9ce002b5868a558e7477f787293161a82f6ad2e7..a62d17a2aa9d082e7a38f1897efc3146d0b7f7a6
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: .github/workflows/workflow.yml:164

Opportunity. The release job still uses actions/create-github-app-token@v2, whose action.yml declares node20, so the deprecated-runtime theme of RR-build-ci-10 is not fully gone from the workflow. Trigger (produced): a release event or confirmed break-glass dispatch when REBUILD_APP_ID is set. Impact: a Node 20 deprecation warning is expected on that job; GitHub already forces such actions onto Node 24. Fix: move to the current major (latest release is v3.5.0) after reading its breaking changes. Recurrence: an audit check on action majors. Wontfix rationale: the card names only checkout, setup-dotnet and upload-artifact and says to change only what it names, so this belongs in a follow-up.

## Reviewer summary

Round 1 review of task 029 at a62d17a: the change does what the card asks, and no finding is open. The prune step and `actions: write` are gone, `paths-ignore: ['kanban/**']` sits under `push` only, both `dotnet-quality` lines are deleted, and checkout, setup-dotnet and upload-artifact are on their current majors (v7, v6, v7), which all run on Node 24. The releasing guide matches the new behaviour.

I checked the main risk, that a kanban-only commit now has no run, against the pinned DevCli 4.0.0-beta.28 source. `SelectReleaseTarget` walks back over commits that touch only `kanban/` to the first green run, so releases still find a package. I confirmed on GitHub that attempt 2 of run 190 succeeded and uploaded Packages-190. That run used the old v4 upload action.

One nit is recorded as wontfix: `actions/create-github-app-token@v2` in the release job still targets Node 20, but the card does not name it. A follow-up could move it to v3.

I ran no build, test or audit; I relied on the implementer's record. The "Done when" conditions can only be seen after merge: no run for a kanban-only push, and a green product push on a released .NET 11 SDK. I added the review disposition to `work.md` and left it unstaged.
