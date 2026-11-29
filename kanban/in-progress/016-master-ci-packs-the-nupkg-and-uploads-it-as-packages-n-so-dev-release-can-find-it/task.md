# Master CI packs the nupkg and uploads it as Packages-N so dev release can find it

## Description

The TimeWarp.* refresh wave `20261128T223459Z-6b848e` parked multiavatar task 015 on 2026-11-29:

> Release 1.0.0-beta.16 refused: dev release --dry-run refused: Error: no successful CI run of
> workflow.yml with a Packages-* artifact exists for a604b0c

The push run on master is green (run 46204900918, commit a604b0c) and its only artifact is
`coverage`. In `.github/workflows/workflow.yml` the push path runs restore, build, test and the
coverage upload. Pack and the package upload run only on a `release` event or a
`workflow_dispatch` with mode `release` or `dry`. So no master run ever carries `Packages-N`,
and the release guard in the dev CLI refuses every release.

Make the push run on master pack the nupkg and upload it as
`Packages-${{ github.run_number }}`. Follow timewarp-terminal and timewarp-amuru, whose master
runs carry `Packages-N`. The upload should fail the run when no nupkg is found.

Blocks: the wave's multiavatar 1.0.0-beta.16 release, and behind it timewarp-architecture
2.0.0-beta.34 and timewarp-ganda 1.0.0-beta.39.

## Goal (implementer restatement)

A push of `master` must pack `TimeWarp.Multiavatar` and upload that nupkg as
`Packages-<run number>`, or fail the run when the file is missing. The push path
used to restore, build, test, and upload `coverage` only. Packing ran for a
published release or a `workflow_dispatch` in `release` or `dry` mode, and nothing
uploaded `Packages-*`, so `dev release` refused the green commit.

Acceptance:

- The same Release build the master push already runs writes the nupkg to
  `artifacts/packages` (the path timewarp-terminal and timewarp-amuru publish via
  `PackageOutputPath`). Packing is Release-only, so a Debug build of the tests does
  not replace that package.
- On a green push to `master`, the workflow uploads `artifacts/packages/*.nupkg` as
  `Packages-${{ github.run_number }}` with `if-no-files-found: error`. Pull requests,
  dispatch, and the release event do not upload that artifact.
- The `ci` job token stays `contents: read` and `id-token: write`. The upload uses
  the runner runtime token, so the job does not grant `actions: write`.
- `ganda repo audit` passes.
- After merge, the master push run carries `Packages-*` and `dev release --dry-run`
  can see it. That check waits on the merge.

## Checklist

- [x] A push run on master packs the nupkg
- [x] The run uploads it as `Packages-${{ github.run_number }}` and fails when no nupkg is found
- [x] `ganda repo audit` passes
- [ ] After merge, the master push run carries a `Packages-*` artifact and `dev release --dry-run` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-11-29), filed from the jenzi session while running the refresh wave for Steven
- Implementer: Release builds pack `TimeWarp.Multiavatar` into `artifacts/packages`. The master push uploads that nupkg as `Packages-<run>` and fails when it is missing.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-29T01:06:00Z
- Review oracle round 1: claude (Opus 5.5), effort 1, roster general, max-turns 80. One open suggestion (M1), fix pass requested — 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3b0ac658-ecce-4705-9c77-d0397abc639f, max-turns 80, artifacts general.md, merged.md — 2026-11-29T01:07:30Z
- Fix pass (implement-fix-2): dropped `actions: write` and its comment from the `ci` job. The upload step is unchanged. `actions/upload-artifact@v4` uses the runner runtime token; this repo has no artifact-prune step that would need the grant. — 2026-11-29
- Boy-scout: the commit attest then failed `package-pin-currency`. `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` moved from `3.0.0-beta.11` to `3.0.0-beta.12` in `Directory.Packages.props`. Both are dev-only pins. Amuru's beta.12 cut shipped no new public API. `dotnet run --file tools/dev-cli/dev.cs -- --help` exited 0 on the new pins. — 2026-11-29

