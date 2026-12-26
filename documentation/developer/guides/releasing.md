# Releasing TimeWarp.Multiavatar

How this repo cuts and publishes a release. The release run promotes the nupkg
the master push already built. It does not restore, build, or pack that package
again.

## Overview

- **Version source of truth:** `<Version>` in `source/Directory.Build.props`.
  There is no MinVer and no per-project version override. The tag is `v{Version}`.
- **One package.** The repo ships `TimeWarp.Multiavatar`. `IsPackable` and
  `PackageId` come from MSBuild evaluation of every `*.csproj` under `source/`.
  A project that must not ship sets `IsPackable=false`. Do not add `<Version>`
  to a csproj.
- **No symbol package.** CI uploads `artifacts/packages/*.nupkg` only.
  `GeneratePackageOnBuild` is Release-only, so a Debug build does not replace
  that nupkg.
- **The first product walk after a release increments `-beta.N`.** The tag,
  GitHub Release, gates, and NuGet push all use the resulting props version.
- **Prerelease versions use the same pipeline.** `dev release` passes
  `--prerelease` when the version contains `-`.

## Normal release flow

### 1. Merge the first product change after a release

Run `ganda task work <id>` for the next product change. If the branch still
matches the `-beta.N` version on `origin/master` and that version has a
local tag, the walk's `ganda repo audit --fix` increments `N` in
`source/Directory.Build.props` on the task branch. For example,
`1.0.0-beta.20` becomes `1.0.0-beta.21`.
The walk commits the bump and attests it with the rest of the pull request.
Do not add hand commits to that branch after attestation.

Do not file or run a task just to increment the beta. Kanban-only walks
leave the version unchanged. Until the product change merges, `dev release`
refuses the already-tagged version. For a stable version, a major or minor
change, or any other prerelease format, set `<Version>` on a task that
explicitly calls for that change.

