# Test all 288 part and colour combinations against upstream

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-library-02:** Golden tests cover 54 of 288 part and colour combinations.

## What to do

- Extend `generate-references.cjs` to produce the 48 `ver` avatars: each part `00` to `15` with each theme A, B, C.
- Compare all 48 in one looped test. A checked-in list of 48 SHA-256 values is enough.
- Keep the eight hashed inputs. The two load tests can then go.
- **Done when:** changing any one colour or path in `data/` fails a test.

## Findings

### RR-library-02

- **Where:** `tests/timewarp-multiavatar-tests/multiavatar-generator.generate.cs:21-27`,
  `tests/timewarp-multiavatar-tests/embedded-resources.load.cs:30`,
  `tests/timewarp-multiavatar-tests/embedded-resources.load.cs:48`,
  `tests/timewarp-multiavatar-tests/references/generate-references.cjs:14-30`
- **Fix:** have `generate-references.cjs` also produce the 48 `ver` avatars (each part `00` to `15` with each theme A,
  B, C), and compare all of them in one looped test. A checked-in list of 48 SHA-256 values is enough. Keep the eight
  hashed inputs. The two load tests then become redundant.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T4 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