- Review oracle round 2: claude (Opus 5.5), effort 1, roster general, max-turns 80. M1 verified fixed. No new findings. Disposition clean. — 2026-11-29

## Review

- Round 1: M1 applied on the fix pass.
- Round 2: Done
## Notes

Same class of gap as timewarp-heroicons 018 and timewarp-build-tasks 015.
After this merges and master CI is green, resume the wave:
`ganda task wave --resume 20261128T223459Z-6b848e`.

## Results

The Release build (`./bin/dev build`, and the push job's `dotnet build --configuration Release`) writes `TimeWarp.Multiavatar.<version>.nupkg` to `artifacts/packages` via `PackageOutputPath`. `GeneratePackageOnBuild` is Release-only, so a Debug build of the test project does not replace that package. On a green push to `master`, `.github/workflows/workflow.yml` uploads `artifacts/packages/*.nupkg` as `Packages-${{ github.run_number }}` with `if-no-files-found: error`. The `ci` job token is `contents: read` and `id-token: write`. `actions/upload-artifact@v4` publishes with the runner runtime token, so the job does not grant `actions: write`. Pull requests, `workflow_dispatch`, and the release event do not upload. The release path still packs to `nupkgs` and pushes that copy to NuGet.

No test file covers `PackageOutputPath`, `GeneratePackageOnBuild`, or the workflow upload. None was added or edited. CI runs the suite on the pull request.

`ganda repo audit` passed with one pre-existing warning, `vscode-window-icon`. It was left.

The last checklist item waits on merge. This walk does not merge.

### How to validate

Smoke: `./bin/dev build && ls artifacts/packages/*.nupkg`

Expect: the Release build prints `Successfully created package '…/artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.16.nupkg'`, that file is the only `*.nupkg` under `artifacts/packages`, and a later Debug build of `tests/timewarp-multiavatar-tests` does not change its hash. After merge, the master push run of `workflow.yml` uploads `Packages-<run number>` (`if-no-files-found: error`), and `dev release --dry-run` for `1.0.0-beta.16` finds that artifact.

Gates (fix pass, after dropping `actions: write`):

- `./bin/dev build`: pass, 0 warnings, 0 errors. Packed `artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.16.nupkg`.
- Test files: none added or edited. No test names the workflow, `PackageOutputPath`, or `GeneratePackageOnBuild`. Not run here. CI runs the suite on the pull request.
- `ganda repo audit`: the run before the pin bump passed (exit 0, 42 passed, 0 failed, 1 warning). The commit attest then failed `package-pin-currency` (`TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` `3.0.0-beta.11` behind `3.0.0-beta.12`). After that bump, `ganda repo audit` passed again: exit 0, 42 passed, 0 failed, 1 pre-existing warning (`vscode-window-icon`).

Smoke check beside the build: `dotnet build tests/timewarp-multiavatar-tests/timewarp-multiavatar-tests.csproj -c Debug` left the Release nupkg hash unchanged (`edd2132097992a0f15e4469cc3966a59f9a6872c592b9a2da91f0642d1925de8`).

### Review

Round 1 (effort 1, general): 0 bug, 1 suggestion, 0 nit. M1 asked to drop the unneeded
`actions: write` grant and its comment in `.github/workflows/workflow.yml`. The fix pass
removed both and left the upload step.

Round 2 (effort 1, general) covered the fix delta (`f867891`, `f99f54e`). M1 is fixed. The
Amuru pin bump affects only dev tooling and was required by the audit. No new findings.

Final counts: bug 0, suggestion 1 fixed, nit 0. 0 open, 0 wontfix.
Disposition: **clean** (2 rounds). Files: `review/review-framework.md`,
`review/round-1/general.md`, `review/round-1/merged.md`, `review/round-2/general.md`,
`review/round-2/merged.md`, `review/disposition.md`.
