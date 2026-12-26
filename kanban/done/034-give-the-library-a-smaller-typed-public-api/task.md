# Give the library a smaller, typed public API

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 031
- 032
- 033

## Checklist

- [x] **RR-library-03:** Part selection and `ver` are untyped strings; invalid overrides fail inconsistently (constructed).
- [x] **RR-library-04:** Evidence gap: internal helpers are public and hand out the shared caches (constructed).

## What to do

- Add a `readonly record struct` for a part selection: a part number checked to be 0 to 15, and a closed theme enum
  (A, B, C). `GetPartSelection` returns it and `ver` takes it, with each half optional.
- Keep the `"07C"` text in `ToString()`. `ganda multiavatar --output-hash` prints it, and its source then needs no
  change.
- Delete `AvatarPart`, the string slicing, the length check at `multiavatar-generator.cs:86`, and `GetAllParts`.
- Make `PartTemplates`, `ThemeService`, `ColorReplacementService`, and `Theme` internal. `HashService` stays public.
  Name the public types in a Design line on `MultiavatarGenerator`.
- This is a breaking change to a beta package. Both findings break the API, so one task means one break.

## Findings

### RR-library-03

- **Where:** `multiavatar-generator.cs:15`, `multiavatar-generator.cs:43-60`, `multiavatar-generator.cs:86`,
  `services/hash-service.cs:34-53`, `services/theme-service.cs:67-73`, `models/avatar-part-selection.cs:7`
- **Fix:** one `readonly record struct` with a part number checked to be 0 to 15 and a closed
  `ThemeVariant` enum (A, B, C). `GetPartSelection` returns it, `ver` takes it with each half optional as
  upstream allows, and `ToString()` keeps the `"07C"` text that `ganda multiavatar --output-hash` prints.
  Delete `AvatarPart`, the string slicing, the length check at line 86, and the `_ => []` arm.

### RR-library-04

- **Where:** `services/part-templates.cs:80-83`, `services/theme-service.cs:57-60`,
  `services/theme-service.cs:81`, `models/theme.cs:7`, `services/color-replacement-service.cs:11`
- **Fix:** make the four types `internal`, and name the public types in a Design line on `MultiavatarGenerator`.
  `HashService` stays public because timewarp-ganda calls it. Delete `GetAllParts` once no test calls it.
  `InternalsVisibleTo` is needed only while the load tests call the loaders.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T7 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
