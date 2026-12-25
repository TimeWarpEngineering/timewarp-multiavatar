# Recommendations

- Session: claude-opus-5-6 / 7e833b2f-8b4e-4ea9-b76e-6128f044a1c0
- Input: the 21 Accept and 7 Revise findings in `disposition.md`. Every one is covered by a task below.
- Method: read-only. No build, test, or audit. Some facts were read again to check that the tasks can be done as
  written. Anything new is marked "New".

This is a proposal. No task has been filed.

There are 16 tasks: 12 in this repository, one in timewarp-nuru, and three in timewarp-ganda. If only a few are done,
do T2 and T9 first. They fix two of the three Violations, and neither waits on another task here. T1, for the third, was
turned down.

## Candidate tasks

| # | Task | Repository | Depends on | Finding |
|---|------|------------|------------|---------|
| T1 | ~~State the correct license in the package~~ Turned down, see [decisions.md](decisions.md) | here | - | RR-build-ci-02 |
| T2 | Repair the CI workflow: failed good runs, needless runs, old SDK, old actions | here | - | RR-build-ci-01, RR-x-01, RR-build-ci-03, RR-build-ci-10 |
| T3 | Correct the readme and the NuGet description | here | - | RR-library-07, RR-build-ci-07 |
| T4 | Test all 288 part and colour combinations against upstream | here | - | RR-library-02 |
| T5 | Remove the debug output, the `TimeWarp.Terminal` dependency, and dead code from the library | here | - | RR-library-01, RR-library-08 |
| T6 | Replace the two data loaders with one, and record the data's source | here | T4 | RR-library-05, RR-data-02 |
| T7 | Give the library a smaller, typed public API | here | T4, T5, T6 | RR-library-03, RR-library-04 |
| T8 | Turn on the hidden compiler and AOT warnings, and remove duplicate build settings | here | T5 | RR-library-06, RR-build-ci-05, RR-dev-cli-05, RR-build-ci-09 |
| T9 | Delete dead dev CLI commands and files | here | A ganda release with ganda task 915, for one of its four parts | RR-dev-cli-02, RR-dev-cli-03, RR-dev-cli-07, RR-build-ci-04 |
| T10 | Run one pipeline for pull requests and pushes, on the shared `test` route | here | T2, T9 | RR-build-ci-08, RR-dev-cli-06 |
| T11 | Correct the releasing guide and two Design sentences (extends open task 022) | here | - | RR-dev-cli-08 |
| T12 | Move the release pipeline into `TimeWarp.Nuru.DevCli`, with tests | timewarp-nuru | - | RR-dev-cli-01, RR-dev-cli-04 |
| T13 | Use the shared release pipeline and delete the local copy | here | T11, a DevCli release with T12 | RR-dev-cli-01, RR-dev-cli-04 |
| T14 | Configure analyzer rules only where the analyzer is installed | timewarp-ganda | - | RR-build-ci-06 |
| T15 | Stop scaffolding the dead props file and the empty `verify-samples` command | timewarp-ganda | - | RR-dev-cli-03, RR-dev-cli-07 |
| T16 | Optional: audit checks for old CI settings and stray prompt files | timewarp-ganda | - | RR-build-ci-03, RR-build-ci-04, RR-build-ci-10 |

T1, T3, and T5 change what package users see. One release can carry all three.

## Details

Library paths are relative to `source/timewarp-multiavatar/`. "The workflow" is `.github/workflows/workflow.yml`.

### T1: license

> Turned down by Steven on 2026-12-25: see [decisions.md](decisions.md).

**Question for the owner, to be stated in the task:** do the upstream license terms allow this package to be published
at all? The Multiavatar License v1.0 says: "It is not allowed to re-package the existing set of avatar designs, or
re-brand it under another product or service name." This is a legal question. The review does not answer it.

The metadata is wrong whatever the answer is, so the fix does not wait for it, unless the answer is to withdraw the
package.

- Pack a license file that holds the upstream license and the terms for the .NET code. Set `PackageLicenseFile` once.
- Delete both `PackageLicenseExpression` lines (`Directory.Build.props:36`, `source/Directory.Build.props:26`). NuGet
  does not accept an expression and a file together.
