# Bump version to 1.0.0-beta.18 to prove the promote pipeline

## Description

Task 020 (PR #17) moved the release workflow to the promote-only pipeline. It has not run for a real
release yet. Bump the package version so a release can be cut from master and prove the pipeline
promotes the CI-built artifact.

## Requirements

- `source/Directory.Build.props`: `<Version>` 1.0.0-beta.17 -> 1.0.0-beta.18. Nothing else.
- Make no hand commits on the branch after the bump commit; the merge tree must stay attested.
- Do not cut the release in this task. The launcher session runs `dev release` from master after
  the merge and green master CI.

## Checklist

- [ ] Bump the package version to 1.0.0-beta.18
- [ ] `./bin/dev build` and `./bin/dev test` pass
- [ ] `ganda repo audit` is clean

## Session

- Created: cf13c603-6784-4172-a17b-4a7fc0b60601 (2026-12-09)

## Notes

Requested by Steven 2026-12-09: "bump version and cut a release to prove the pipeline".
