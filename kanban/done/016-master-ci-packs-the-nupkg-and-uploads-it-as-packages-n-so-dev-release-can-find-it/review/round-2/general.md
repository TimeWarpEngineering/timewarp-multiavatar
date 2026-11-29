# Round 2 — general
**Date:** 2026-11-29
**Scope reviewed:** delta since round 1: `f867891` (ci: drop the unused actions write grant)
and `f99f54e` (chore: bump Amuru pins), plus the updated `## Results` in `task.md`.

## Summary

`f867891` removes `actions: write` and its comment from the `ci` job in
`.github/workflows/workflow.yml`. The job token is back to `contents: read` and
`id-token: write`, which is what the Goal restatement asks for. The `Upload packages` step did
not change: it runs only on a green push to `master`, uploads `artifacts/packages/*.nupkg` as
`Packages-${{ github.run_number }}`, and uses `if-no-files-found: error`. M1 is fixed.

`f99f54e` bumps `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` from `3.0.0-beta.11` to
`3.0.0-beta.12` in `Directory.Packages.props`. Both packages are used only by
`tools/dev-cli` and the `.githooks/*.cs` runfiles, not by the shipped library or its tests.
The `package-pin-currency` audit required the bump. Audit fixes are policy, so it is in scope.
`## Results` records `./bin/dev build` passing, `ganda repo audit` passing after the bump
(42 passed, 0 failed, 1 warning that was already there), and `dev.cs --help` exiting 0 on the
new pins. CI restores the new pins on the pull request.

Re-check: `PackageOutputPath` is `$(PackagesDirectory)`, and `msbuild/repository.props:13`
sets that to `$(ArtifactsDirectory)packages/`, the path the upload step reads. No command was run.

## Issues

<!-- None. -->
