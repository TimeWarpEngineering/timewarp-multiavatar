# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 8cd7bab76d60a96d816daf1139730279a4764059..cb2175bcc1cfe1e6b55e725c06d93e6fa1f918b8
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/developer/guides/releasing.md:28

Opportunity (documentation drift). Four descriptions still stated the old push pipeline: the release guide, the packaging comment in source/Directory.Build.props, the Purpose region of workflow-command.cs, and the shared endpoint list in dev.cs. Trigger (produced): anyone reading them after the merge. Impact: they misdescribed how the released nupkg is built. Fix: edit the four texts. Fixed in 5ad0b0e: the guide now says the push runs `dev workflow --mode merge` (install the dev CLI, clean, Release build, test) and then uploads coverage followed by Packages-{run_number}, which matches the step order in workflow-command.cs and workflow.yml. The other three texts also match the code. Recurrence: none proposed; code cannot check this prose.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: tools/dev-cli/endpoints/dotnet-test-runner.cs:4

Opportunity. The new runner's non-obvious choices were not recorded in the file. Trigger (produced): a later edit that adds --no-build, enables --filter, or renames the results folder. Impact: standalone `dev test`, option handling, or the coverage upload could break. Fix: add a Design region. Fixed in 5ad0b0e: the region states why the run builds, why --filter is left out, why single files are refused, and that artifacts/coverage must match the upload step in .github/workflows/workflow.yml. Each statement matches the runner code and the workflow. Recurrence: the upload step's `if-no-files-found: error` catches a path mismatch on push.

## Reviewer summary

Round 2 review of task 037 at cb2175b. Both round 1 findings are fixed, I found nothing new, and the disposition is clean.

The fix commit (5ad0b0e) changes only the release guide, comments and the kitchen, so the behaviour reviewed in round 1 is unchanged. I compared each edited text with the code it describes:
- M1: the release guide, the packaging comments, the workflow command's Purpose and the dev CLI's endpoint list now match the shared pipeline.
- M2: the test runner now has a Design region with all four reasons I asked for.

I ran no build, test or audit; I relied on the implementer's record, which shows self-install, build and audit passing after the fix. I added a review disposition section to Results in work.md and left it unstaged for the host.

Two things still need checking outside this review:
- Only a filtered test class was run locally, so the full suite is left to the pull request's CI.
- The task's "done when" (a push uploads both the package and the coverage file) can only be confirmed on the first product push to master. The record says so.
