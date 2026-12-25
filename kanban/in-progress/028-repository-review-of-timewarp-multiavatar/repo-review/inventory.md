# Inventory

Source checkout at the revision in `scope.md`. Everything here was read from code and manifests.
This file raises no findings; boundary reviewers do that.

## Projects and packages

| Unit | Manifest | Kind | Packable |
|------|----------|------|----------|
| `TimeWarp.Multiavatar` | `source/timewarp-multiavatar/timewarp-multiavatar.csproj` | Library, `net11.0` | Yes, `1.0.0-beta.21` (`source/Directory.Build.props:21`) |
| Test suite | `tests/timewarp-multiavatar-tests/timewarp-multiavatar-tests.csproj` | Jaribu on Microsoft Testing Platform | No (`tests/Directory.Build.props:6`) |
| Dev CLI | `tools/dev-cli/dev.cs` runfile with `tools/dev-cli/Directory.Build.props` | Nuru app, `PublishAot` | No |

- `timewarp-multiavatar.slnx` lists the library and the tests. The dev CLI is not in it, so
  `dotnet build` on the solution does not compile the dev CLI.
- `TargetFramework` is set once, `Directory.Build.props:9`. Versions are central in
  `Directory.Packages.props`. `msbuild/repository.props` defines the path properties.
- `global.json` selects the test runner and pins no SDK.
- No `#:project`, `#:package`, or `InternalsVisibleTo` line exists. There is no `package.json`; the
  only JavaScript is `tests/timewarp-multiavatar-tests/references/generate-references.cjs`.

## Ownership

| Responsibility | Owner |
|----------------|-------|
| Compose the SVG: hash, pick six parts, colour, layer | `multiavatar-generator.cs` |
| SHA-256 to 12 digits, two digits to part and variant | `services/hash-service.cs` |
| Load and serve SVG templates | `services/part-templates.cs` |
| Load and serve theme colours | `services/theme-service.cs` |
| Fill colour placeholders | `services/color-replacement-service.cs` |
| Source-generated JSON metadata | `json-serializer-context.cs` |
| Theme shape; part selection shape | `models/theme.cs`; `models/avatar-part-selection.cs` |
| Build, test, sample stub | `tools/dev-cli/endpoints/{build,test,verify-samples}-command.cs` |
| Pull request pipeline and release promotion | `tools/dev-cli/endpoints/workflow-command*.cs` (three partial files) |
| Shared endpoints and release helpers | `TimeWarp.Nuru.DevCli` 4.0.0-beta.28, compiled in as source from `content/any/endpoints` and `content/any/services` |

## Public surface

**Package `TimeWarp.Multiavatar`.** Public types: `MultiavatarGenerator`, `HashService`,
`PartTemplates`, `ThemeService`, `ColorReplacementService`, `AvatarPart`, `Theme`.
`MultiavatarJsonContext` is internal. Signatures use only base class library types and the
package's own types.

Use of that surface, by text search:

| Member | Used by |
|--------|---------|
| `MultiavatarGenerator.Generate` | timewarp-ganda (`multiavatar-command.cs:52`, `brave-avatar-gen-command.cs:136`, `avatar-service.cs:36`), timewarp-architecture (`get-profile-handler-application.cs:129`, `get-assistant-identity-handler-application.cs:56`), tests |
| `HashService` | timewarp-ganda (`multiavatar-command.cs:34-48`), tests, library |
| `PartTemplates`, `ThemeService` | Tests and library only |
| `ColorReplacementService` | Library only |
| `AvatarPart` | No caller in the library, the tests, or the two consumers |

The search covered `source/` in the two repositories whose manifests reference the package. Org
manifests were searched only in checkouts named `master`, `main`, or `dev` on this machine.
Pins seen: timewarp-ganda 1.0.0-beta.18, timewarp-architecture 1.0.0-beta.20.

**Dev CLI routes declared here:** `build`, `test`, `verify-samples`, `workflow`. More come from
`TimeWarp.Nuru.DevCli`.

**Workflow inputs** (`.github/workflows/workflow.yml`): push to master, pull request, release
published, and dispatch with `mode` = `merge`, `release`, or `probe`.

No HTTP endpoints and no templates that a consumer instantiates.

## Embedded data and generated output

- 16 SVG template files and 16 theme files, embedded by `timewarp-multiavatar.csproj:17`.
- A read-only script parsed all 32. Every template has exactly the six parts, and every theme has
  all six parts in variants A, B, and C. The colour count differs from the placeholder count in
  `05-johnyold` (mouth), `06-asian` (top), `07-punk` (clo), `11-firehair` (top), `12-blond` (head),
  and `13-ateam` (mouth). In each case there are at least as many colours as placeholders.
- Generated code: `System.Text.Json` metadata, two `[GeneratedRegex]` methods, and the Nuru
  generator's dispatch for the dev CLI. None is checked in, and the emitted code was not read.
- Analyzers on every project: .NET analyzers at `latest-all`, `BannedApiAnalyzers`, and
  `TimeWarp.SourceGenerators`, with warnings as errors.

## Tests

| File | Covers |
|------|--------|
| `multiavatar-generator.generate.cs` | Byte-for-byte match with upstream 1.0.7 for eight inputs, `sansEnv`, one `ver` override, empty input, determinism |
| `hash-service.generate-hash.cs`, `hash-service.get-part-selection.cs` | Known upstream values |
| `embedded-resources.load.cs` | Every template part and theme entry resolves |

`quiet-terminal.cs` replaces `Terminal.Instance` for the run. No test covers the dev CLI,
`AvatarPart`, a partial or invalid `ver`, or a null input. No tests were run for this review.

## What CI runs

| Event | Path |
|-------|------|
| Pull request | `dev workflow`: classifier, then self-install, clean, build, test (`workflow.yml:70-72`) |
| Push to master | `dotnet restore`, `build`, `test` with coverage, upload `Packages-*` (`workflow.yml:75-116`). The dev CLI is not compiled |
| Release, or dispatch with `mode=release` | `dev workflow --mode release` promotes the uploaded artifact (`workflow.yml:227-238`) |

Status: complete
