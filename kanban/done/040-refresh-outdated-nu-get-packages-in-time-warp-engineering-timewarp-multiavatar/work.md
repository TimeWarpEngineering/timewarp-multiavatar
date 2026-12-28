## Session

- Task 040 implementation by Codex, wave 20261227T201055Z-924303.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-27T20:25:02Z
- Resumed after the 2026-12-28 task amendment authorized the released-version audit fix.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-28T05:45:10Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0005f669-5972-4328-a663-bd8440f1ba51, max-turns 80, artifacts verdict.json — 2026-12-28T05:47:37Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-28T05:50:24Z

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-multiavatar.
- Filter: TimeWarp.*
- Outdated:
- TimeWarp.SourceGenerators 1.0.0-beta.23 -> 1.0.0-beta.24 (dev-only: PrivateAssets=all on Directory.Build.props)
- TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
- Every outdated pin is dev-only.
- Bump them.
- The wave merges this task and does not release this repo.
- Change <Version> in source/Directory.Build.props only as the released-version check of `ganda repo audit --fix` writes it (allowed 2026-12-28: what the audit fixes is the intended baseline).
- After the bump, build.
- Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`.
- When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff.
- Hand-fix only the ids it reports with no code fix and the sites it leaves.
- Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.

## Review

- Round 1: Blocked — open M1
- M1 fixed in both release paths. Amuru beta.19 reports missing executables through command results when validation is disabled.
- Round 2: Done
## Notes

The solution excludes the dev CLI. Compiling its runfile after the pin update exposed CS1061 and CS1503. I applied the task's hand-fix instruction to these two sites and limited dependency pin edits to Directory.Packages.props.

## Results

Updated the four development dependencies and adapted the workflow command to Amuru's typed file target and numeric GitHub run ID. The release gate now checks `NotFound` before the exit code so a missing GitHub CLI produces installation guidance. Site notification uses the returned exit code and remains non-fatal. The released-version audit advanced the package version to 1.0.0-beta.22. No release ran.

Review disposition: clean after 2 rounds (effort 1, roster `general`). M1 (suggestion) is fixed. Final counts: 0 open, 1 fixed, 0 wontfix. Records: `review/review-framework.md` and `review/round-2/merged.md`.

### How to validate

- `ganda repo fix CS1061 --dry-run` and `ganda repo fix CS1503 --dry-run` each proposed zero changes. Fixed both call sites by hand.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` compiled and installed the updated CLI successfully.
- `./bin/dev build` passed with zero warnings and zero errors on the M1 fix pass.
- No test files changed or referenced WorkflowCommand. CI runs the full suite.
- Offline smoke passed. Invoke the compiled `WorkflowCommand.Handler.LocateCiRunAsync` via PowerShell reflection with only `git` on PATH. Expect `GhUnavailable`. Add a stub `gh` that writes `simulated-error` to stderr and exits 1. Expect `GhFailed` with that detail. Both outcomes matched.
- Smoke with `./bin/dev --capabilities` and `./bin/dev workflow --help`. Expect the workflow route and its mode and API key options. Both checks passed without running a release.
- `ganda repo audit --fix` passed 47 checks with zero failures and two advisories (package project URL HTTP 404 and unmatched _Imports.cs pattern).
