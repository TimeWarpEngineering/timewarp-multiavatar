# Work — 026 Refresh outdated NuGet packages

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-multiavatar (filter TimeWarp*).
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only).
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only).
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (library).
- Bump the dev-only pins in this same task, so one release carries them.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix the rest (never name TWA0053 to the fixer).
- Edit Directory.Packages.props in this repo only.
- Set <Version> in source/Directory.Build.props from 1.0.0-beta.19 to 1.0.0-beta.20 (suffix -beta.N).

## Results

Bumps the TimeWarp package pins in `Directory.Packages.props` and the package version to 1.0.0-beta.20. TimeWarp.SourceGenerators goes to 1.0.0-beta.23 and TimeWarp.Build.Tasks to 2.0.1-beta.4 (both dev-only). `ganda repo audit --fix` then moved TimeWarp.Terminal to 2.0.0-beta.10 (past the task's beta.9) and TimeWarp.Nuru / TimeWarp.Nuru.DevCli to 4.0.0-beta.27; those pins are committed as audit policy. The new analyzer package reports TWA0023 (identifier must end with its type stem) at three dev-cli sites. `ganda repo fix TWA0023 --dry-run` found no shipped code fix, so the three were renamed by hand: `options` → `nuruTelemetryOptions` and `services` → `serviceCollection` in `tools/dev-cli/dev.cs`, and `encounter` → `expiredArtifactEncounter` in `tools/dev-cli/endpoints/workflow-command.release.cs`. The library build reported no new diagnostics.

### How to validate

Smoke: `./bin/dev build` on the branch head, then `ganda repo audit`.
Expect: the build succeeds with 0 warnings and 0 errors and produces `artifacts/packages/TimeWarp.Multiavatar.1.0.0-beta.20.nupkg`. The audit passes with 45 passed and 0 failed. `dotnet run --file tools/dev-cli/dev.cs -- self-install` compiles the dev CLI with no TWA0023 errors.

Gates run:
- `./bin/dev build` after the bump (a91ab73): succeeded, 0 warnings, 0 errors. TimeWarp.SourceGenerators beta.23 confirmed in project.assets.json, and the compile was fresh.
- `ganda repo audit --fix` (1st run): failed `verify-build`. The dev-cli self-install hit TWA0023 ×3. `--fix` also moved the Nuru, Nuru.DevCli and Terminal pins.
- `ganda repo fix TWA0023 --dry-run`: no code fix in the analyzer packages, 3 remain. Hand-fixed.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (tools/dev-cli changed): succeeded.
- `./bin/dev build` on the final tree: succeeded, 0 warnings, 0 errors.
- Test files: none added or edited. `tests/timewarp-multiavatar-tests` is a csproj test project, not standalone runfiles (no `#if !JARIBU_MULTI` guard), and `./bin/dev test` has no `files` parameter, so CI runs it.
- `ganda repo audit --fix` (2nd run, final tree 1b34462): pass, 45 passed, 0 failed, 0 warnings, and no changes.

### Review disposition

Round 1, effort 1, roster general. Reviewer: Grok 4.7, session 01a29a17-fc95-7d12-bdd0-de77247a1854 (2026-12-22). Scope: `b0432787406b456e69043d46851499732c23439b..04030b2b23f8f843977b29407c23687b061a492e`. The goal restatement matches the task. No findings. Counts: bug 0 open / 0 fixed / 0 wontfix, suggestion 0, nit 0. Disposition: clean. No wontfix and no escalation. Gates were not re-run; the recorded build, self-install, and audit cover the change. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/round-1/verdict.json` (host-rendered from this round).

## Spec corrections

- Original: `TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9`. Change: it ends at 2.0.0-beta.10, because `ganda repo audit --fix` pins the latest prerelease (audit fixes are policy). The goal is the same: Terminal is refreshed.
- Not in the task list: TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.27. `ganda repo audit --fix` made this change, in the same file and under the same TimeWarp* filter.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b5b9c4d7-6eb1-4fc9-a69e-b63e061965a3, max-turns 500, Done — 2026-12-21T19:32:48Z
- Review oracle: grok session 01a29a17-fc95-7d12-bdd0-de77247a1854 (2026-12-22), effort 1, roster general, round 1, disposition clean
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a29a17-fc95-7d12-bdd0-de77247a1854, max-turns 80, artifacts verdict.json — 2026-12-21T19:36:54Z

## Review

- Round 1: Done
