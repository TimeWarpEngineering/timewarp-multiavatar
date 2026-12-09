# Update TimeWarp.Terminal to 2.0.0-beta.8 and bump package version

## Description

`ganda nuget outdated` reports one outdated package: `TimeWarp.Terminal` 2.0.0-beta.7 -> 2.0.0-beta.8.
The library project `source/timewarp-multiavatar/timewarp-multiavatar.csproj` references it without
`PrivateAssets=all`, so the pin flows to consumers of the TimeWarp.Multiavatar package. Update the pin
and bump this repo's package version in the same change so the new dependency ships in a new version.

## Requirements

- `Directory.Packages.props`: `TimeWarp.Terminal` 2.0.0-beta.7 -> 2.0.0-beta.8.
- `source/Directory.Build.props`: `<Version>` 1.0.0-beta.16 -> 1.0.0-beta.17 (confirm it is greater
  than the last release with `./bin/dev check-version` or `gh release list --limit 5`).
- Leave `tools/dev-cli/source/Directory.Build.props` version alone; it is not the published package.
- Do not cut a release. That waits for an explicit ask.

## Goal (implementer restatement)

Raise the TimeWarp.Terminal pin the published library exposes to consumers, and put that pin in a new TimeWarp.Multiavatar package version.

Acceptance criteria:
- `Directory.Packages.props` pins `TimeWarp.Terminal` at `2.0.0-beta.8`.
- `source/Directory.Build.props` sets `<Version>` to `1.0.0-beta.17`, which is greater than the latest GitHub release `v1.0.0-beta.16`.
- `tools/dev-cli/source/Directory.Build.props` keeps its current version. That file is not the published package.
- This change does not tag or publish a release.

## Checklist

- [x] Update the `TimeWarp.Terminal` pin to 2.0.0-beta.8
- [x] Bump the package version to 1.0.0-beta.17
- [x] `./bin/dev build` passed. Test files are not standalone runfiles; CI runs `./bin/dev test`.
- [x] `ganda nuget outdated` reports no outdated packages
- [ ] `ganda repo audit` is the host audit step after this pass

## Session

- Created: cf13c603-6784-4172-a17b-4a7fc0b60601 (2026-12-09)
- Implementation: 01a25b56-91e1-78e0-87b7-4399c78b2b94 (2026-12-09)
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25b56-91e1-78e0-87b7-4399c78b2b94, max-turns 500, Done — 2026-12-09T15:09:56Z
- Review oracle: reviewer (claude, model claude-opus-5-5), effort 1, roster general, max-turns 80, round 1, disposition clean — 2026-12-09
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 0f775796-8029-429e-b019-6608590eab5b, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T15:10:45Z

## Review

- Round 1: Done

## Notes

Requested by Steven 2026-12-09: "update it and bump your version in same task".

## Results

TimeWarp.Multiavatar 1.0.0-beta.17 depends on TimeWarp.Terminal 2.0.0-beta.8. The central pin moved from 2.0.0-beta.7 because the library reference has no PrivateAssets=all, so consumers receive the new terminal package only when this package version moves. The dev CLI version in `tools/dev-cli/source/Directory.Build.props` stays 1.0.0-beta.1. No release was cut.

### How to validate

Smoke: `./bin/dev build && ./bin/dev check-version && ganda nuget outdated`

Expect: the build succeeds with 0 warnings and 0 errors and packs `artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.17.nupkg` with a dependency on TimeWarp.Terminal 2.0.0-beta.8. `check-version` reports source `1.0.0-beta.17` one prerelease ahead of NuGet `1.0.0-beta.16` and exits 0. `ganda nuget outdated` reports every pin current. `Directory.Packages.props` pins Terminal at 2.0.0-beta.8 and `source/Directory.Build.props` sets Version to 1.0.0-beta.17. The dev CLI version stays 1.0.0-beta.1.

- `./bin/dev build` — passed, 0 warnings, 0 errors. Packed `artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.17.nupkg`. The nuspec depends on TimeWarp.Terminal 2.0.0-beta.8. The solution build compiled the library and the test project.
- `./bin/dev check-version` — passed. Source 1.0.0-beta.17 is one prerelease increment ahead of NuGet 1.0.0-beta.16. `gh release list --limit 5` shows the latest pre-release is `v1.0.0-beta.16`.
- `ganda nuget outdated` — passed, exit 0. All 11 pins are current, including TimeWarp.Terminal 2.0.0-beta.8.
- `./bin/dev deps check` — not run. `./bin/dev --capabilities` has no `deps` endpoint.
- `tests/timewarp-multiavatar-tests/embedded-resources.load.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.
- `tests/timewarp-multiavatar-tests/hash-service.generate-hash.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.
- `tests/timewarp-multiavatar-tests/hash-service.get-part-selection.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.
- `tests/timewarp-multiavatar-tests/multiavatar-generator.generate.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs it. The Release build compiled it.

### Review disposition

- 1 round, effort 1, roster general. Final counts: 0 bug, 0 suggestion, 0 nit (0 open, 0 fixed, 0 wontfix).
- Disposition: `clean`.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
