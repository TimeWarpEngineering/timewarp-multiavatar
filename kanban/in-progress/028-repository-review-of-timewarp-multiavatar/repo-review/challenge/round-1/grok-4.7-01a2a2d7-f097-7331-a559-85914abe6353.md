# Challenge round 1

- Challenger: grok-4.7 / 01a2a2d7-f097-7331-a559-85914abe6353
- Profile: reviewer-grok
- Independence: `different model` for every finding. Each was raised by claude-opus-5-6. This session did not raise or previously revise any of them. Session 9e42022e-aba4-46be-90c5-24c9ac95f07b is not this session.
- Scope: the 28 `open` rows. Claims are the boundary text as corrected in `synthesis.md`. `RR-data-01` is `merged` and was not challenged again.
- Method: read-only. No build, test, or audit. Cited source in the snapshot checkout was read again. The published `TimeWarp.Multiavatar` 1.0.0-beta.20 assembly and nuspec, `TimeWarp.Terminal` 2.0.0-beta.10 nuspec, DevCli 4.0.0-beta.28 `release-guard.cs` and `test`/`clean` content, and Amuru.Tools `DotNet.Clean` were read as neighbour evidence. The upstream Multiavatar license was read from the upstream repository. CI run logs were not re-fetched. Coverage rows do not change: every cited path was already `examined`.

Result: 26 Uphold, 2 Revise (`RR-library-05`, `RR-x-01`), no Refute, no Uncertain, no miss. Round 2 challenges the two revisions only.

## RR-library-01

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** the only `TimeWarp.Terminal` uses are the four `WriteErrorLine` calls (`multiavatar-generator.cs:35`, `:62`, `color-replacement-service.cs:28`, `theme-service.cs:80`). `timewarp-multiavatar.csproj:21` references that package and nothing else. The beta.20 nuspec depends only on `TimeWarp.Terminal`, whose nuspec depends on `TimeWarp.Builder` and `TimeWarp.Flexbox`. `quiet-terminal.cs` exists to hide those lines and says no test reads them. `avatarType` at generator line 33 feeds only the first trace.
- **Disproof:** there is no flag and no other caller of the terminal API in the library.
- **Remedy:** deleting the four calls, the locals that exist for the first call, the package reference, and `quiet-terminal.cs` removes the behaviour and the dependency. No smaller deletion leaves the dependency in place.

## RR-library-02

- **Independence:** different model
- **Verdict:** Uphold (the synthesis correction, not the original "open risk" impact)
- **Code:** `multiavatar-generator.generate.cs` hashes eight inputs. `generate-references.cjs` writes those eight plus sans-env (same parts, env blanked) and one `ver` 11C avatar. `embedded-resources.load.cs` checks that all 16 types, 6 parts, and 3 variants are non-empty. It does not compare them to upstream.
- **Disproof:** nothing in the tests compares the other combinations byte for byte. The data review's upstream match removes the "wrong today" impact. It does not add a test.
- **Remedy:** the proposed 48-avatar check is the right size. The eight hash inputs stay. The load tests stay useful until that check exists; they are not a substitute for it.

