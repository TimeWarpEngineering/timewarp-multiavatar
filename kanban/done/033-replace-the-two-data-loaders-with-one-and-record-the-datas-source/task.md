# Replace the two data loaders with one, and record the data's source

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 031

## Checklist

- [x] **RR-library-05:** Template loader: main lookup never matches, fallback does the work; loader duplicated because each type is split over two files.
- [x] **RR-data-02:** Evidence gap: no record of the data's source; one template placeholder differs from upstream, with no visible effect.

## What to do

- Keep the 32 data files. Use one internal loader with the prefixes `svg_templates` and `themes`. It throws when a
  stream or a parse result is null.
- Delete the hyphen lookup (`services/part-templates.cs:25-30`), **not** the underscore fallback, which is the one that
  works. Correct the example in Design line 6.
- Add a Design line: the data was checked against upstream `@multiavatar/multiavatar` 1.0.7 and differs only in five
  placeholders in `15-meta.json`. It must not say the data came from 1.0.7, because the source is unknown.
- **Challenge:** the final wording of RR-library-05 was checked only by the model that revised it, in a fresh session.
- **Done when:** the task 031 test passes unchanged.

## Findings

### RR-library-05

- **Where:** `services/part-templates.cs:25-40`, Design region `services/part-templates.cs:6`,
  `services/theme-service.cs:20-55`
- **Fix:** keep the 32 files. Use one internal loader, with the prefix `svg_templates` for templates and `themes` for
  themes, that throws when a stream or a parse result is null. Delete the hyphen lookup, not the underscore one, and
  correct the Design example at `services/part-templates.cs:6`.

### RR-data-02

- **Where:** `data/svg-templates/15-meta.json:7`,
  `tests/timewarp-multiavatar-tests/references/generate-references.cjs:1-33`
- **Fix:** add a Design line to the loader saying that the data was checked against upstream
  `@multiavatar/multiavatar` 1.0.7 and differs only in those placeholders. It must not say the data came from 1.0.7,
  because the original source is unknown. Do not write a script to regenerate the data.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T6 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
