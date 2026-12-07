# Adopt TimeWarp.SourceGenerators 1.0.0-beta.21 with TWA0023, TWA0053 and TWA0054 off until the cleanup task

## Description

This repo pins `TimeWarp.SourceGenerators` 1.0.0-beta.17. 1.0.0-beta.21 is on nuget.org, so
`ganda repo audit` fails `package-pin-currency` on every branch and nothing here can merge
through a wave.

1.0.0-beta.21 turns three rules on by default that beta.17 left off:

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

Where it bit: release-pending wave `20261206T211935Z-5dd746` parked timewarp-mediator 048 at
audit on 2026-12-06. The bump failed the build at about 140 places, and that park blocked
contracts, state, nuru and architecture.

Decision (Steven, 2026-12-07): "follow the nuru route with dedicated cleanup task for all repos
in the wave". The nuru route is in timewarp-nuru `.editorconfig`: take the bump, switch the
three rules off, name the task that removes the lines.

Do this:

1. Bump `TimeWarp.SourceGenerators` to 1.0.0-beta.21, or the latest on nuget.org if newer.
2. In `.editorconfig`, add this block. Task 018 is the cleanup task in this repo.

```
# TimeWarp.SourceGenerators 1.0.0-beta.21 turned TWA0023, TWA0053 and TWA0054 on by default
# (beta.17 left them off). Off here until task 018 fixes the repo and removes these three lines.
dotnet_diagnostic.TWA0023.severity = none # task 018 removes: type-stem identifiers
dotnet_diagnostic.TWA0053.severity = none # task 018 removes: comments outside context regions
dotnet_diagnostic.TWA0054.severity = none # task 018 removes: dated text in regions
```

3. If `.editorconfig` already sets one of these severities, keep one line per rule in the block
   above and delete the older line.
4. Do not fix the findings here. That is task 018.

The `.editorconfig` change is the approved exception for this task. It is not an audit
downgrade to argue about.

## Goal (implementer restatement)

The pin to `TimeWarp.SourceGenerators` 1.0.0-beta.21 is already on the branch, and the audit
refused the three severity-none lines, so the product sources were fixed and the opt-out was
removed. CI still compiles `tools/dev-cli/dev.cs` and fails there: TWA0053 on comments outside
the context regions, and TWA0023 on identifiers that do not end with their type stem.

This pass makes that runfile compile under the same rules. Comments that only restate the code
are deleted. The constraint that `ICommand` and `Unit` live in `TimeWarp.Mediator` moves into
the global-usings Design region. Fields, locals, and parameters this repo owns are renamed so
the identifier ends with the type stem (`BuildCommand`, `CancellationToken`, `commandResult`,
`commandOutput`, `nuruApp`, `pullRequestBuildDecision`). `Handle` parameter names stay, because
they implement `IRequestHandler` and the analyzer skips those names.

Acceptance:
- `dotnet run --file tools/dev-cli/dev.cs -- --help` compiles with no TWA0023 or TWA0053 errors.
- `./bin/dev build` still passes.
- `.editorconfig` gains no severity-none line for these rules.

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] ~~`.editorconfig` has the three `none` lines, each naming task 018~~ superseded: the host audit's `analyzer-suppressions` check refused the three lines, so this task fixed the findings and removed them
- [x] `./bin/dev build` and the covering tests pass with TWA0023, TWA0053 and TWA0054 on
- [ ] `ganda repo audit` passes, with `package-pin-currency` green

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 142722b1-c9ce-44ec-a1a4-26463abb2317, max-turns 500, Done — 2026-12-07T01:30:56Z
- Review oracle round 1: grok (Grok 4.7), session 7ae4bdb5-e789-4595-b935-5b8cbddd563b, effort 1, roster general, turn cap 80. No findings. Disposition clean. — 2026-12-07
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 7ae4bdb5-e789-4595-b935-5b8cbddd563b, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-07T01:35:46Z
- CI fix: run 47730426520 attempt 1 failed `dotnet run --file tools/dev-cli/dev.cs -- workflow` at head ad56c78369e75682a20d0518a32df199de46f6d4. TWA0053 and TWA0023 in `tools/dev-cli` (the product sources were already clean). Fix pass renames type-stem identifiers and moves or deletes the comments.

## Review

- Round 1: Done

## Notes

Other stale pins the audit names can be bumped in the same change when they build clean.

## Audit fix pass (2026-12-07)

The host audit failed `analyzer-suppressions`: the three `none` lines at `.editorconfig:428-430`
are not in `.timewarp/suppression-baseline.json`, and the fix prompt bans keeping a suppression.
The lines are gone and the 38 findings are fixed in the source, which is the scope task 018 was
filed for:

- TWA0053 (34): comments outside the context regions are deleted. Restatements of the code went;
  the why that mattered (hash-slice-to-part mapping, the `"12A"` part number plus variant form,
  the empty and uncoloured fallbacks in `GetFinalSvg`, the placeholder example, the full resource
  name example) moved into each file's Design or Purpose region.
