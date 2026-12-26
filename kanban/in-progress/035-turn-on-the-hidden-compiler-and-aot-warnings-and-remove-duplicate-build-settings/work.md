## Session

- Implementation by Codex, 2026-12-26 UTC
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:38:28Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0747a58b-2501-4364-9d8d-522ec82dba0c, max-turns 80, artifacts verdict.json — 2026-12-26T19:40:15Z

## Goal (implementer restatement)

Turn on the hidden compiler and AOT warnings, and remove duplicate build settings
- Delete the root package metadata, the second switch, the default, the asset settings on the version, and the `.gitkeep`. Move the `CA1303` line to where it applies.
- **RR-library-06:** AOT-friendly claim has no build check (`IsAotCompatible` not set).
- **RR-build-ci-05:** `WarningLevel` 5 turns off every compiler warning added since C# 9.
- **RR-dev-cli-05:** 17 diagnostics are off, including the four AOT and trimming ones, and only one is explained.
- **RR-build-ci-09:** Small duplicates and leftovers in the build files.
- Set `IsAotCompatible` in the library project.
- Delete `WarningLevel` (`Directory.Build.props:19`).
- Empty the `NoWarn` list at `tools/dev-cli/Directory.Build.props:8`. Put back only the ids that still fire, each with a reason. Start with `IL2026` and `IL3050`.
- Delete the duplicates in RR-build-ci-09. T1 has already removed the license lines. Move `CA1303` to where it applies; task 032 comes first because the debug text may be what triggers it in the library.
- **Unknown:** how many warnings appear. If there are many, fix the library first and split off the dev CLI.
- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.
- Leave the license lines in both props files alone.

## Review

- Round 1: Blocked — open M1

## Notes

Task 032 was complete. Both Unlicense declarations remain as required. The CLI already omitted IL2026 and IL3050, leaving 15 suppressed IDs at the start. With the list empty, self-install stopped at compilation with 5 CA1515, 189 CA1849 and 36 CA2007 errors across local and packaged commands. Only these three rules needed exceptions. No CA1303 diagnostic appeared in the CLI or solution, so neither needs a suppression.

## Results

The library now checks Native AOT and trimming compatibility during builds. The SDK selects warning level 11 for net11.0. The dev CLI retains three documented exceptions out of 15, with all IL diagnostics enabled. Removed duplicate build settings and the redundant documentation placeholder, and reduced the suppression baseline.

### Review

- Round 1, effort 1, roster general, reviewed 9ea12b9. One open suggestion (M1), no bugs or nits. Disposition is pending a fix pass. See `review/round-1/merged.md`.

### How to validate

- Smoke with `dotnet run --file tools/dev-cli/dev.cs -- self-install`. Expect the native CLI in bin. Passed after restoring the three documented exceptions.
- `./bin/dev build` passed in Release with zero warnings and zero errors. Expect the library package and test assembly to build.
- `dotnet msbuild source/*/*.csproj -p:Configuration=Release -getProperty:WarningLevel,EnableNETAnalyzers,IsAotCompatible,EnableAotAnalyzer,EnableTrimAnalyzer,ManagePackageVersionsCentrally,NoWarn` confirmed level 11, all five switches true and only SDK defaults 1701 and 1702 in NoWarn.
- No production source or test file changed. No targeted test run applies.
- `ganda repo audit --fix` passed 47 checks with zero failures. Two advisories remain outside this card, the package project URL returned HTTP 404 and the _Imports.cs pattern in .editorconfig matched no files.
