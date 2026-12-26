# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 72ba49207b324722397e7a27afa8d04b0c637b04..8cd7bab76d60a96d816daf1139730279a4764059
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/guides/releasing.md:30

Opportunity (documentation drift). This change replaced the push pipeline, but four descriptions still state the old one. Trigger (produced): anyone reading the release guide or these comments after the merge. (1) documentation/developer/guides/releasing.md:30 says the push runs `restore → build (Release) → test → upload Packages-{run_number}`; it now runs `dev workflow --mode merge`, which is self-install → clean → build (Release) → test, and then the job uploads coverage and Packages-{run_number}. (2) source/Directory.Build.props:8 says "the push job's dotnet build" writes the nupkg; that step was deleted, and the push job now builds through dev workflow. (3) tools/dev-cli/endpoints/workflow-command.cs:2 (Purpose) says only "pull requests build and test"; pushes and merge dispatches do too. (4) tools/dev-cli/dev.cs:6-7 lists the shared endpoints as clean, self-install, check-version, release; `test` is now shared as well. Impact: the guide and source regions misdescribe how the released nupkg is built. Fix: edit those four texts; no code change. Recurrence: none proposed; this is prose that code cannot check.

### M2 — Severity: nit — Status: open

- Location: tools/dev-cli/endpoints/dotnet-test-runner.cs:1

Opportunity. The new runner makes several non-obvious choices, but the file has only a Purpose region; the reasons are in the kitchen's work.md Notes or nowhere. Trigger (produced): a later edit to this file, for example adding --no-build as the old YAML had, enabling --filter, or renaming the results folder. Impact: a standalone `dev test` could stop building, --filter would fail as an unknown option in the test host, or the push job's coverage upload would fail because workflow.yml reads artifacts/coverage and errors when it is empty. Fix: add a short Design region stating that (a) the run builds so that standalone `dev test` works, (b) --filter is left out because the Jaribu Microsoft.Testing.Platform host rejects it, (c) single files are refused because the tests are a project, not runfiles, and (d) the artifacts/coverage path must match the coverage upload step in .github/workflows/workflow.yml. Recurrence: the upload step's `if-no-files-found: error` already catches a path mismatch on push; the region covers the rest.

## Reviewer notes

Reviewed the full diff from 72ba492 to 8cd7bab against task.md, the goal restatement and the recorded Results, plus the code it reaches: the TimeWarp.Nuru.DevCli 4.0.0-beta.28 source (test route, test session, runner interface, PullRequestBuildClassifier, CiModeDetector, clean command), the workflow YAML, the props files and the release guide.

Correctness: --mode merge maps to CiMode.Merge. The classifier returns a full build for any event other than pull_request, so a push or merge dispatch always reaches build and test. A step failure sets the exit code and the uploads are gated on success(). The runner passes the same coverage options and results folder as the deleted YAML step and runs from the repository root. The test host's help lists filter-class, filter-method, filter-tag and exclude-tag, with the tag options repeatable, which matches the runner's declared support. The shared session refuses --filter before anything runs. The quiet build path now sets the child's exit code. Git.FindRoot has a single call site left in the repository's own code, in the new helper. Changing the coverage upload from warn to error fits the task's done-when. The package upload and release job are unchanged.

Plan alignment: every item under What to do is implemented, and the restatement matches the task. Dropping `dev test --quiet` is an intended break and no caller remains in the repository.

Record: Results and How to validate cover self-install, build, a filtered test run with coverage output, the quiet exit code, option refusal and the audit. The full suite was not run locally and is left to CI. The hosted uploads are stated as unverified until the next product push.

Conclusion: no bugs. Two open findings, stale descriptions of the push pipeline (M1) and a missing Design region on the new runner (M2). No gates or targeted build or test commands were run; the only executable started was the already built test host with --help, to check its filter options.