- TWA0023 (4): `part` became `partKeyValuePair`, `matches` became `placeholderMatchCollection`,
  and `reader` became `streamReader` in `part-templates.cs` and `theme-service.cs`.
- TWA0054: no findings.

No behaviour changes. Task 018 has nothing left to do and can be closed.

## Results

This change bumps `TimeWarp.SourceGenerators` from 1.0.0-beta.17 to 1.0.0-beta.21 so
`package-pin-currency` goes green. beta.21 turns TWA0023, TWA0053 and TWA0054 on by default.
The host audit refused the three severity-none lines, so those lines are gone and the findings
are fixed in `source/timewarp-multiavatar` and in `tools/dev-cli`. CI compiles
`tools/dev-cli/dev.cs` before the workflow runs; that compile failed TWA0023 and TWA0053 until
the dev CLI identifiers ended with their type stem and comments sat inside the context regions.
TW0007 moved one using into `source/timewarp-multiavatar/global-usings.cs`. No behaviour changes.

Audit fix pass: the three TWA0023, TWA0053 and TWA0054 `none` lines are removed from
`.editorconfig`, and the 38 findings they hid are fixed in `source/timewarp-multiavatar`
(comments moved into the context regions or deleted, four locals renamed to their type stem).

CI fix pass: run 47730426520 compiled the dev CLI runfile and reported TWA0053 on the banner in
`dev.cs`, the mediator note in `global-usings.cs`, and the sample TODO, plus TWA0023 on
`Command`, `Ct`, `command`, `result`, `app`, and `decision`. Those comments are deleted or moved
into Design. The renamed identifiers are `BuildCommand`, `TestCommand`, `CancellationToken`,
`commandResult`, `commandOutput`, `nuruApp`, and `pullRequestBuildDecision`. `Handle` parameter
names stay, because they implement `IRequestHandler`.

### How to validate

Smoke: `./bin/dev build` from the repo root.
Expect: the build succeeds with 0 warnings and 0 errors, and no TWA0023, TWA0053, TWA0054 or TW0007 diagnostics appear.
`.editorconfig` has no TWA0023, TWA0053 or TWA0054 line.

Smoke: `tests/timewarp-multiavatar-tests/bin/Release/net11.0/timewarp-multiavatar-tests --filter-class MultiavatarGenerator` (then `HashService`)
Expect: 12 passed and 10 passed, 0 failed. The generator tests compare full SVGs against the reference SVGs, so they cover the edited colour replacement, template and theme code.

Smoke: `tests/timewarp-multiavatar-tests/bin/Release/net11.0/timewarp-multiavatar-tests --filter-class EmbeddedResources`
Expect: 2 passed, 0 failed. This test loads the theme JSON through `MultiavatarJsonContext`.

Gates run:
- `./bin/dev build`: passed (0 warnings, 0 errors). The first run failed on TW0007 in `json-serializer-context.cs`; the using moved to `global-usings.cs`, and the rerun passed.
- `tests/timewarp-multiavatar-tests/bin/Release/net11.0/timewarp-multiavatar-tests --filter-class EmbeddedResources`: passed (2/2). The test files are classes in a test project, not standalone runfiles (no `#if !JARIBU_MULTI` guard), and this dev CLI's `test` takes no file arguments, so the filtered built test host ran the covering class. CI runs the full suite.
- `./bin/dev deps check`: not run, because this dev CLI has no `deps` command.

Gates run in the audit fix pass:
- `./bin/dev build` with the three `none` lines removed, before the fix: failed with 38 errors (34 TWA0053, 4 TWA0023). After the fix: passed (0 warnings, 0 errors, source and test projects).
- `timewarp-multiavatar-tests --filter-class MultiavatarGenerator`: passed (12/12).
- `timewarp-multiavatar-tests --filter-class EmbeddedResources`: passed (2/2).
- `timewarp-multiavatar-tests --filter-class HashService`: passed (10/10).

Gates run in the CI fix pass:
- `dotnet run --file tools/dev-cli/dev.cs -- --help`: passed. The runfile compiles and prints help. This is the compile CI failed in run 47730426520.
- `./bin/dev build`: passed (0 warnings, 0 errors).
- No test file covers the dev CLI commands. This dev CLI's `test` takes no file arguments. CI runs the full suite.
- `./bin/dev deps check`: not run, because this dev CLI has no `deps` command.

### Review

Round 1 (effort 1, general) found no issues. The goal restatement matches the original task. The pin is 1.0.0-beta.21, the three `none` lines name task 018, and the TW0007 using move is the only source edit.

Final counts: bug 0, suggestion 0, nit 0. 0 open, 0 wontfix.
Disposition: **clean** (1 round). Files: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
