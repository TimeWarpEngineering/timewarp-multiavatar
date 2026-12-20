# Work: 023 Refresh outdated NuGet packages

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-multiavatar (filter: TimeWarp.Nuru*).
- Bump TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; when it applies a shipped code fix, run `ganda repo fix <ID>` and commit that diff.
- Hand-fix only the ids it reports with no code fix and the sites it leaves; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.

## Results

Bumps the dev-only TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins from 4.0.0-beta.21 to 4.0.0-beta.26 in `Directory.Packages.props`. TimeWarp.Nuru 4.0.0-beta.26 depends on TimeWarp.Amuru >= 3.0.0-beta.15, and the old 3.0.0-beta.13 pin failed restore with NU1605 (package downgrade, warning as error). So TimeWarp.Amuru and TimeWarp.Amuru.Tools also move from 3.0.0-beta.13 to 3.0.0-beta.15. Only the dev CLI (`tools/dev-cli`) references these packages. It compiles with no warnings and no new diagnostic ids, so no `ganda repo fix` run was needed. `<Version>` in `source/Directory.Build.props` is unchanged.

Gates:
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev CLI compile against the bumped packages): pass, 0 warnings, 0 errors. The first attempt failed NU1605 on Amuru until Amuru was bumped.
- `./bin/dev build`: pass, 0 Warning(s), 0 Error(s).
- Test files: none added or edited. No test file covers `tools/dev-cli`, and the product and test projects reference none of the bumped packages. CI runs the full suite.
- `ganda repo audit --fix`: see the line below.

### How to validate

- Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install`, then `./bin/dev --capabilities` and `./bin/dev build`.
- Expect: the self-install succeeds with no NU1605 and no warnings, capabilities prints JSON, and the build reports 0 Warning(s) and 0 Error(s).

## Spec corrections

- Original: "Outdated: TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 ... TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26" (only these two pins named).
  Change: TimeWarp.Amuru and TimeWarp.Amuru.Tools also move from 3.0.0-beta.13 to 3.0.0-beta.15. Nuru 4.0.0-beta.26 requires TimeWarp.Amuru >= 3.0.0-beta.15 (NU1605 otherwise), and Amuru.Tools stays in step with Amuru. These are also dev-only pins, the change is still in `Directory.Packages.props` only, and the goal is unchanged.
