# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-multiavatar

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-multiavatar.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Nuru 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Build.Tasks 2.0.1-beta.1 -> 2.0.1-beta.2 (dev-only: PrivateAssets=all on Directory.Build.props)
  TimeWarp.Amuru 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.2 -> 2.0.0-beta.3 (library: source/timewarp-multiavatar/timewarp-multiavatar.csproj has no PrivateAssets=all; a dev-only reference does not relax this pin)
  TimeWarp.Nuru.DevCli 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
Bump the dev-only pins in this same task, so one release carries them.
Edit Directory.Packages.props in this repo only.

Version: set <Version> in source/Directory.Build.props from 1.0.0-beta.15 to 1.0.0-beta.16 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Goal (implementer restatement)

Move the TimeWarp package pins in this repo's `Directory.Packages.props` up to the versions the wave listed, and set the library package version to `1.0.0-beta.16` so the wave can release it after merge.

Acceptance criteria:
- `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` are `4.0.0-beta.18`.
- `TimeWarp.Build.Tasks` is `2.0.1-beta.2`.
- `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` are `3.0.0-beta.11`.
- `TimeWarp.Terminal` is `2.0.0-beta.3` (it ships with the library).
- `<Version>` in `source/Directory.Build.props` is `1.0.0-beta.16` (suffix `-beta.N`).
- Pin edits stay in this repository. A later `package-pin-currency` failure on another TimeWarp pin in this repo is in scope for the same change.
- `./bin/dev build` succeeds and `ganda repo audit` passes.

## Session

- Minted by ganda task wave run 20261128T223459Z-6b848e
- `ganda repo audit --fix` wrote `.vscode/settings.json` and `.vscode/tasks.json` for `vscode-window-icon`. `.vscode/` stays gitignored: tracking `settings.json` fails `vscode-settings-gitignore`. A clean checkout still reports that warning and exits 0.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-29T00:03:37Z
- Review oracle: general reviewer (claude, model claude-opus-5-5), effort 1, max-turns 80, session not reported, round 1, disposition clean — 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 2d18baff-1fa5-4dff-bdf1-574b04238760, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-29T00:04:42Z

## Results

- `Directory.Packages.props`: TimeWarp.Nuru 4.0.0-beta.18, TimeWarp.Nuru.DevCli 4.0.0-beta.18, TimeWarp.Build.Tasks 2.0.1-beta.2, TimeWarp.Amuru 3.0.0-beta.11, TimeWarp.Amuru.Tools 3.0.0-beta.11, TimeWarp.Terminal 2.0.0-beta.3. SourceGenerators and Jaribu.TestingPlatform were already current. The jammed pin line is one package per line again.
- `source/Directory.Build.props`: `<Version>` 1.0.0-beta.15 -> 1.0.0-beta.16.

### Gates

- `./bin/dev build` — passed, 0 warnings, 0 errors. The solution build compiled the library and the test project against TimeWarp.Terminal 2.0.0-beta.3.
- Test files were not added or edited, and none are standalone runfiles (no `#if !JARIBU_MULTI`). `./bin/dev test` accepts no file argument. CI runs the suite.
- `dotnet run --file tools/dev-cli/dev.cs -- check-version` — passed. Source 1.0.0-beta.16 is one prerelease ahead of NuGet 1.0.0-beta.15. The same run compiled the dev CLI against the new pins.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — passed. CI's pull-request workflow publishes this binary for a build-required diff.
- `ganda repo audit` — passed, exit 0, 43 passed, 0 failed, 0 warnings. The first run exited 0 with the pre-existing `vscode-window-icon` warning; `--fix` wrote the gitignored `.vscode` files, and the audit after restoring the `.vscode/` gitignore passed clean on this worktree.

### Review disposition

- Rounds: 1. Roster: general, effort 1.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: `clean`. No findings were raised.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev build && ./bin/dev check-version && ganda repo audit`

Expect: the build succeeds with 0 warnings and 0 errors, check-version reports source `1.0.0-beta.16` ahead of NuGet `1.0.0-beta.15` and exits 0, and the audit exits 0. `Directory.Packages.props` pins Nuru and Nuru.DevCli at 4.0.0-beta.18, Build.Tasks at 2.0.1-beta.2, Amuru and Amuru.Tools at 3.0.0-beta.11, and Terminal at 2.0.0-beta.3.

## Review

- Round 1: Done
