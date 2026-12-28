# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 45934489f96c25665748d41cfe4bf06134f9202e..ce232ea68390220ee99914e425169d897c4f1911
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
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tools/dev-cli/endpoints/workflow-command.release-gates.cs:128

Opportunity. Amuru beta.19 with validation off reports a missing executable as a result (NotFound = true, ExitCode -1) instead of throwing Win32Exception, so the old handlers no longer saw a missing gh and the release gate lost its 'install gh' guidance. Fixed in 94c83ed: LocateCiRunAsync deletes the try/catch and returns GhUnavailable when runListCommandOutput.NotFound is true, before the ExitCode check. NotifySoftwareSiteAsync (workflow-command.release.cs:394) deletes its try/catch and assigns exitCode directly. Confirmed by reading the decompiled beta.19 capture and run paths; the recorded smoke test returned GhUnavailable without gh and GhFailed with a failing stub.

## Reviewer summary

Round 2 is clean: M1 is fixed and I found no new issues.

What changed since round 1: commit 94c83ed removed the two obsolete `Win32Exception` handlers. `LocateCiRunAsync` now returns `GhUnavailable` when the command result says `NotFound`, and it checks that before the exit code. `NotifySoftwareSiteAsync` now uses the exit code from `RunAsync` directly.

What I checked: I decompiled the pinned Amuru and Amuru.Tools beta.19 packages and read the paths both calls use. With validation off, a missing program gives `NotFound = true` and exit code -1 on capture, and exit code -1 on run. So the release gate prints its "install gh" message again, and a missing `gh` during site notification stays a non-fatal warning after the push. No `Win32Exception` handler is left in tools/dev-cli.

The implementer's restatement still matches the task, so there is no misread to record.

Gates: I ran no build, test or audit. The record shows a clean `./bin/dev build` on the fix pass, and a smoke test of the compiled method that returned `GhUnavailable` with no `gh` and `GhFailed` with a failing stub. It also shows an audit with 47 passes and 0 failures. There is no local run of the full test suite; that is left to CI. I found no PR for this branch yet, so CI still has to confirm the tests.

I added the review disposition to `## Results` in work.md and left it unstaged for the host. The branch is 6 commits behind master, and those commits touch only this task's kanban files.