- **Done when:** the nuspec names the license file and no longer says `Unlicense`.

### T2: CI workflow

- Delete the step that prunes artifacts (lines 118-167), and drop `actions: write` (line 55). The 7-day retention
  stays.
- Add `paths-ignore: ['kanban/**']` under `push` only, and ignore nothing else. Correct the comment at lines 7-9.
- Delete both `dotnet-quality` lines (67 and 193).
- Move `checkout`, `setup-dotnet`, and `upload-artifact` to their current major versions.
- In `documentation/developer/guides/releasing.md`, correct line 35 (artifact pruning) and line 38 (no paths filter).
  Leave lines 45-47.
- **Cost:** a release needs a CI rerun first when the last non-kanban artifact is older than 7 days.
- **Settle first:** whether a rerun can upload the same `Packages-<run_number>` name while the first one still exists.
  Rerunning one old master run shows it.
- **Challenge:** the final wording of RR-x-01 was checked only by the model that revised it, in a fresh session.
- **Done when:** a kanban-only push starts no run, and a product push is green on a released .NET 11 SDK.

### T3: readme and description

- Change "48 billion" to "12 billion" in `timewarp-multiavatar.csproj:12`.
- Replace the two sections at `readme.md:28-43` with one line that names `ganda multiavatar`, or delete them.

### T4: golden test

- Extend `generate-references.cjs` to produce the 48 `ver` avatars: each part `00` to `15` with each theme A, B, C.
- Compare all 48 in one looped test. A checked-in list of 48 SHA-256 values is enough.
- Keep the eight hashed inputs. The two load tests can then go.
- **Done when:** changing any one colour or path in `data/` fails a test.

### T5: debug output and dead code

- Delete the four `WriteErrorLine` calls (`multiavatar-generator.cs:35` and `:62`,
  `services/color-replacement-service.cs:28`, `services/theme-service.cs:80`) and the two locals that only the first
  one uses.
- Delete the package reference (`timewarp-multiavatar.csproj:21`) and `quiet-terminal.cs` in the tests. Keep the
  version in `Directory.Packages.props`, because the dev CLI uses it.
- Delete the dead code in RR-library-08: `multiavatar-generator.cs:41` and `:95-98`, `global-usings.cs:12`, and
  `json-serializer-context.cs:14`. A build shows whether line 13 can go too.
- Correct Design lines 7 and 8 of the generator, and the Purpose line in `global-usings.cs`. Add a Design line that the
  library does no I/O.
- **New:** consumers should still compile. The four timewarp-ganda projects that use this package reference
  `TimeWarp.Terminal` themselves, and a text search found no use of it in the code of timewarp-architecture's web app.
- **Done when:** the nuspec lists no dependencies, and `Generate` writes nothing to stderr.

### T6: one loader

- Keep the 32 data files. Use one internal loader with the prefixes `svg_templates` and `themes`. It throws when a
  stream or a parse result is null.
- Delete the hyphen lookup (`services/part-templates.cs:25-30`), **not** the underscore fallback, which is the one that
  works. Correct the example in Design line 6.
- Add a Design line: the data was checked against upstream `@multiavatar/multiavatar` 1.0.7 and differs only in five
  placeholders in `15-meta.json`. It must not say the data came from 1.0.7, because the source is unknown.
- **Challenge:** the final wording of RR-library-05 was checked only by the model that revised it, in a fresh session.
- **Done when:** the T4 test passes unchanged.

### T7: public API

- Add a `readonly record struct` for a part selection: a part number checked to be 0 to 15, and a closed theme enum
  (A, B, C). `GetPartSelection` returns it and `ver` takes it, with each half optional.
- Keep the `"07C"` text in `ToString()`. `ganda multiavatar --output-hash` prints it, and its source then needs no
  change.
- Delete `AvatarPart`, the string slicing, the length check at `multiavatar-generator.cs:86`, and `GetAllParts`.
- Make `PartTemplates`, `ThemeService`, `ColorReplacementService`, and `Theme` internal. `HashService` stays public.
  Name the public types in a Design line on `MultiavatarGenerator`.
- This is a breaking change to a beta package. Both findings break the API, so one task means one break.

### T8: warnings and build settings

One Release build and one `self-install` answer three open questions: which warnings appear when each setting changes.

