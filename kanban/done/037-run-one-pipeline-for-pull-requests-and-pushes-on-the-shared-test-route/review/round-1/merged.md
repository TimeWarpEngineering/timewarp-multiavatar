# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 72ba49207b324722397e7a27afa8d04b0c637b04..8cd7bab76d60a96d816daf1139730279a4764059
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/guides/releasing.md:30

Opportunity (documentation drift). This change replaced the push pipeline, but four descriptions still state the old one. Trigger (produced): anyone reading the release guide or these comments after the merge. (1) documentation/developer/guides/releasing.md:30 says the push runs `restore → build (Release) → test → upload Packages-{run_number}`; it now runs `dev workflow --mode merge`, which is self-install → clean → build (Release) → test, and then the job uploads coverage and Packages-{run_number}. (2) source/Directory.Build.props:8 says "the push job's dotnet build" writes the nupkg; that step was deleted, and the push job now builds through dev workflow. (3) tools/dev-cli/endpoints/workflow-command.cs:2 (Purpose) says only "pull requests build and test"; pushes and merge dispatches do too. (4) tools/dev-cli/dev.cs:6-7 lists the shared endpoints as clean, self-install, check-version, release; `test` is now shared as well. Impact: the guide and source regions misdescribe how the released nupkg is built. Fix: edit those four texts; no code change. Recurrence: none proposed; this is prose that code cannot check.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/dotnet-test-runner.cs:1

Opportunity. The new runner makes several non-obvious choices, but the file has only a Purpose region; the reasons are in the kitchen's work.md Notes or nowhere. Trigger (produced): a later edit to this file, for example adding --no-build as the old YAML had, enabling --filter, or renaming the results folder. Impact: a standalone `dev test` could stop building, --filter would fail as an unknown option in the test host, or the push job's coverage upload would fail because workflow.yml reads artifacts/coverage and errors when it is empty. Fix: add a short Design region stating that (a) the run builds so that standalone `dev test` works, (b) --filter is left out because the Jaribu Microsoft.Testing.Platform host rejects it, (c) single files are refused because the tests are a project, not runfiles, and (d) the artifacts/coverage path must match the coverage upload step in .github/workflows/workflow.yml. Recurrence: the upload step's `if-no-files-found: error` already catches a path mismatch on push; the region covers the rest.

## Reviewer summary

Round 1 review of task 037 at 8cd7bab. The implementation is correct and matches the task. I found no bugs, but two small findings are open: one suggestion and one nit, both text-only edits.

What holds:
- Pushes and merge dispatches now run `dev workflow --mode merge`, and the three YAML steps are gone.
- The shared DevCli classifier builds for every event that is not a pull request, so a push cannot skip the build and then fail the uploads.
- The shared `test` route is opted in through a `dotnet test` runner that carries the same coverage options as the old YAML and writes to the folder the upload step reads.
- `dev build --quiet` returns the child's exit code, and the root lookup now lives in one helper.

What is open:
- M1: the release guide and three code comments still describe the old push pipeline.
- M2: the runner's non-obvious choices are recorded only in the kitchen, not in the file.

I did not run a build, test or audit. I read the recorded results, the DevCli package source and the existing test host's help output. The implementer ran only a filtered test class locally, so the full suite through this route is left to the pull request's CI. The task's "done when" (a push uploads both the package and coverage) can only be confirmed on the first product push to master, and the record says so. The goal restatement matches the task, so I recorded no misread.

## Reviewer detail

fix pass needed for open findings M1, M2
