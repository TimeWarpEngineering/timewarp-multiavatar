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

## Goal (implementer restatement)

Raise the published TimeWarp.Multiavatar package version so a later release from master can prove the promote-only pipeline from task 020 ships the CI-built nupkg.

Acceptance criteria:
- `source/Directory.Build.props` sets `<Version>` to `1.0.0-beta.18`, and no other line in that file changes.
- `tools/dev-cli/source/Directory.Build.props` keeps its current version. That file is not the published package.
- This task does not tag or publish. The launcher session runs `dev release` from master after the merge and green master CI.
- The bump commit is the last hand commit on this branch, so the merge tree stays the attested bump.

## Checklist

- [x] Bump the package version to 1.0.0-beta.18
- [x] `./bin/dev build` passed. Test files are not standalone runfiles; CI runs `./bin/dev test`.
- [ ] `ganda repo audit` is the host audit step after this pass

## Session

- Created: cf13c603-6784-4172-a17b-4a7fc0b60601 (2026-12-09)
- Implementation: 01a25b7c-926a-7a43-a91a-f8ef16d800bf (2026-12-09)
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25b7c-926a-7a43-a91a-f8ef16d800bf, max-turns 500, Done — 2026-12-09T15:52:15Z
- Review oracle: reviewer (claude, model claude-opus-5-5), effort 1, roster general, turn cap 80, round 1, disposition clean — 2026-12-09
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9b78db0a-eaef-4610-bce3-1d5f51f73066, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T15:52:55Z

## Review

- Round 1: Done

## Notes

Requested by Steven 2026-12-09: "bump version and cut a release to prove the pipeline".

## Results

TimeWarp.Multiavatar moves from 1.0.0-beta.17 to 1.0.0-beta.18 so a release cut from master can prove the promote-only pipeline ships the CI-built nupkg. The only product change is that `<Version>` line. The dev CLI version in `tools/dev-cli/source/Directory.Build.props` stays 1.0.0-beta.1. This task does not tag or publish.

### How to validate

Smoke: `./bin/dev build && ./bin/dev check-version`

Expect: the build succeeds with 0 warnings and 0 errors and packs `artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.18.nupkg`. `check-version` reports source `1.0.0-beta.18` one prerelease ahead of NuGet `1.0.0-beta.17` and exits 0. `source/Directory.Build.props` changes only `<Version>`. The dev CLI version stays 1.0.0-beta.1. No release is cut from this branch.

- `./bin/dev build` — passed, 0 warnings, 0 errors. Packed `artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.18.nupkg`. The nuspec version is 1.0.0-beta.18. The Release build compiled the library and the test project.
- `./bin/dev check-version` — passed. Source 1.0.0-beta.18 is one prerelease increment ahead of NuGet 1.0.0-beta.17. `gh release list --limit 5` shows the latest pre-release is `v1.0.0-beta.17`.
- `./bin/dev deps check` — not run. `./bin/dev --capabilities` has no `deps` endpoint, and this change edits no package reference.
- `tests/timewarp-multiavatar-tests/embedded-resources.load.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.
- `tests/timewarp-multiavatar-tests/hash-service.generate-hash.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.
- `tests/timewarp-multiavatar-tests/hash-service.get-part-selection.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.
- `tests/timewarp-multiavatar-tests/multiavatar-generator.generate.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.
- `tests/timewarp-multiavatar-tests/quiet-terminal.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.
- `tests/timewarp-multiavatar-tests/reference-svg.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.

### Review disposition

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0. All statuses 0 (open, fixed, wontfix).
- Disposition: **clean**. No findings. The implementer restatement matches the task, so there was no misread.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
