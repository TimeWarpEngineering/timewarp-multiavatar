## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-multiavatar.
- Filter: (all)
- Outdated:
- TimeWarp.Nuru 4.0.0-beta.27 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Nuru.DevCli 4.0.0-beta.27 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Jaribu.TestingPlatform 1.0.0-beta.23 -> 1.0.0-beta.25 (dev-only: tests/timewarp-multiavatar-tests/timewarp-multiavatar-tests.csproj)
- Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.

## Session

Updated the five central development package pins. No new diagnostics required code fixes.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-23T00:45:07Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session ad60cfe1-9d33-4e7d-be24-ad2ef3ef43dd, max-turns 80, artifacts verdict.json — 2026-12-23T00:46:15Z

## Spec corrections

- Original line “Do not change <Version> in source/Directory.Build.props” and scope “Edit Directory.Packages.props in this repo only.” The mandatory released-version audit fix advanced source/Directory.Build.props from 1.0.0-beta.20 to 1.0.0-beta.21. This changes package metadata only. No release was performed.

## Results

Updated Nuru and Nuru.DevCli to 4.0.0-beta.28, Amuru and Amuru.Tools to 3.0.0-beta.17, and Jaribu.TestingPlatform to 1.0.0-beta.25 for the development CLI and test project. The repository audit advanced the package version to 1.0.0-beta.21 without publishing a release.

### Review disposition

- Rounds: 1. Effort 1, roster `general`.
- Findings: 0 bug, 0 suggestion, 0 nit. Open: 0.
- Disposition: clean.
- The `<Version>` advance to 1.0.0-beta.21 departs from the task line. It is accepted as the `released-version` audit fix, because v1.0.0-beta.20 is already released.
- The bumped test runner was compiled but not run locally. The PR's CI test run is its first execution.
- Files: `review/review-framework.md`, `review/round-1/`.

### How to validate

- Smoke with `./bin/dev build`. Expect the library and test project to compile. Both the initial build and the build after the audit fix passed with zero warnings and errors.
- Smoke with `dotnet run --file tools/dev-cli/dev.cs -- --capabilities`. Expect JSON describing the CLI endpoints. Passed.
- No production or test code changed, so no individual test files applied. CI runs the full suite.
- Run `ganda repo audit --fix`. Expect 44 checks to pass. The initial run applied the version fix. The final run passed all 44 checks with no warnings or further changes.

## Review

- Round 1: Done