## RR-library-03

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `ver` is `Dictionary<string, string>?`. Only the keys `part` and `theme` are read, and the same values are applied to every part (`multiavatar-generator.cs:49-60`). The test uses `{ ["part"] = "11", ["theme"] = "C" }`. `GetThemeColors` maps A/B/C and throws `KeyNotFoundException` on any other variant, with an empty available-parts list when the switch produced `[]` (`theme-service.cs:67-77`). An unknown part number misses `PartTemplates` and `GetFinalSvg` returns `""`, so the SVG is a wrapper. A key other than `part` or `theme` is ignored. `AvatarPart` has no caller. `GetPartSelection` returns an untyped `"07C"` string.
- **Extra, still the same finding:** line 86 keeps only the first two characters of the part override, so `"100"` selects type `10` with no error. That is another constructed failure of the same untyped string.
- **Disproof:** no org caller passes `ver` (ganda's `multiavatar-command.cs` calls `Generate` with the input and `sansEnv` only). The trigger stays constructed. The three stated outcomes match the code.
- **Remedy:** a part number checked at 0..15 and a closed theme enum is the smaller fix that makes the invalid states unwritable. Validating strings at runtime leaves the third string model in place.

## RR-library-04

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `GetAllParts` returns the cached dictionary (`part-templates.cs:80-83`). `GetThemeColors` returns the cached array (`theme-service.cs:81`). `Theme` is a public class with public dictionaries (`theme.cs:7-11`). No Design or Purpose line says why `PartTemplates`, `ThemeService`, `ColorReplacementService`, or `Theme` are public. `HashService.GetPartSelection` and `GenerateHash` are called from timewarp-ganda `multiavatar-command.cs:34-48`.
- **Disproof:** the mutation trigger is constructed. The evidence gap is real: nothing enforces the public surface.
- **Remedy:** the synthesis note that this shrinks if `RR-library-05` takes the one-file fix does not apply. Round 1 revises that finding to the smaller loader fix, so these types remain and should become `internal`. `HashService` stays public. `InternalsVisibleTo` is needed only while the load tests call the loaders.

## RR-library-05

- **Independence:** different model
- **Verdict:** Revise
- **Code:** beta.20 manifest names are `TimeWarp.Multiavatar.data.svg_templates.00-robo.json` (16 of them) and `TimeWarp.Multiavatar.data.themes.00-robo.json`. No resource name contains `svg-templates`. `part-templates.cs:27-39` tries `.data.svg-templates.` first and `.data.svg_templates.` only when that list is empty. The first filter matches nothing; the fallback loads every template. The filename hyphen is kept, so `Split` plus `Contains('-')` still finds `00-robo`. Theme names have no hyphen in the folder, and `theme-service.cs:27-29` matches them directly. The Design example at `part-templates.cs:6` shows a name the assembly does not contain. The two loaders are the same loop.
- **Disproof:** output is correct today because the fallback runs. Deleting that branch without keeping the underscore prefix would break every avatar. That part of the finding holds.
- **Remedy:** the smaller fix is the one to take. Collapse to one embedded JSON file is the larger change, and it fights `RR-data-02`: the 32 files are what a regeneration from the pinned upstream package would write, and the load test already fails a missing pair. Duplicated `env` and `head` strings are real and do not change output; they are not a reason to replace the file layout.
- **Corrected claim:** The template loader's first lookup never matches. Keep the 32 files. Use one internal loader, the prefix `svg_templates` for templates and `themes` for themes, and throw when a stream or a parse is null. Delete the hyphen branch and correct the Design example. Do not merge the files into one document.

## RR-library-06

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `timewarp-multiavatar.csproj` does not set `IsAotCompatible`. `json-serializer-context.cs` is a source-generated context and is what the loaders pass to `Deserialize`. Nothing in today's library is an obvious reflection JSON call.
- **Disproof:** no current trim warning was shown, and this challenge did not build. The claim is that no check holds the Design line, which the project file confirms.
- **Remedy:** `IsAotCompatible` is the existing compiler check. Whether it warns on today's code is still unknown and does not remove the gap.

## RR-library-07

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `timewarp-multiavatar.csproj:12` and the beta.20 nuspec say "48 billion unique variations". The copied upstream readme in this repository says 12,230,590,464. Six independent parts with 48 options each is 48^6 = 12,230,590,464. `GetPartSelection` maps two digits onto 0..47, so all 48 are reachable.
- **Disproof:** the packaged sentence does not match the count the code can produce.
- **Remedy:** change the sentence. A check for one number is not worth building.

## RR-library-08

- **Independence:** different model
- **Verdict:** Uphold (synthesis correction)
- **Code:** the parts dictionary's keys are fixed at lines 22-30, so the `part` continue at line 41 never runs. A null theme returns `[]` (`theme-service.cs:65`) and lines 95-98 return the uncoloured template. A known theme missing the part throws at line 77. Neither input exists in today's data. `ReplaceColors` loops `i < colors.Length`, so an empty colour array returns the template unchanged; deleting lines 95-98 does not change output. `global-usings.cs:12` imports the namespace the library files are already in. `WriteIndented = false` is the serializer default and this context is only passed to `Deserialize`.
- **Disproof:** the lines are not a behaviour bug. They are dead or stale, which is the claim.
- **Remedy:** delete the dead continue, the self-namespace using, and the explicit `WriteIndented`, and correct Design line 8. The `[JsonSerializable(typeof(Dictionary<string, string[]>))]` attribute is the one deletion a later build should confirm, because this challenge did not compile without it. Warnings are already errors, so a bad deletion fails the build.

## RR-dev-cli-01

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `workflow-command.release.cs` is 437 lines and `workflow-command.release-gates.cs` is 248 lines (685 together). The helpers are private methods on the runfile handler. `RunAttestationGateAsync` (`workflow-command.release.cs:277`) re-resolves attestation mode beside DevCli's resolver. Failure uses `Environment.ExitCode`. This challenge did not re-count the other repositories.
- **Disproof:** the local pipeline is a second copy of decisions DevCli already owns (`TagAssertion`, `CiRunPromotion`, `AttestationVerifyRunner`, `CheckVersionAbort` are called from here). No test project references the runfile.
- **Remedy:** one tested DevCli service, then delete both files here, is the deletion the rubric asks for. Editing the copy again leaves the drift.

## RR-dev-cli-02

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `CleanAsync` calls `DotNet.Clean()` with a working directory and no configuration (`build-command.cs:66-69`). Amuru.Tools `DotNetCleanBuilder.Build` adds `--configuration` only when `WithConfiguration` was called; its test expects `DotNet.Clean().Build()` to be `dotnet clean`. `BuildAsync` sets `Release` (`build-command.cs:77-78`). No props file sets `Configuration`, so MSBuild's default for the clean is Debug. DevCli's `clean` command deletes `bin` and `obj` directories through `IRepoCleanService`. Nothing in this repository calls `dev build --clean`.
- **Disproof:** the option does not clean the configuration it builds. The description "Clean before building" does not match that.
- **Remedy:** delete the option and `CleanAsync`. The shared `dev clean` already removes every configuration's output. Passing `Release` into `DotNet.Clean` would fix the mismatch and keep a second clean path.

## RR-dev-cli-03

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `verify-samples-command.cs:22-27` prints "Samples verified successfully!" and returns. The repository has no `samples/` directory.
- **Disproof:** the handler cannot fail. The audit requirement is outside this repository; this file cannot grow a real check for samples it does not have.
- **Remedy:** the interim message "No samples in this repository" is honest. Deleting the route waits on the audit change in timewarp-ganda, as the finding says.

## RR-dev-cli-04

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `TagPinStatus.NoTag` logs "not yet tagged" and continues (`workflow-command.release.cs:64-66`). The release-event path is a different branch and does assert the tag (lines 33-45). Design lines 10-12 say HEAD is the tagged commit. DevCli `CheckPublishState` tells a partially published untagged version to resume via break-glass. This repository packs one nupkg (`source/Directory.Build.props` and the workflow comment).
- **Disproof:** the trigger needs a `workflow_dispatch` with `mode=release` and `confirm=release` before a tag exists. The finding already marks that constructed. No such dispatch was re-checked here; the code path is present either way.
- **Remedy:** refusing `NoTag` matches the Design sentence and prevents the untagged publish. The shared Partial recovery text assumes `NoTag` continues; with one package that recovery is for a state this refusal stops creating. If `RR-dev-cli-01` lands, the choice belongs in the shared pipeline.

## RR-dev-cli-05

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `tools/dev-cli/Directory.Build.props:8` suppresses 17 ids: `CA1031`, `CA1303`, `CA1508`, `CA1515`, `CA1849`, `CA2007`, `CA2016`, `CA2000`, `CA1034`, `CA5399`, `IDE0065`, `IL2026`, `IL2104`, `IL3050`, `IL3053`, `RCS1046`, `RCS1194`. The comment gives a reason for `RCS1194` only. `PublishAot` is true on line 11. Root props already suppress `CA1303`. The four `IL*` ids are the trim and AOT warnings.
- **Disproof:** no reflection JSON call was found in this boundary. The claim is that the warnings are off, not that one fires today. This challenge did not self-install.
- **Remedy:** remove the ids that a self-install shows are silent, and give a reason for the rest. The suppression baseline already stops the list from growing.

## RR-dev-cli-06

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `FindRepoRoot` is copied in `build-command.cs`, `test-command.cs`, and `workflow-command.cs`. Quiet mode in build and test sets `Environment.ExitCode = 1` on failure (`build-command.cs:95`, `test-command.cs:72`) instead of the process exit code. DevCli `content/any/test/test-command.cs` is a shared `test` route that keeps the real exit code. `JaribuDevTestRunner` runs `dotnet run --file` on a runfile. This repository's tests are a project invoked with `DotNet.Test()`.
- **Disproof:** the duplication and the quiet exit-code collapse are in the files. Nothing in the tree calls `dev test --quiet` or `dev build --clean`. The shared route has no `--quiet` flag; opting in drops an unused flag.
- **Remedy:** a small `IDevTestRunner` that calls `dotnet test`, then delete the local test command. The Jaribu runner would not run this suite. Do this together with `RR-build-ci-08` so the coverage arguments are not dropped.

## RR-dev-cli-07

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `tools/dev-cli/source/` contains only `Directory.Build.props`, with `<Version>1.0.0-beta.1</Version>`. No project sits under that directory, and the runfile's props file is `tools/dev-cli/Directory.Build.props`, which imports the repository root rather than `source/`. `System.Runtime.CompilerServices` and `System.Runtime.InteropServices` have no use in this boundary or in the DevCli content searched (`DllImport`, `MethodImpl`, `LibraryImport`: none). Implicit usings already cover the `System`, `System.IO`, `System.Linq`, `System.Threading`, `System.Threading.Tasks`, `System.Collections.Generic`, and `System.Net.Http` lines. `System.Xml.Linq` is used fully qualified inside DevCli, so that global using is redundant but the finding does not need it deleted to be true.
- **Disproof:** the release reads `source/Directory.Build.props` at the repository root (`workflow-command.release.cs:31`). The nested version is not that file.
- **Remedy:** delete the nested props file and the unused and duplicate usings. The scaffold change is in timewarp-ganda, as stated.

## RR-dev-cli-08

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `releasing.md:18-19` and `:25-28` tell a person to open a pull request that only bumps `<Version>`. Task 022's spec says the first product walk after a release carries that bump, and names those sentences. `workflow-command.cs:7-9` says the verify step checks the attestation. Attestation runs in step 1 (`workflow-command.release.cs:117`). Step 5 verifies the nupkg file names only (lines 223-248). Design on `workflow-command.release.cs:5` says "Six steps, then an isolated nupkg push". The banners are 1/6 through 6/6, and step 6 is the push.
- **Disproof:** the three texts do not match the code or the task-022 rule. The rest of the guide's promote-only description matches the workflow.
- **Remedy:** task 022 plus the two Design sentences. No new check.

## RR-build-ci-01

- **Independence:** different model
- **Verdict:** Uphold (synthesis correction)
- **Code:** after a successful master upload, lines 118-167 list `Packages-*` artifacts, sort newest first, keep two, and `exit` on a non-zero `gh api DELETE` (line 166). Concurrency gives every non-pull-request run its own group (lines 36-38), so two master pushes both reach the delete. `ReleaseGuard.SelectReleaseTarget` skips a commit that has no successful run when that commit changes only `kanban/`. A failed kanban-only run is walked past. A failed run of a commit that changes something outside `kanban/` is not.
- **Disproof:** the race is in the script. The synthesis correction of the release impact matches the walker. The commit is still marked failed, which is the violation. This challenge did not re-read run 50495075722.
- **Remedy:** delete the step. The artifact is the nupkg (beta.20 package is the library only) and `retention-days` is 7 (line 116). Ignoring a failed delete hides the red run and still deletes the artifact a later release may need.

## RR-build-ci-02

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** root `Directory.Build.props:36` and `source/Directory.Build.props:26` set `PackageLicenseExpression` to `Unlicense`. The beta.20 nuspec has `<license type="expression">Unlicense</license>` and no license file. The templates are embedded at `timewarp-multiavatar.csproj:17`. The upstream Multiavatar License v1.0 says "It is not allowed to re-package the existing set of avatar designs, or re-brand it under another product or service name." The repository readme points at that license and says the project makes no claim to Multiavatar.
- **Disproof:** the SPDX expression and the artwork's license are not the same text. Whether the upstream terms allow this package at all stays the owner question the finding already separates.
- **Remedy:** one `PackageLicenseFile`, and delete both expression lines. NuGet will not take an expression and a file together.

## RR-build-ci-03

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `workflow.yml:67` and `:193` set `dotnet-version: '11.0.x'` and `dotnet-quality: 'preview'`. `global.json` sets the test runner only. SDK 11.0.101 is installed on this machine. This challenge did not re-read the Actions log that reported rc.3.
- **Disproof:** the quality pin is still in the file after a stable 11.0 SDK exists. The exact channel resolution was not re-queried; deleting the quality lines is what drops the pin.
- **Remedy:** delete both `dotnet-quality` lines.

## RR-build-ci-04

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `oracle-ci-fix-1-20261207t014134725z.prompt.md` is at the repository root. Its opening is a fix-pass prompt and a CI log for run 47730426520. `.gitignore:63` ignores `oracle-*.log` and not `oracle-*.prompt.md`. A spot read of the log shows compiler errors, not a credential.
- **Disproof:** the file is tracked product clutter. This challenge did not repeat a full secret scan.
- **Remedy:** delete the file. An ignore for `oracle-*.prompt.md` belongs in the audit baseline, as the finding says, because new walks are supposed to write outside the repository.

## RR-build-ci-05

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `Directory.Build.props:19` sets `WarningLevel` to 5. SDK 11.0.101 `Microsoft.NET.Sdk.Analyzers.targets:65` sets WarningLevel to the TFM major version only when the property is empty, for `.NETCoreApp`. An explicit 5 wins. `AnalysisLevel` is `latest-all`, and the same targets file turns on the .NET analyzers from that level. WarningLevel does not turn those analyzers off. It does cap the C# compiler warning wave.
- **Disproof:** the line is lower than the SDK default for `net11.0`. The finding's "all analysis" wording is broader than the compiler wave; the analyzers still run. The fix is unchanged.
- **Remedy:** delete the line. How many new compiler warnings appear is the hypothesis the finding already labels, and this challenge did not build.

## RR-build-ci-06

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `.editorconfig:130-132` and `:341-412` set `RCS` severities. Lines 416-418 set `globalusingsanalyzer0001` through `0003`. `Directory.Packages.props` has no Roslynator or GlobalUsingsAnalyzer package. The suppression baseline has 39 entries; 19 are `RCS` (17 under `.editorconfig`, plus `RCS1046` and `RCS1194` under the dev-cli props). Line 342 points at `Scripts/Documentation/Developer/Reference/RoslynatorRules.md`, which is not in this repository.
- **Disproof:** the rules are configured and the analyzers are not referenced, so they do not run.
- **Remedy:** the choice belongs in the ganda editorconfig template. A local deletion would drift from the next scaffold.

## RR-build-ci-07

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `readme.md:28-43` says `dotnet tool install --global TimeWarp.Ganda.Tool`, then `timewarp multiavatar`, and a standalone `multiavatar` executable. The consumer in timewarp-ganda is the `ganda multiavatar` command (`multiavatar-command.cs`). This repository does not build a `multiavatar` program. The readme is packed (`timewarp-multiavatar.csproj:5` and `:26`). This challenge did not query nuget.org.
- **Disproof:** the documented command is not the command the org ships. The install section fails for that reason even before the feed lookup.
- **Remedy:** delete both sections or replace them with `ganda multiavatar`.

## RR-build-ci-08

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** a pull request runs `dotnet run --file tools/dev-cli/dev.cs -- workflow` (`workflow.yml:70-72`). A push or a merge dispatch runs `dotnet restore`, `dotnet build`, and `dotnet test` from the YAML (lines 75-91), including the coverage arguments. `dev workflow` on the push path is never started. Design in `workflow-command.cs:12-16` describes dispatch mapping onto that command. The release job is the first step that compiles the dev CLI (`workflow.yml:237`).
- **Disproof:** the two pipelines are in the file. No pull request that passed while master did not was re-found here. The impact stays small, and the split is still there.
- **Remedy:** `dev workflow --mode merge` on the push, with the coverage arguments moved into `dev test`, then delete the three YAML steps. The shared test route (`RR-dev-cli-06`) has to carry those arguments or they disappear.

## RR-build-ci-09

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** root props set `Authors` to `Steven T. Cramer` (line 34), `RepositoryUrl`, and `PackageLicenseExpression` Unlicense. `source/Directory.Build.props:22-26` sets them again, with `Authors` `TimeWarpEngineering`. The beta.20 nuspec authors are `TimeWarpEngineering`, so the inner file wins for the package. `ManagePackageVersionsCentrally` is set in both `Directory.Build.props:6` and `Directory.Packages.props:4`. `EnableNETAnalyzers` true repeats the SDK default once `AnalysisLevel` is at least 5. The BannedApiAnalyzers asset metadata is on both the version (`Directory.Packages.props:13-14`) and the reference (root props). `CA1303` is suppressed at the root "for console utilities" and therefore on the library. `documentation/.gitkeep` is empty and `documentation/developer/guides/releasing.md` already keeps the directory.
- **Disproof:** no wrong nupkg field was found. Two writers for one fact is the claim.
- **Remedy:** delete the duplicates. `RR-build-ci-02` already removes both license expressions; this finding should not add a third copy of that edit.

## RR-build-ci-10

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `workflow.yml` uses `actions/checkout@v4` (lines 58 and 185), `actions/setup-dotnet@v4` (lines 63 and 190), and `actions/upload-artifact@v4` (lines 98 and 111). Those are the Node 20 majors. This challenge did not re-read the run log that printed the Node 24 warning.
- **Disproof:** the pins are the old majors. The actions still run; the finding calls the impact a warning.
- **Remedy:** move to the current majors. `nuget/login@v1` and `actions/create-github-app-token@v2` are outside this finding.

## RR-data-02

- **Independence:** different model
- **Verdict:** Uphold
- **Code:** `15-meta.json` `top` contains five `#111;` placeholders and no `#fff;`. The other parts of that file use their own colours. No Design region and no task kitchen on the data files records the upstream version. `generate-references.cjs` writes SVGs and does not write `data/`.
- **Disproof:** five colours are supplied for that part, so the placeholders are replaced and the avatar matches upstream, which is the data review's result. The difference has no output effect. The source of the data is still unrecorded.
- **Remedy:** a Design line that names upstream 1.0.7 is enough. Regenerating the files belongs with a layout change, and round 1 keeps the 32 files (`RR-library-05`), so the script-rewrite half can wait.

## RR-x-01

- **Independence:** different model
- **Verdict:** Revise
- **Code:** `workflow.yml:7-13` documents no path filter on `push`, and the `on.push` block has none. `ReleaseGuard.SelectReleaseTarget` in DevCli 4.0.0-beta.28 (`release-guard.cs:218-240`) returns the newest commit that has a `SuccessfulRunId`. It continues only when the commit has no successful run and changes nothing outside `kanban/` (`NonShippingPathPrefix`, line 110). A kanban-only commit that has a green run is the release target. It is not walked past. `releasing.md:45-47` already says `dev release` walks kanban-only commits when the run it wants is an earlier one. Line 38 says the push trigger has no paths filter, which is true today.
- **Disproof:** the synthesis sentence "walks back over kanban-only commits to the newest commit with a successful run" describes the walker after those commits have no run. It does not describe this repository today, because those commits do get runs. The wasted build is real: the commit cannot change the nupkg (`FindShippingPath` treats a kanban-only diff as non-shipping) and the workflow still restores, builds, tests, and uploads.
- **Remedy:** `paths-ignore: ['kanban/**']` under `push` only. Those commits then have no run, the walker skips them, and the product commit's artifact is the one a release promotes. That matches the DevCli comment. Do not ignore any other prefix. Update the workflow comment and `releasing.md:38`. Lines 45-47 can stay, with the cost the synthesis already states: board commits stop refreshing the artifact, so a release more than 7 days later, or after the keep-last-2 prune (`RR-build-ci-01`), needs a rerun. The "28 of 32 commits" count and the 55-second average were not re-measured.
- **Corrected claim:** Every kanban-only push to master runs a full build and uploads a package. `SelectReleaseTarget` uses that run, because the commit has a successful run; it does not skip it. The package bytes did not change. Ignore only `kanban/**` on `push`, and correct the workflow comment and `releasing.md:38`.

## Misses

No miss in the examined areas. Checked and left as already covered: the part-override truncation (inside `RR-library-03`), the two CI pipelines (inside `RR-build-ci-08`), and the license expression written twice (inside `RR-build-ci-02` and `RR-build-ci-09`).

Status: complete
