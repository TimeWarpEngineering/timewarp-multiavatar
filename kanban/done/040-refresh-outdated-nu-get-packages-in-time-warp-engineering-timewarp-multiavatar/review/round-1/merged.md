# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 2d8bb656704e7db4cfb09b4f6847479c94f4053e..45934489f96c25665748d41cfe4bf06134f9202e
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
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/workflow-command.release-gates.cs:131

Opportunity. The Amuru beta.19 bump makes the missing-gh handling obsolete. In beta.18 a missing executable threw Win32Exception. In beta.19, with WithNoValidation(), CommandResult.ExecuteCliAsync catches that exception and returns a CommandOutput with ExitCode -1 and NotFound = true (read in the decompiled package; Amuru PR 201, 'report missing executables in command results'). Trigger: release mode runs where gh is not on PATH. Impact: the catch at line 131 no longer sees a missing gh, so LocateRunStatus.GhUnavailable is not returned for it. The run falls through to GhFailed and prints 'gh run list failed ... retry; for auth issues run gh auth login' instead of the intended 'requires the gh CLI ... install gh' guidance. The gate still aborts, so nothing wrong is published. The matching catch at workflow-command.release.cs:399 is also obsolete for this case, because RunAsync already returns -1. Fix: in LocateCiRunAsync, delete the try/catch and return GhUnavailable when runListCommandOutput.NotFound is true, before the ExitCode check. In NotifySoftwareSiteAsync, delete the try/catch and assign exitCode directly. Recurrence: branching on the typed CommandOutput.NotFound property replaces reliance on an exception type the compiler cannot check across a package bump.

## Reviewer summary

Round 1 found one open suggestion, M1. The bump itself is correct and complete.

What changed: the four dev-only pins match the task, and <Version> moved to 1.0.0-beta.22 (the latest tag is v1.0.0-beta.21), which the amended task allows. Two dev-CLI call sites were adapted to Amuru beta.19. The implementer's restatement matches the task, so there is no misread to record.

What I checked: Amuru beta.19 is a large refactor, so I decompiled beta.18 and beta.19 of Amuru and Amuru.Tools and compared the calls this repo makes.
- The two edited calls produce the same command lines as before: `dotnet run --file tools/dev-cli/dev.cs -- self-install` and `gh run download <id> --name --dir`.
- The test, msbuild, `gh api` and `gh run list` calls pass the same arguments as before.
- `WithApiKey` now sets NUGET_API_KEY instead of passing `--api-key`. The local .NET SDK 11.0.101 reads that variable in its push code, and CI installs 11.0.x, so I expect release pushes to keep working. No push was run.
- TimeWarp.Nuru beta.31 was built against the older Amuru and Terminal. The Amuru members and Terminal color methods it calls still exist, and the Terminal interfaces keep their members.

M1: beta.19 no longer throws when a program is missing if validation is off. The two `Win32Exception` handlers for a missing `gh` no longer catch that case, so the release gate's "install gh" message is lost. The gate still aborts, so nothing wrong gets published.

Gates: I did not run a build, test or audit. The record shows a clean `./bin/dev build`, a successful self-install, two CLI smoke checks, and an audit with 47 passes and 0 failures. It shows no local test run and leaves the full suite to CI. No PR or CI run exists for this branch yet, so CI still has to confirm the tests.

## Reviewer detail

fix pass needed for open findings M1
