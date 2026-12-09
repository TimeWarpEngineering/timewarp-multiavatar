# Remove the TWA0023, TWA0053, TWA0054 opt-out and fix the repo under TimeWarp.SourceGenerators 1.0.0-beta.21

## Description

Task 017 takes `TimeWarp.SourceGenerators` 1.0.0-beta.21 and switches TWA0023, TWA0053 and
TWA0054 off in `.editorconfig` so the repo can merge and release. This task removes those three
lines and fixes what the rules then report.

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

One known conflict to settle here, seen in timewarp-mediator: a shipped project that keeps
CS1591 on needs an XML doc comment on every public member, and TWA0053 reports those comments.
timewarp-architecture and timewarp-terminal silence CS1591 on every project, so XML docs are
not required there. Follow that unless this repo has a reason to keep them, and say which way
it went in `## Results`.

The same cleanup in timewarp-nuru is task 610.

## Depends on

- 017

## Goal (implementer restatement)

Task 017 was going to leave TWA0023, TWA0053 and TWA0054 switched off until this task
removed those three lines and fixed what they report. The host audit refused the
severity-none lines, so task 017 already deleted them and fixed the findings. This task
checks that the opt-out is still gone, that the library, the tests and the dev CLI
runfile still build with the three rules at their default severity, and that the shipped
package's XML-doc policy is an explicit choice.

Acceptance:

- `.editorconfig` has no `dotnet_diagnostic.TWA0023.severity = none`, `TWA0053` or
  `TWA0054` line.
- `./bin/dev build` succeeds with those rules at default severity. CI also compiles
  `tools/dev-cli/dev.cs`, which is not in the solution, so that runfile compiles too.
- The shipped project either keeps CS1591, and then every public XML comment has to
  satisfy TWA0053, or it follows timewarp-architecture and timewarp-terminal and does
  not require XML docs. The choice is written under Results.
- Public names in `TimeWarp.Multiavatar` stay as they are, or each rename is listed
  under Results.

## Checklist

- [x] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [x] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [x] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [x] No public API name changes in a shipped package, or each one is listed in `## Results`
- [ ] `ganda repo audit` passes (host audit step after this push; not run in this pass)

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Implement pass (2026-12-09): the opt-out and the findings were already gone on this branch. Recorded the CS1591 choice. No product change.
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25b0d-f15a-78c1-b324-f4bde955e7df, max-turns 500, Done — 2026-12-09T13:52:57Z

## Results

No product change: task 017 already removed the three TWA0023, TWA0053 and TWA0054 severity-none lines after the analyzer-suppressions check refused them, and fixed every finding those rules reported.

The shipped package `TimeWarp.Multiavatar` does not generate an XML documentation file. `GenerateDocumentationFile` is unset, the Release output has no `.xml`, and CS1591 does not run. There are no `///` comments for TWA0053 to report, so XML docs stay not required. That is the same outcome as timewarp-architecture and timewarp-terminal. Those repos silence CS1591 because they emit the documentation file for IDE0005. This package has no consumer of `<summary>` text, so the file stays off and no CS1591 suppression was added. No public API names changed. The type-stem renames in the shipped package are locals only: `part` to `partKeyValuePair`, `matches` to `placeholderMatchCollection`, and `reader` to `streamReader`.

### How to validate

Smoke: `./bin/dev build` from the repo root.
Expect: the build succeeds with 0 warnings and 0 errors, and `.editorconfig` has no TWA0023, TWA0053 or TWA0054 severity line.

Smoke: `dotnet run --file tools/dev-cli/dev.cs -- --help`
Expect: the runfile compiles and prints help. CI compiles this file before `workflow`. The solution build does not.

Gates run:
- `./bin/dev build`: passed (0 warnings, 0 errors).
- `dotnet run --file tools/dev-cli/dev.cs -- --help`: passed. The runfile compiles under the same `.editorconfig`.
- No test file was added or edited, and no production file changed in this pass, so no test file was run. The test project is not a standalone Jaribu runfile (no `#if !JARIBU_MULTI` guard), and `./bin/dev test` takes no file arguments. CI runs the full suite.
- `./bin/dev deps check`: not run. This dev CLI has no `deps` command, and no package reference was edited.