- Set `IsAotCompatible` in the library project.
- Delete `WarningLevel` (`Directory.Build.props:19`).
- Empty the `NoWarn` list at `tools/dev-cli/Directory.Build.props:8`. Put back only the ids that still fire, each with a
  reason. Start with `IL2026` and `IL3050`.
- Delete the duplicates in RR-build-ci-09. T1 has already removed the license lines. Move `CA1303` to where it applies;
  T5 comes first because the debug text may be what triggers it in the library.
- **Unknown:** how many warnings appear. If there are many, fix the library first and split off the dev CLI.

### T9: dead dev CLI commands and files

- Delete the `--clean` option and `CleanAsync` from `dev build`. `dev clean` already does the job.
- Delete `tools/dev-cli/source/` and the unneeded lines in `tools/dev-cli/global-usings.cs`.
- Delete `oracle-ci-fix-1-20261207t014134725z.prompt.md`.
- Delete `verify-samples-command.cs` and set `dev-cli-capabilities.require-verify-samples = false` under
  `[ganda.audit]`, with a reason and the task id.
- **New:** that setting did not exist when the findings were written. timewarp-ganda task 915 added it on 2026-12-23
  (commit d213619af), and no ganda release has it yet. If this task runs before one does, print "No samples in this
  repository" and leave the deletion for later. The other three parts do not wait.

### T10: one pipeline

- Let a push run `dev workflow --mode merge`, and delete the restore, build, and test steps (lines 75-91).
- Opt in to DevCli's shared `test` route, with a small `IDevTestRunner` that calls `dotnet test`. Delete the local
  `test-command.cs`. This drops `dev test --quiet`, which has no known caller.
- Move the coverage options into that runner, or coverage is lost. Keep the step that uploads coverage, because the
  audit check `ci-code-coverage` requires it.
- Put the repeated repository root lookup in one helper, and let `dev build --quiet` return the real exit code.
- **New, cost:** `dev workflow` also installs the dev CLI (`workflow-command.cs:87-88`), so each push run takes longer.
  T2 comes first, so only product pushes pay for it.
- **Done when:** a push run uploads both the package and the coverage file.

### T11: releasing guide

- Do open task 022, which covers `releasing.md:18-19` and `:25-28`.
- In the same change, correct `workflow-command.cs:7-9` (the attestation is checked in step 1, not in verify) and
  `workflow-command.release.cs:5` (the push is the sixth step).
- Task 022 does not mention the two Design sentences. Add them to it rather than filing a second task.

### T12 and T13: shared release pipeline

- **T12, timewarp-nuru:** one tested service in DevCli that runs the release steps and returns a closed outcome. Each
  repository passes in its package set, whether it has symbol packages, and whether to notify the site.
- **Decide in T12:** should a release with no tag be refused? RR-dev-cli-04 recommends yes for this repository, which
  ships one package. The `tw-release` skill describes resuming an untagged partial publish, so repositories with
  several packages may need the opposite.
- **T13, here:** take the DevCli release, then delete `workflow-command.release.cs` and
  `workflow-command.release-gates.cs` (685 lines).
- 13 other org repositories carry a copy. Moving them is outside this review.

### T14 to T16: timewarp-ganda

- **T14:** in `editorconfig.template`, write the Roslynator and `GlobalUsingsAnalyzer` rules only for repositories that
  reference those packages. The alternative is to install the packages everywhere. A check that every configured rule
  prefix has an installed analyzer would stop a repeat.
- **T15:** remove `tools/dev-cli/source/Directory.Build.props` and `verify-samples` from the scaffold
  (`dev-cli-operations.cs:46` and `:383`).
- **T16:** refuse `dotnet-quality: preview` once the target framework is released (ten other org repositories have it),
  warn about old action versions, and require `oracle-*.prompt.md` in `.gitignore` (seven others have such files). Lowest
  value: ganda no longer writes prompt files into repositories.

## Not recommended

- **Merging the 32 data files into one** (RR-data-01). It is a new schema with no change in output.
- **A script that regenerates the data** (RR-data-02). A Design line is enough.
- **Targeting something older than `net11.0`.** T5 makes it possible, but no finding asks for it.

Status: complete
