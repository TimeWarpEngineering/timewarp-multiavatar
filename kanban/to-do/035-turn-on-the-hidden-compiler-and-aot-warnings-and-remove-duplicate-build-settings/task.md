# Turn on the hidden compiler and AOT warnings, and remove duplicate build settings

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 032

## Checklist

- [ ] **RR-library-06:** AOT-friendly claim has no build check (`IsAotCompatible` not set).
- [ ] **RR-build-ci-05:** `WarningLevel` 5 turns off every compiler warning added since C# 9.
- [ ] **RR-dev-cli-05:** 17 diagnostics are off, including the four AOT and trimming ones, and only one is explained.
- [ ] **RR-build-ci-09:** Small duplicates and leftovers in the build files.

## What to do

One Release build and one `self-install` answer three open questions: which warnings appear when each setting changes.

- Set `IsAotCompatible` in the library project.
- Delete `WarningLevel` (`Directory.Build.props:19`).
- Empty the `NoWarn` list at `tools/dev-cli/Directory.Build.props:8`. Put back only the ids that still fire, each with a
  reason. Start with `IL2026` and `IL3050`.
- Delete the duplicates in RR-build-ci-09. T1 has already removed the license lines. Move `CA1303` to where it applies;
  task 032 comes first because the debug text may be what triggers it in the library.
- **Unknown:** how many warnings appear. If there are many, fix the library first and split off the dev CLI.

## Findings

### RR-library-06

- **Where:** `json-serializer-context.cs:6`, `timewarp-multiavatar.csproj:3-14`
- **Fix:** set `<IsAotCompatible>true</IsAotCompatible>` in the library project. Warnings are already
  errors. This review did not build with it, so whether it raises any warning today is not known.

### RR-build-ci-05

- **Where:** `Directory.Build.props:19`
- **Fix:** delete the line. Ten other org repos set the same value.

### RR-dev-cli-05

- **Where:** `tools/dev-cli/Directory.Build.props:5-8`
- **Fix:** remove every id that no longer fires, starting with `IL2026` and `IL3050`. Give a reason for the rest.

### RR-build-ci-09

- **Where:** `Directory.Build.props:6`, `Directory.Build.props:14-15`, `Directory.Build.props:25`,
  `Directory.Build.props:34-36`, `Directory.Packages.props:4`, `Directory.Packages.props:13-14`,
  `documentation/.gitkeep`
- **Fix:** delete the root package metadata, the second switch, the default, the asset settings on the version, and
  the `.gitkeep`. Move the `CA1303` line to where it applies.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.
- Leave the license lines in both props files alone.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T8 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
