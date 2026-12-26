# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 8cd7bab76d60a96d816daf1139730279a4764059..cb2175bcc1cfe1e6b55e725c06d93e6fa1f918b8
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: documentation/developer/guides/releasing.md:28

Opportunity (documentation drift). Four descriptions still stated the old push pipeline: the release guide, the packaging comment in source/Directory.Build.props, the Purpose region of workflow-command.cs, and the shared endpoint list in dev.cs. Trigger (produced): anyone reading them after the merge. Impact: they misdescribed how the released nupkg is built. Fix: edit the four texts. Fixed in 5ad0b0e: the guide now says the push runs `dev workflow --mode merge` (install the dev CLI, clean, Release build, test) and then uploads coverage followed by Packages-{run_number}, which matches the step order in workflow-command.cs and workflow.yml. The other three texts also match the code. Recurrence: none proposed; code cannot check this prose.

### M2 — Severity: nit — Status: fixed

- Location: tools/dev-cli/endpoints/dotnet-test-runner.cs:4

Opportunity. The new runner's non-obvious choices were not recorded in the file. Trigger (produced): a later edit that adds --no-build, enables --filter, or renames the results folder. Impact: standalone `dev test`, option handling, or the coverage upload could break. Fix: add a Design region. Fixed in 5ad0b0e: the region states why the run builds, why --filter is left out, why single files are refused, and that artifacts/coverage must match the upload step in .github/workflows/workflow.yml. Each statement matches the runner code and the workflow. Recurrence: the upload step's `if-no-files-found: error` catches a path mismatch on push.

## Reviewer notes

Reviewed the delta from 8cd7bab to cb2175b. Its only product commit is 5ad0b0e, which edits the release guide, comments in source/Directory.Build.props, dev.cs and workflow-command.cs, and a new Design region in dotnet-test-runner.cs. No executable line, MSBuild property or workflow step changed.

Checked each edited statement against the code. The guide's order (install the dev CLI, clean, Release build, test, coverage upload, package upload) matches workflow-command.cs and workflow.yml. The packaging comment is right that dev workflow calls dev build in Release and that the upload reads artifacts/packages. The runner's Design region matches its supported options, its RunFileAsync refusal and the coverage path in the workflow. A search outside kanban found no remaining description of the old push steps.

The goal restatement still matches the task, so no misread was recorded. The recorded Results cover this pass with self-install, build and audit. No test run was needed for a change to comments and documentation.

Conclusion: M1 and M2 are fixed, there are no new findings, and the disposition is clean. No gates or targeted commands were run.
