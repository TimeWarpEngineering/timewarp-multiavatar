## Goal (implementer restatement)

- Test all 288 part and colour combinations against upstream
- **RR-library-02:** Golden tests cover 54 of 288 part and colour combinations.
- Extend `generate-references.cjs` to produce the 48 `ver` avatars: each part `00` to `15` with each theme A, B, C.
- Compare all 48 in one looped test. A checked-in list of 48 SHA-256 values is enough.
- Keep the eight hashed inputs. The two load tests can then go.
- **Done when:** changing any one colour or path in `data/` fails a test.
- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Implementation: 01a2b386-c680-7e83-8df3-dcdaf1ee07b5 (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:08:25Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session e873ad21-e959-40c0-b5c7-5b95664208c0, max-turns 120, artifacts verdict.json — 2026-12-26T18:09:59Z

## Review

- Round 1: Done

## Notes

Confirmed the eight hashed inputs, one 11C override and two resource presence tests in the claimed tree. The npm tarball for @multiavatar/multiavatar 1.0.7 matched the documented SHA-1. Regeneration preserved all eight input SVGs and the sans-env SVG. The previous 11C file hashed to the new 11C row.

Compared all 288 palettes to the themes object in upstream multiavatar.js. Fourteen palettes contain 18 values beyond the last placeholder, so a separate assertion checks those values against upstream.

## Results

The generator tests now compare all 48 part and theme overrides with SHA-256 hashes of upstream SVGs, covering all 288 layer and colour combinations. They also check the 18 colours that never appear in rendered output. The eight hashed inputs and sans-env reference remain. The matrix replaces the single 11C fixture and both resource presence tests.

### Review disposition

- Round 1, effort 2, roster `general`: 0 bugs, 0 suggestions, 0 nits. Disposition: `clean`.
- The reviewer regenerated the references from the 1.0.7 npm tarball into a temp folder. All ten files matched the checked-in copies.
- A simulated change to each theme colour altered the rendered layer, except for the 18 trailing colours that `UnrenderedColours_Should_Equal_Upstream_Themes` checks.
- Files: `review/review-framework.md` and `review/round-1/`.

### How to validate

- `./bin/dev build` passed with zero warnings and errors after fixing CA1849 and TWA0053.
- Smoke — `tests/timewarp-multiavatar-tests/bin/Release/net11.0/timewarp-multiavatar-tests --filter-class MultiavatarGenerator_Generate_Given_` passed all 13 cases in `tests/timewarp-multiavatar-tests/multiavatar-generator.generate.cs`. The file has no standalone Jaribu guard and the dev test command has no files parameter. CI runs the full suite.
- Expect — each override from 00A through 15C matches its labeled reference. A changed path or rendered colour fails the corresponding hash comparison. A changed trailing colour fails the direct palette check.
- `ganda repo audit --fix` passed 47 checks with zero failures. Two advisories remain for the package project URL (HTTP 404) and the unmatched `[_Imports.cs]` pattern in `.editorconfig`.
