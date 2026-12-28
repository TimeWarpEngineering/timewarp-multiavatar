# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 2d8bb656704e7db4cfb09b4f6847479c94f4053e..45934489f96c25665748d41cfe4bf06134f9202e
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: tools/dev-cli/endpoints/workflow-command.release-gates.cs:131

Opportunity. The Amuru beta.19 bump makes the missing-gh handling obsolete. In beta.18 a missing executable threw Win32Exception. In beta.19, with WithNoValidation(), CommandResult.ExecuteCliAsync catches that exception and returns a CommandOutput with ExitCode -1 and NotFound = true (read in the decompiled package; Amuru PR 201, 'report missing executables in command results'). Trigger: release mode runs where gh is not on PATH. Impact: the catch at line 131 no longer sees a missing gh, so LocateRunStatus.GhUnavailable is not returned for it. The run falls through to GhFailed and prints 'gh run list failed ... retry; for auth issues run gh auth login' instead of the intended 'requires the gh CLI ... install gh' guidance. The gate still aborts, so nothing wrong is published. The matching catch at workflow-command.release.cs:399 is also obsolete for this case, because RunAsync already returns -1. Fix: in LocateCiRunAsync, delete the try/catch and return GhUnavailable when runListCommandOutput.NotFound is true, before the ExitCode check. In NotifySoftwareSiteAsync, delete the try/catch and assign exitCode directly. Recurrence: branching on the typed CommandOutput.NotFound property replaces reliance on an exception type the compiler cannot check across a package bump.

## Reviewer notes

Reviewed the product diff master...HEAD (Directory.Packages.props, source/Directory.Build.props, workflow-command.cs, workflow-command.release-gates.cs) against the task and the restatement, plus the other Amuru call sites in tools/dev-cli. The scope matches the task: four dev-only pins, the version the audit fix writes, and two hand fixes for the compile errors the bump exposed. Comparing decompiled beta.18 and beta.19 showed the run, download, test, msbuild, gh api and gh run list calls keep the same arguments. NuGet push now receives the key through NUGET_API_KEY, which the local .NET SDK 11.0.101 reads. TimeWarp.Nuru.DevCli ships as source, so it compiled against the new packages, and the Amuru members and Terminal color methods that TimeWarp.Nuru.dll references still exist. The branch is 5 commits behind master, all kanban-only, and git merge-tree reported no conflict. The recorded results cover build, self-install, smoke checks and audit, and leave the test suite to CI. One suggestion is open: beta.19 returns NotFound instead of throwing for a missing program, which makes two Win32Exception handlers obsolete and loses the release gate's install-gh message.
