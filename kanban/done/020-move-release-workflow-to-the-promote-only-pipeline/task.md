# Move release workflow to the promote-only pipeline

## Description

The `release: published` run in `.github/workflows/workflow.yml` rebuilds and repacks the package at
the tag (`Restore dependencies (release)` -> `Build (release)` -> `Pack` -> `Push to NuGet`). The org
convention (see the `tw-release` skill) is that the release pipeline PROMOTES the artifact the master
push CI run already built, byte-identical, and never rebuilds:

tag-gate -> check-version -> locate-run -> download-artifact -> verify -> push

Seen on the v1.0.0-beta.17 release, 2026-12-09, run
https://github.com/TimeWarpEngineering/timewarp-multiavatar/actions/runs/48334087983: the single `ci`
job built, packed, and pushed at the tag. The package was correct, but it is not the CI-built artifact.

## Goal (implementer restatement)

A published release must ship the nupkg the green master push already built for that commit. The release job must not restore, build, or pack the product again. It finds that CI run, downloads its `Packages-*` artifact, checks that the package id and version match the tag, checks the ganda attestation of that commit's tree, and pushes the downloaded nupkg through OIDC trusted publishing.

A master push keeps uploading that artifact. `workflow_dispatch` stays on `workflow.yml`: `mode=probe` only exchanges the OIDC token, and publishing from a dispatch requires `mode=release` together with `confirm=release` on the tagged commit. A plain dispatch builds and tests and does not publish. `documentation/developer/guides/releasing.md` describes this repo's flow. This task does not cut a release.

## Requirements

- Master push CI uploads the packed `Packages-*` artifact that a release will ship.
- The release run locates the green master CI run for the tagged commit, downloads that artifact,
  verifies it (package set and version match the tag, ganda attestation of the target tree), and
  pushes it through OIDC trusted publishing. It does not restore, build, or pack.
- Keep `workflow_dispatch` modes in line with the pattern: `mode=probe` (OIDC login only) and
  break-glass `mode=release` + `confirm=release`, pinned to the tagged commit. A plain dispatch never
  publishes.
- Keep the workflow file name `workflow.yml`; the NuGet trusted-publishing policy is bound to it.
- Model it on a sibling repo that already follows the pattern. `timewarp-terminal` and
  `timewarp-amuru` are the closest in size (single package); `timewarp-nuru` is the fullest reference.
- Add or update `documentation/developer/guides/releasing.md` to describe the flow for this repo.
- Do not cut a release as part of this task. The next real release proves the pipeline.

## Checklist

- [x] Read the promote pipeline in `timewarp-terminal` / `timewarp-amuru` `workflow.yml`
- [x] Master CI uploads the `Packages-*` artifact
- [x] Release run: tag-gate, check-version, locate-run, download-artifact, verify, push; no rebuild
- [x] `mode=probe` and break-glass dispatch behave as in the pattern
- [x] `documentation/developer/guides/releasing.md` describes the flow
- [x] `gh workflow run workflow.yml -f mode=probe` succeeds on the branch
- [ ] `./bin/dev release --dry-run` still passes all guards on master after merge

## Session

- Created: cf13c603-6784-4172-a17b-4a7fc0b60601 (2026-12-09)
- Implement oracle: promote-only release pipeline (2026-12-09)
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25b68-06a1-7b53-bcb8-303eeaabfb61, max-turns 500, Done — 2026-12-09T15:38:20Z
- Review oracle: Claude Code (claude-opus-5-5), headless, effort 3, roster general, turn cap 200 — round 1, disposition clean (2026-12-09)
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 65979221-c462-454e-90c9-73096be81d6b, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-09T15:40:35Z

## Review

- Round 1: Done

## Notes

Requested by Steven 2026-12-09: "file task to move it to follow our pattern".

## Results

The release job no longer restores, builds, or packs TimeWarp.Multiavatar. A master push still uploads the Release nupkg as `Packages-<run>` (7-day retention, then the two newest). `release: published` and a confirmed break-glass dispatch (`mode=release` and `confirm=release`) run tag-gate, check-version, locate-run, download-artifact, verify, and push that nupkg through OIDC. Verify checks the package id and version and the ganda attestation of the tagged commit's tree. `mode=probe` only logs in. A plain dispatch builds and tests and does not publish. `documentation/developer/guides/releasing.md` describes the flow. This task does not cut a release. `actions: write` is on the `ci` job because the keep-last-two step deletes older `Packages-*` artifacts. The probe on this branch succeeded: https://github.com/TimeWarpEngineering/timewarp-multiavatar/actions/runs/48338551092.

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tools/dev-cli/dev.cs -- workflow --mode release` on this branch, then `gh workflow run workflow.yml --ref task/020-move-release-workflow-to-the-promote-only-pipeline -f mode=probe`.

Expect: the build succeeds. Release mode prints `Pipeline: tag-gate -> check-version -> locate-run -> download-artifact -> verify -> push` and exits 1 with `Pipeline ABORTED — tag pin mismatch` (v1.0.0-beta.17 is an older commit). It does not restore, build, or pack. The probe run succeeds, logs `Trusted publishing OK`, and does not restore, build, or pack. That probe is https://github.com/TimeWarpEngineering/timewarp-multiavatar/actions/runs/48338551092. After merge, `./bin/dev release --dry-run` on a clean master still passes its guards. That command is not run here; this branch is not master.

- `./bin/dev build` — passed, 0 warnings, 0 errors. Packed `artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.17.nupkg`.
- `dotnet run --file tools/dev-cli/dev.cs -- workflow --mode release` — exit 1. Tag pin refused: tag `v1.0.0-beta.17` is `5549e49`, HEAD was `1582df3`. No restore, build, or pack step ran.
- `gh workflow run workflow.yml --ref task/020-move-release-workflow-to-the-promote-only-pipeline -f mode=probe` — passed. Run https://github.com/TimeWarpEngineering/timewarp-multiavatar/actions/runs/48338551092 concluded success. The `release` job logged in with OIDC and printed `Trusted publishing OK`. The `ci` job, the break-glass check, the rebuild-token step, and `Run release pipeline` were skipped.
- No test file was added or edited. No test under `tests/` names `WorkflowCommand`. `./bin/dev test` takes no file argument (it runs the whole suite). Not run. CI runs it on the pull request.
- `./bin/dev deps check` — not run. No package reference changed.

### Review disposition

- Rounds: 1. Roster: general (effort 3, by diff size of 1179 lines).
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No findings. The goal restatement matches the task (no misread).
- The reviewer ran no build, test, or audit; the record above covers the change.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
