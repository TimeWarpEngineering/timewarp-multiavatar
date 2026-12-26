## Session

- Implementation: ganda session 4101761 (2026-12-27).
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:16:02Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 2fe3c2c3-2b83-4897-8479-ca75cc8e5a89, max-turns 80, artifacts verdict.json — 2026-12-26T19:17:07Z

## Goal (implementer restatement)

- Replace the two data loaders with one, and record the data's source.
- RR-library-05: Template loader: main lookup never matches, fallback does the work. The loader is duplicated.
- RR-data-02: Evidence gap: no record of the data's source. One template placeholder differs from upstream, with no visible effect.
- Keep the 32 data files. Use one internal loader with the prefixes `svg_templates` and `themes`.
- It throws when a stream or a parse result is null.
- Delete the hyphen lookup and keep the underscore fallback. Correct the example in Design line 6.
- Add a Design line saying the data was checked against upstream `@multiavatar/multiavatar` 1.0.7 and differs only in five placeholders in `15-meta.json`.
- The original source is unknown. Do not write a script to regenerate the data.
- Check that each place still looks as described before changing it.
- The task 031 test passes unchanged.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done

## Notes

Confirmed both loaders still skipped null streams and results. The template loader tried the hyphenated path first. The assembly embeds the directory as `svg_templates`. Task 028's data comparison identifies the five `#111;` placeholders on line 7 of `15-meta.json`. The reference script generates SVGs and hashes and gives no import history for the data.

## Results

PartTemplates and ThemeService now share one internal loader that reads the embedded JSON directly using source-generated metadata. It reports missing resources, unavailable streams and null JSON results. The Design notes record the comparison with @multiavatar/multiavatar 1.0.7 and explain why the five placeholder differences disappear during rendering. All 32 data files and the task 031 tests are unchanged.

### Review disposition

- Rounds: 1. Effort 1, roster `general` (reviewer claude-opus-5-6).
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- The restatement matches the task. No misread.
- Files: `review/review-framework.md`, `review/round-1/`.

### How to validate

- Build — `./bin/dev build` passed with zero warnings and errors after correcting the metadata import, parameter name and ordinal comparison.
- Smoke — `./bin/dev test --filter-class MultiavatarGenerator_Generate_Given_` passed all 13 tests in `tests/timewarp-multiavatar-tests/multiavatar-generator.generate.cs`. It has no `#if !JARIBU_MULTI` guard. The project runner requires class selection for individual files. CI runs the full suite.
- Expect — All 48 overrides match the upstream SVG hashes, the eight hashed inputs retain their reference output and the unused palette colours still match.
- Audit — `ganda repo audit --fix` passed 47 checks with zero failures. Warnings remain for the package project URL (HTTP 404) and one unmatched path.
