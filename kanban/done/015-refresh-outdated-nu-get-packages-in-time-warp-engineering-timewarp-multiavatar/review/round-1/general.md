# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** `master...HEAD` product diff (`Directory.Packages.props`, `source/Directory.Build.props`) plus task.md Results.

## Summary

The change raises six TimeWarp pins in `Directory.Packages.props` to exactly the versions the
wave listed (Nuru and Nuru.DevCli 4.0.0-beta.18, Build.Tasks 2.0.1-beta.2, Amuru and Amuru.Tools
3.0.0-beta.11, Terminal 2.0.0-beta.3). It splits the jammed one-line pin block back into one
`PackageVersion` per line, adds the trailing newline, and sets `<Version>` to `1.0.0-beta.16`
with a `-beta.N` suffix. SourceGenerators 1.0.0-beta.17 and BannedApiAnalyzers 5.6.0 keep their
versions and metadata (PrivateAssets/IncludeAssets unchanged). Edits stay in this repo.

Every consumer is centrally managed: `tools/dev-cli/Directory.Build.props` uses
`PackageReference` with no version, and the `.githooks/*.cs` `#:package` directives also carry no
version. No `VersionOverride` exists, so no stale pin is left behind. The goal restatement matches
the task. The recorded Results cover the build, check-version, self-install, and audit, and
`### How to validate` is present. Tests were not run locally, and the record says CI runs them.
For a pin-only change that is acceptable. Risk is low.

## Issues

None.
