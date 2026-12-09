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

- [ ] Read the promote pipeline in `timewarp-terminal` / `timewarp-amuru` `workflow.yml`
- [ ] Master CI uploads the `Packages-*` artifact
- [ ] Release run: tag-gate, check-version, locate-run, download-artifact, verify, push; no rebuild
- [ ] `mode=probe` and break-glass dispatch behave as in the pattern
- [ ] `documentation/developer/guides/releasing.md` describes the flow
- [ ] `gh workflow run workflow.yml -f mode=probe` succeeds on the branch
- [ ] `./bin/dev release --dry-run` still passes all guards on master after merge

## Session

- Created: cf13c603-6784-4172-a17b-4a7fc0b60601 (2026-12-09)

## Notes

Requested by Steven 2026-12-09: "file task to move it to follow our pattern".