See the [released-version rule](https://github.com/TimeWarpEngineering/timewarp-ganda/blob/master/documentation/developer/standards/released-version.md)
from timewarp-ganda task 827.

After the product pull request merges, `workflow.yml` runs `dev workflow --mode merge` on the push
to `master`. The workflow installs the dev CLI, cleans the workspace, builds
in Release, and runs the tests. The `ci` job then uploads the `coverage` artifact
followed by `Packages-{run_number}`.

The Release build writes `TimeWarp.Multiavatar.{Version}.nupkg` to
`artifacts/packages`. On success, and only for a push to `master`, the `ci` job
uploads `Packages-{run_number}` (`if-no-files-found: error`, `retention-days: 7`).
GitHub retains each package artifact for seven days. If it expires before
release, rerun the original push with `gh run rerun <run-id>` first.
Pull requests do not upload packages. Nothing is published yet.

Pushes to `master` skip CI only when every changed path is under `kanban/`.
Every pull request reports CI regardless of the paths changed. On a
pull request, `dev workflow` calls `PullRequestBuildClassifier` and skips the
build when the diff is only declared non-build paths. `readme.md` and
`assets/logo.png` are build paths because they are packed into the nupkg
(`.tools/timewarp/dev-cli/dev.jsonc`).

`dev release` (DevCli 4.0.0-beta.8 and later) walks first-parent history back
across kanban-only commits to the newest green `workflow.yml` run when that
run is the one that carries `Packages-*`.

### 2. Cut the release with `dev release`

From a clean `master` worktree that is in sync with `origin/master`:

```bash
dev release --dry-run
dev release
```

`dev release` reads `<Version>` and runs its guards before creating the
annotated tag `v{Version}` and the GitHub Release. A missing successful
`workflow.yml` run with a `Packages-*` artifact at the release commit refuses
up front. When the tag already exists, resume that release with break-glass.
Do not cut a second tag.

### 3. `release: published` promotes the artifact

Publishing the GitHub Release runs the `release` job. That job does not
restore, build, or pack the product. It runs:

`tag-gate → check-version → locate-run → download-artifact → verify → push`

1. **Tag gate.** On a `release` event, `GITHUB_REF_NAME` must equal
   `v{Version}`. If the tag already exists, `HEAD` must be that tag's commit
   (tag pin). `HEAD` must be an ancestor of `origin/master` (`fetch-depth: 0`).
   The ganda-audit note on `HEAD`'s tree must verify. With no
   `attestation.mode` in `.tools/timewarp/dev-cli/dev.jsonc`, release mode requires a valid
   note. `off` skips the check. `warn` prints an advisory and continues.
2. **Check version.** The shared `check-version` gate runs. None and Partial
   proceed. All aborts ("version already released"). The packable set must be
   non-empty, and every project's evaluated version must equal the props
   version.
3. **Locate CI run.** `gh run list` finds successful `workflow.yml` runs at
   `HEAD`. Pull-request runs are excluded. A push run is preferred.
4. **Download artifact.** The first candidate with a non-expired `Packages-*`
   artifact is downloaded into `artifacts/packages`. An expired or missing
   artifact is a refusal. `gh run rerun <run-id>` regenerates the same commit's
   artifact.
5. **Verify.** Downloaded `.nupkg` names must equal `{PackageId}.{version}.nupkg`
   for the derived set.
6. **Push.** Each nupkg is copied into its own directory and pushed to
   nuget.org with `--skip-duplicate`, using the short-lived OIDC API key.
   `--skip-duplicate` makes a resumed push idempotent. It does not check byte
   identity. The tag pin does that.

Success ends with `Pipeline SUCCEEDED - Packages published to NuGet.org`. The
job then asks timewarp-software to rebuild. That dispatch is best-effort.

## Why promotion, not rebuild

The published bytes are the bytes the master CI run built, tested, and
uploaded. The release job does not compile the product, so a later SDK
resolution cannot change what ships.

## Break-glass

A `workflow_dispatch` with the default `mode=merge` builds and tests. It does
not publish.

Publishing from dispatch requires both `mode: release` and `confirm: release`
(typed exactly). Any other confirm value fails the run at the confirmation step
before NuGet login. When both match, the job runs
`dev workflow --mode release`. The tag-pin check still requires this checkout
to be the tagged commit when `v{Version}` already exists.

Use break-glass to resume a release whose `release: published` run did not
finish (expired artifact, transient `gh` failure, partial NuGet push). Re-run
it from the tagged commit. Do not cut a second tag.

## Trusted publishing

NuGet credentials are not a repository secret. The release job grants
`id-token: write` and runs `nuget/login@v1` with `user: TimeWarp.Enterprises`
on a release event, a confirmed break-glass dispatch, or a probe. The OIDC
exchange yields a short-lived API key. The trusted-publishing policy (this
repo, `workflow.yml`, `TimeWarp.Enterprises`) is configured on nuget.org.
The workflow file name stays `workflow.yml` because that policy names it.

### Probe

```bash
gh workflow run workflow.yml --repo TimeWarpEngineering/timewarp-multiavatar -f mode=probe
```

The probe logs in with OIDC and stops. It does not build or publish. Login
failure means the nuget.org policy is missing or does not match this repo and
`workflow.yml`.

## Operator notes

- **Tokens.** `GH_TOKEN` on the release job is the job token, so locate-run and
  download-artifact can read this repo's Actions artifacts (`actions: read`).
  The timewarp-software dispatch uses a separate GitHub App token in
  `REBUILD_DISPATCH_TOKEN` (org variable `REBUILD_APP_ID`, org secret
  `REBUILD_APP_PRIVATE_KEY`). When the app is not configured, the dispatch warns
  and the site rebuilds on its nightly schedule.
- **Feeds.** `check-version` reads the feeds in `.tools/timewarp/dev-cli/dev.jsonc`
  (`checkVersionConfig.feeds`). When that key is absent it reads nuget.org.
  The release job also grants `packages: read` so a configuration that includes
  the org GitHub Packages feed can authenticate with the job token.
- **Do not pack at release time.** If the artifact for a SHA is gone,
  `gh run rerun <run-id>` rebuilds it from that commit. Then re-run the release
  workflow.
- **Attestation.** The release gate reads `refs/notes/ganda-audit` for `HEAD`'s
  tree. When the note is missing, `ganda repo attest` on that commit, then
  re-run the failed release job. Do not cut a second tag.
