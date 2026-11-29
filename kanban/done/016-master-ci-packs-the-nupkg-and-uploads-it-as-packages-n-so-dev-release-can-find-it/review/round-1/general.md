# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** branch `task/016-master-ci-packs-the-nupkg-and-uploads-it-as` vs `master`
(`a12284b`): `.github/workflows/workflow.yml`, `source/Directory.Build.props`, and the task
`## Results` / `### How to validate` record.

## Summary

The change makes the Release build of `source/` pack `TimeWarp.Multiavatar` into
`artifacts/packages` (`PackageOutputPath=$(PackagesDirectory)`, defined in
`msbuild/repository.props`; `GeneratePackageOnBuild` only for Release so the Debug test build
cannot overwrite it). The workflow then uploads `artifacts/packages/*.nupkg` as
`Packages-${{ github.run_number }}` on a green master push with `if-no-files-found: error`.
That matches the task and the restatement. The push job's build is already
`dotnet build --configuration Release`, so the nupkg exists before the upload step. The release
path still builds (now also writing a copy to `artifacts/packages`, harmless) and then
`dotnet pack --no-build --output nupkgs`, which is unaffected. Tests are `IsPackable=false`
via `tests/Directory.Build.props`. Risk is low. One finding: an unneeded token permission
with a comment that states the wrong reason.

## Issues

### Issue 1 — Severity: suggestion
- File: .github/workflows/workflow.yml:45
- Description: The diff adds `actions: write` to the `ci` job with the comment
  "write: upload-artifact publishes Packages-* with the job token." That is not how
  `actions/upload-artifact@v4` works: it uploads through the runner's `ACTIONS_RUNTIME_TOKEN`
  and needs no `GITHUB_TOKEN` permission. This same job already uploads `coverage` with only
  `contents: read` and `id-token: write` (the task cites green master run 46204900918, whose
  artifact is `coverage`). timewarp-terminal and timewarp-amuru grant `actions: write` for a
  different reason, their keep-last-two prune step that deletes older `Packages-*` artifacts
  ("write: keep-last-two prune deletes older Packages-* artifacts."). This repo has no prune
  step. So the grant widens the job token (which also holds `id-token: write` for NuGet
  OIDC) to cancel, re-run, and delete runs and artifacts for no use, and the comment would mislead
  the next reader.
- Suggestion: Remove `actions: write` and its comment. If a prune step is wanted to match the
  siblings, add it in its own change with the siblings' comment; it is not required by this task.
- Status: fixed — fix pass removed `actions: write` and its comment; the upload step is unchanged. 2026-11-29.

## Notes (not findings)

- Recorded gates: `./bin/dev build` passed and produced the nupkg; the Debug test-project build
  left the Release nupkg hash unchanged; `ganda repo audit` passed (1 pre-existing warning).
  The test suite was not run locally. CI runs it on the pull request (the diff touches `source/`
  and the workflow, so the classifier builds). That covers it for this change.
- No targeted command was run by the reviewer.
