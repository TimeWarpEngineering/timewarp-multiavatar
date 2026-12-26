# Architecture: observed and intended

## Observed

```mermaid
graph TD
  Tests[timewarp-multiavatar-tests] -->|E1| Lib[TimeWarp.Multiavatar]
  Tests -->|E2| Jaribu[TimeWarp.Jaribu.TestingPlatform]
  Lib -->|E3| Terminal[TimeWarp.Terminal]
  Dev[dev CLI runfile] -->|E4| Nuru[TimeWarp.Nuru]
  Dev -->|E5| DevCli[TimeWarp.Nuru.DevCli]
  Dev -->|E6| Amuru[TimeWarp.Amuru]
  Dev -->|E7| Tools[TimeWarp.Amuru.Tools]
  Dev -->|E8| Terminal
  All[every project] -.->|E9, build only| Gen[TimeWarp.SourceGenerators]
  All -.->|E10, build only| Tasks[TimeWarp.Build.Tasks]
```

| Edge | Source |
|------|--------|
| E1 | `tests/timewarp-multiavatar-tests/timewarp-multiavatar-tests.csproj:16` |
| E2 | `tests/timewarp-multiavatar-tests/timewarp-multiavatar-tests.csproj:10` |
| E3 | `source/timewarp-multiavatar/timewarp-multiavatar.csproj:21` |
| E4 | `tools/dev-cli/Directory.Build.props:30` |
| E5 | `tools/dev-cli/Directory.Build.props:31` |
| E6 | `tools/dev-cli/Directory.Build.props:32` |
| E7 | `tools/dev-cli/Directory.Build.props:34` |
| E8 | `tools/dev-cli/Directory.Build.props:35` |
| E9, E10 | `Directory.Build.props:38`, both `PrivateAssets="all"` |

The library and the dev CLI have no edge between them.

**Types used without a direct reference.** Neither is a public API leak, because neither project
is packed:

- The tests use `TimeWarp.Terminal` (`quiet-terminal.cs:15`). It arrives through E1 and E3.
- The dev CLI uses `TimeWarp.Mediator` (`tools/dev-cli/global-usings.cs:22`). It arrives through E4;
  the `TimeWarp.Nuru` 4.0.0-beta.28 nuspec lists it.

**What E3 carries.** Four `WriteErrorLine` calls are the library's only use of `TimeWarp.Terminal`:
`multiavatar-generator.cs:35`, `multiavatar-generator.cs:62`,
`services/color-replacement-service.cs:28`, and `services/theme-service.cs:80`. Package consumers
get `TimeWarp.Terminal` and its dependencies `TimeWarp.Builder` and `TimeWarp.Flexbox` (its nuspec).

## Structural results

- Cycles: none.
- Transitive leaks: none. No public signature in `TimeWarp.Multiavatar` exposes a type from another
  package.
- Forbidden edges: none. No intent source states a forbidden direction.

## Intended constraints

| # | Constraint | Intent source | Machine check |
|---|------------|---------------|---------------|
| C1 | No `System.Console`; use `TimeWarp.Terminal` | `BannedSymbols.txt:2` | Existing: `BannedApiAnalyzers` with warnings as errors; audit `banned-symbols` |
| C2 | No `ProcessStartInfo`; use `TimeWarp.Amuru` | `BannedSymbols.txt:3` | Existing: same |
| C3 | Output equals upstream Multiavatar byte for byte | Design region in `multiavatar-generator.generate.cs`, and its tests | Existing: tests, for the checked-in inputs |
| C4 | Every type, part, and variant resolves | Design region in `embedded-resources.load.cs`, and its tests | Existing: tests |
| C5 | JSON loading stays friendly to trimming and AOT | Design region in `json-serializer-context.cs` | None. The library sets no `IsAotCompatible` |
| C6 | An unknown theme gives no colours; a known theme missing a part throws | Design region in `theme-service.cs` | None. No test covers either case |
| C7 | A release never restores, builds, or packs; it promotes the tested artifact | Design region in `workflow-command.cs` | Partial: runtime gates in the release code; no test |
| C8 | All packages ship at the version in `source/Directory.Build.props` | Release gate, `workflow-command.release.cs:158-165` | Existing: runtime gate at release time |
| C9 | Pull requests that touch `readme.md` or `assets/logo.png` must build | `.tools/timewarp/dev-cli/dev.jsonc:9-12` | Existing: `PullRequestBuildClassifier` |
| C10 | Analyzer suppressions only go down | `.tools/timewarp/ganda/audit/suppression-baseline.json` | Existing: audit `analyzer-suppressions` |

No dependency-direction check exists here, and `ganda repo audit --list-checks` lists none.

## Evidence gaps

| Question | Sources checked | Where a rule would live |
|----------|-----------------|-------------------------|
| May the library depend on `TimeWarp.Terminal`, and should it write traces on every call? | C1 says what to use in place of `Console`, not whether to write. `ganda why` leads to task 006, which restored the traces after an analyzer fix dropped them. The generator's Design region mentions logging for debugging | Design region in `multiavatar-generator.cs`, plus a package-boundary test |
| Which types are meant to be public API? | Purpose regions call only `MultiavatarGenerator` the public entry point; the services give no reason for being public | Design region per type, or `internal` |
| Must consumers be on `net11.0`? | Task 006 says the move followed `TimeWarp.Terminal` shipping only `net11.0`. No rule states it as a goal | Design note beside `TargetFramework` |

## Documentation compared last

No document draws an architecture diagram. Two drift leads for the owning boundary to verify:

- `documentation/developer/guides/releasing.md:18` and `:25-28` describe the version bump as its own pull
  request. Open task 022 already covers this (`dev-cli`).
- `readme.md:28-43` describes a command line tool and a standalone executable. This repository builds
  neither. timewarp-ganda has a `multiavatar` command; the tool package and command names in the
  readme were not checked (`build-ci`).

Status: complete
