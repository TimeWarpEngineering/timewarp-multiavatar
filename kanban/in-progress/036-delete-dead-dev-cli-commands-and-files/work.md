## Goal (implementer restatement)

- Delete dead dev CLI commands and files.
- **RR-dev-cli-02:** `dev build --clean` cleans Debug and then builds Release.
- **RR-dev-cli-03:** `dev verify-samples` reports success without checking anything; the ganda audit requires the command.
- **RR-dev-cli-07:** Dead `tools/dev-cli/source/Directory.Build.props` and unneeded global usings.
- **RR-build-ci-04:** A walk's prompt file with a CI log is committed at the repository root.
- Delete the `--clean` option and `CleanAsync` from `dev build`. `dev clean` already does the job.
- Delete `tools/dev-cli/source/` and the unneeded lines in `tools/dev-cli/global-usings.cs`.
- Delete `oracle-ci-fix-1-20261207t014134725z.prompt.md`.
- Delete `verify-samples-command.cs` and set `dev-cli-capabilities.require-verify-samples = false` under `[ganda.audit]`, with a reason and the task id.
- **New:** that setting did not exist when the findings were written. timewarp-ganda task 915 added it on 2026-12-23 (commit d213619af), and no ganda release has it yet. If this task runs before one does, print "No samples in this repository" and leave the deletion for later. The other three parts do not wait.
- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Task 036 implementation in the claimed worktree. Verified all four findings against the current files.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:30:38Z

## Notes

The installed Ganda build includes task 915, but the latest published GitHub release (v1.0.0-beta.39, November 29) predates it. Use the fallback until a release includes the audit opt-out. The separate scaffold change belongs in timewarp-ganda (review recommendation T15).

## Results

Removed the mismatched clean step from `dev build`. Use `dev clean` to clear all configurations. The required `verify-samples` command now reports that the repository has no samples. Removed the unused props file, redundant global imports and a stray CI prompt.

### How to validate

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` installed the updated CLI successfully.
- `./bin/dev build` passed in Release with zero warnings and zero errors.
- No test files changed. A search of `tests/` for `BuildCommand` and `VerifySamplesCommand` found no covering files.
- Smoke — Run `./bin/dev build --help`, `./bin/dev clean --help`, `./bin/dev --capabilities` and `./bin/dev verify-samples`.
- Expect — Build exposes only `--quiet` (`-q`), clean remains a standalone command and sample verification prints exactly `No samples in this repository`. All checks passed.
- `ganda repo audit --fix` passed after the GitHub GraphQL limit reset restored the repository visibility lookup. 47 passed, 0 failed. Warnings were a package project URL returning HTTP 404 and one unmatched written path.
