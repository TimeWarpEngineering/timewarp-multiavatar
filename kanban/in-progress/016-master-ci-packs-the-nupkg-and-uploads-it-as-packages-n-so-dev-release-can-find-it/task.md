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

## Checklist

- [ ] A push run on master packs the nupkg
- [ ] The run uploads it as `Packages-${{ github.run_number }}` and fails when no nupkg is found
- [ ] `ganda repo audit` passes
- [ ] After merge, the master push run carries a `Packages-*` artifact and `dev release --dry-run` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-11-29), filed from the jenzi session while running the refresh wave for Steven

## Notes

Same class of gap as timewarp-heroicons 018 and timewarp-build-tasks 015.
After this merges and master CI is green, resume the wave:
`ganda task wave --resume 20261128T223459Z-6b848e`.
