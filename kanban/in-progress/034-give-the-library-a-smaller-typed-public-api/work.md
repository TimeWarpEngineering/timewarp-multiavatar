## Goal (implementer restatement)

Give the library a smaller, typed public API.

- **RR-library-03:** Part selection and `ver` are untyped strings; invalid overrides fail inconsistently (constructed).
- **RR-library-04:** Evidence gap: internal helpers are public and hand out the shared caches (constructed).
- Add a `readonly record struct` for a part selection: a part number checked to be 0 to 15, and a closed theme enum (A, B, C). `GetPartSelection` returns it and `ver` takes it, with each half optional.
- Keep the `"07C"` text in `ToString()`. `ganda multiavatar --output-hash` prints it, and its source then needs no change.
- Delete `AvatarPart`, the string slicing, the length check at `multiavatar-generator.cs:86`, and `GetAllParts`.
- Make `PartTemplates`, `ThemeService`, `ColorReplacementService`, and `Theme` internal. `HashService` stays public. Name the public types in a Design line on `MultiavatarGenerator`.
- This is a breaking change to a beta package. Both findings break the API, so one task means one break.
- **Where:** `multiavatar-generator.cs:15`, `multiavatar-generator.cs:43-60`, `multiavatar-generator.cs:86`, `services/hash-service.cs:34-53`, `services/theme-service.cs:67-73`, `models/avatar-part-selection.cs:7`
- **Fix:** one `readonly record struct` with a part number checked to be 0 to 15 and a closed `ThemeVariant` enum (A, B, C). `GetPartSelection` returns it, `ver` takes it with each half optional as upstream allows, and `ToString()` keeps the `"07C"` text that `ganda multiavatar --output-hash` prints. Delete `AvatarPart`, the string slicing, the length check at line 86, and the `_ => []` arm.
- **Where:** `services/part-templates.cs:80-83`, `services/theme-service.cs:57-60`, `services/theme-service.cs:81`, `models/theme.cs:7`, `services/color-replacement-service.cs:11`
- **Fix:** make the four types `internal`, and name the public types in a Design line on `MultiavatarGenerator`. `HashService` stays public because timewarp-ganda calls it. Delete `GetAllParts` once no test calls it. `InternalsVisibleTo` is needed only while the load tests call the loaders.
- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

Task 034 combines both breaks in the beta API. The loaders moved in 033. The trailing-colour regression still calls ThemeService directly. No test calls GetAllParts.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:25:35Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 4d81c129-b3bd-4fb9-8ad2-703dce1c3cde, max-turns 120, artifacts verdict.json — 2026-12-26T19:27:07Z

## Spec corrections

- Original wording was “`ver` takes it, with each half optional.” The third parameter is now `AvatarPartSelection overrideAvatarPartSelection = default`. TWA0023 requires the type stem on public parameters, including nullable ones. Named callers use `overrideAvatarPartSelection: new(partNumber: 7)` or `overrideAvatarPartSelection: new(themeVariant: ThemeVariant.C)`. The two-argument call stays unchanged.

## Results

HashService now returns a validated AvatarPartSelection that prints the same two digits and theme letter used by ganda. Generate accepts the same type and uses each layer’s hash for omitted values. This beta API change removes AvatarPart and GetAllParts and makes the template, palette and colour helpers internal. The test assembly retains access to check otherwise invisible palette entries.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed at badc6f8. Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- Read from source, not run: `ganda multiavatar --output-hash` interpolates the `GetPartSelection` result, so it needs no source change. The other org callers found, in timewarp-architecture and timewarp-dev-tools-app, pass only the input.
- Files: `review/review-framework.md`, `review/round-1/merged.md`.

### How to validate

- Smoke with `./bin/dev build`. Passed with zero warnings and zero errors.
- `./bin/dev test tests/timewarp-multiavatar-tests/hash-service.get-part-selection.cs tests/timewarp-multiavatar-tests/multiavatar-generator.generate.cs` rejected individual files. Both compile in the Jaribu project without standalone guards. Ran the corresponding classes sequentially. CI runs the project.
- `hash-service.get-part-selection.cs` via `./bin/dev test --filter-class HashService_GetPartSelection_Given_` passed 9 tests. Expect 83 to print 07C and invalid numbers and variants to throw at construction.
- `multiavatar-generator.generate.cs` via `./bin/dev test --filter-class MultiavatarGenerator_Generate_Given_` passed 14 tests. Expect byte-identical upstream SVGs, all 48 override hashes and independent part and theme overrides.
- `ganda repo audit --fix` passed 47 checks with zero failures. Two unrelated advisories remain. The package project URL returned 404 and the `_Imports.cs` pattern in `.editorconfig` matches no file.

## Review

- Round 1: Done
