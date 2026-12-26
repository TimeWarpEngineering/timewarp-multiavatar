# Correct the readme and the NuGet description

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-library-07:** Documentation drift: NuGet description says 48 billion variations, the code makes 12 billion.
- [x] **RR-build-ci-07:** Documentation drift: readme installs a tool package that does not exist.

## What to do

- Change "48 billion" to "12 billion" in `timewarp-multiavatar.csproj:12`.
- Replace the two sections at `readme.md:28-43` with one line that names `ganda multiavatar`, or delete them.

## Findings

### RR-library-07

- **Where:** `timewarp-multiavatar.csproj:12`
- **Fix:** change "48 billion" to "12 billion".

### RR-build-ci-07

- **Where:** `readme.md:28-43`
- **Fix:** delete both sections, or replace them with one line that names `ganda multiavatar`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.
- Do not change or mention the license.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T3 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
