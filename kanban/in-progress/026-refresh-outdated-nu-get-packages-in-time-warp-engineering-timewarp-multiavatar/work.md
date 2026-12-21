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
