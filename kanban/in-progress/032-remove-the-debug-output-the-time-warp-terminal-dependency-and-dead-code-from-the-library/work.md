## Goal (implementer restatement)

Remove the debug output, the `TimeWarp.Terminal` dependency, and dead code from the library
- **RR-library-01:** Every `Generate` call writes debug traces to stderr; they are the only use of `TimeWarp.Terminal`.
- **RR-library-08:** Small dead code and a stale Design sentence.
- Delete the four `WriteErrorLine` calls (`multiavatar-generator.cs:35` and `:62`, `services/color-replacement-service.cs:28`, `services/theme-service.cs:80`) and the two locals that only the first one uses.
- Delete the package reference (`timewarp-multiavatar.csproj:21`) and `quiet-terminal.cs` in the tests. Keep the version in `Directory.Packages.props`, because the dev CLI uses it.
- Delete the dead code in RR-library-08: `multiavatar-generator.cs:41` and `:95-98`, `global-usings.cs:12`, and `json-serializer-context.cs:14`. A build shows whether line 13 can go too.
- Correct Design lines 7 and 8 of the generator, and the Purpose line in `global-usings.cs`. Add a Design line that the library does no I/O.
- **New:** consumers should still compile. The four timewarp-ganda projects that use this package reference `TimeWarp.Terminal` themselves, and a text search found no use of it in the code of timewarp-architecture's web app.
- **Done when:** the nuspec lists no dependencies, and `Generate` writes nothing to stderr.
- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

2026-12-27. Verified the references against the claim. With an empty palette the replacement loop runs zero times and returns the original template.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:17:40Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 08415b97-a7c9-4c71-ac19-a5617cfbdc19, max-turns 80, artifacts verdict.json — 2026-12-26T18:19:07Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:08:07Z

## Results

Avatar generation no longer writes debug traces to stderr. Removing those traces eliminates the library's only package dependency and the test helper that hid the output. The dev CLI retains its central terminal version. The generator now relies on the existing empty-palette behaviour, and the design notes distinguish missing themes from missing parts.

### How to validate

- `./bin/dev build` passed with zero warnings and errors, including the test project and the simplified JSON context.
- `tests/timewarp-multiavatar-tests/multiavatar-generator.generate.cs` has no `#if !JARIBU_MULTI` guard. CI runs this project test file.
- Smoke — inspect the Release package with `unzip -p artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.21.nupkg '*.nuspec'`. Expect no dependency entries. Verified the net11.0 group was empty.
- Smoke — use `dotnet run --project` with a local consumer referencing only the newly built package and a fresh package cache. Generate "Binx Bond" with sansEnv false and true and capture stderr. Expect both SVGs to match the corresponding binx-bond fixtures exactly and stderr to be empty. Both matched with zero bytes on stderr after isolating the temporary project from repository build props. External repositories were not built.
- `ganda repo audit --fix` passed with 47 checks, zero failures and two advisories. The package project URL returned HTTP 404 and the `_Imports.cs` pattern in `.editorconfig` matched no files.

### Review disposition

- Round 1, effort 1, roster `general` (reviewer-claude), reviewed 9d47280086f951d15f343774b178650efc983c58.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- The restatement matches the task; no misread.
- The generator tests were not run locally, as the walk rules require. CI on the pull request runs them.
- Files: `review/review-framework.md`, `review/round-1/merged.md`.

## Review

- Round 1: Done
