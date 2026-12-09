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

## Checklist

- [ ] Update the `TimeWarp.Terminal` pin to 2.0.0-beta.8
- [ ] Bump the package version to 1.0.0-beta.17
- [ ] `./bin/dev build` and `./bin/dev test` pass
- [ ] `ganda nuget outdated` reports no outdated packages
- [ ] `ganda repo audit` is clean

## Session

- Created: cf13c603-6784-4172-a17b-4a7fc0b60601 (2026-12-09)

## Notes

Requested by Steven 2026-12-09: "update it and bump your version in same task".
