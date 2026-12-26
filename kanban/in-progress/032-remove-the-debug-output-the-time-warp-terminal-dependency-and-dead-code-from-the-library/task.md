# Remove the debug output, the `TimeWarp.Terminal` dependency, and dead code from the library

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-library-01:** Every `Generate` call writes debug traces to stderr; they are the only use of `TimeWarp.Terminal`.
- [x] **RR-library-08:** Small dead code and a stale Design sentence.

## What to do

- Delete the four `WriteErrorLine` calls (`multiavatar-generator.cs:35` and `:62`,
  `services/color-replacement-service.cs:28`, `services/theme-service.cs:80`) and the two locals that only the first
  one uses.
- Delete the package reference (`timewarp-multiavatar.csproj:21`) and `quiet-terminal.cs` in the tests. Keep the
  version in `Directory.Packages.props`, because the dev CLI uses it.
- Delete the dead code in RR-library-08: `multiavatar-generator.cs:41` and `:95-98`, `global-usings.cs:12`, and
  `json-serializer-context.cs:14`. A build shows whether line 13 can go too.
- Correct Design lines 7 and 8 of the generator, and the Purpose line in `global-usings.cs`. Add a Design line that the
  library does no I/O.
- **New:** consumers should still compile. The four timewarp-ganda projects that use this package reference
  `TimeWarp.Terminal` themselves, and a text search found no use of it in the code of timewarp-architecture's web app.
- **Done when:** the nuspec lists no dependencies, and `Generate` writes nothing to stderr.

## Findings

### RR-library-01

- **Where:** `multiavatar-generator.cs:35`, `multiavatar-generator.cs:62`,
  `services/color-replacement-service.cs:28`, `services/theme-service.cs:80`, `timewarp-multiavatar.csproj:21`,
  `tests/timewarp-multiavatar-tests/quiet-terminal.cs:12`
- **Fix:** delete the four calls, the `avatarType` locals that feed the first one, the
  `TimeWarp.Terminal` reference, and `quiet-terminal.cs`. Correct Design line 7. `ganda multiavatar
  --output-hash` already prints the same selection on request.

### RR-library-08

- **Where:** `multiavatar-generator.cs:41`, `multiavatar-generator.cs:95-98`, Design region
  `multiavatar-generator.cs:8`, `global-usings.cs:12`, `json-serializer-context.cs:13-14`
- **Fix:** delete them. Correct Design line 8: a missing theme gives an uncoloured template, but a theme that lacks a
  part throws. The Purpose line in `global-usings.cs` also mentions the library's own namespace, so update it.
  Deleting the attribute at `json-serializer-context.cs:13` needs a build to confirm it.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T5 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

## Resume note

2026-12-26

```text
If the pull request has merge conflicts with master: other tasks of the same set merged first. Merge origin/master into this branch, resolve the conflicts so that both sides keep their intent, run the build and the tests, and commit. Do not rebase. If it stopped for another reason, read the reason in work.md and continue from there.
```
