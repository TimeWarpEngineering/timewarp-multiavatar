# Disposition

- Session: claude-opus-5-6 / aa824708-898b-4ca1-9810-83b4645a446e (`aa824708` in the tables). It raised and
  challenged none of these findings. It runs the same model that raised them; the challenger was grok-4.7.
- Scope: the 28 `open` findings. RR-data-01 is `merged` into RR-library-05 and has no verdict of its own.
- Method: read-only. No build, test, or audit. The cited lines in this repository were read again in the source
  checkout, except the reference SVGs. CI logs, nuget.org, the upstream license, and the counts across other org
  repos were not checked again; they rest on the boundary files.

Result: 21 Accept, 7 Revise, 0 Reject, 0 Escalate. No debate or ballot is needed, and no challenger was overruled.

"Round 1" is `challenge/round-1/grok-4.7-01a2a2d7-f097-7331-a559-85914abe6353.md`. "Round 2" is
`challenge/round-2/grok-4.7-01a2a2e6-2df3-7700-b42c-350a07bc6de8.md`. Each has a heading per finding ID.
Library paths are relative to `source/timewarp-multiavatar/`.

## Accept

The finding stands as written in its boundary file. All were upheld in round 1 by a different model.

| ID | Verdict | Rationale | Session |
|----|---------|-----------|---------|
| RR-library-01 | Accept | The four `WriteErrorLine` calls run without a switch and are the library's only use of `TimeWarp.Terminal` (`multiavatar-generator.cs:35`, `:62`, `services/color-replacement-service.cs:28`, `services/theme-service.cs:80`). | aa824708 |
| RR-library-03 | Accept | The invalid overrides fail as described (`multiavatar-generator.cs:43-60`, `services/theme-service.cs:67-78`). Line 86 also cuts `"100"` to `"10"`, so it selects type 10 with no error (round 1). The trigger is constructed: no org caller passes `ver`. | aa824708 |
| RR-library-06 | Accept | `timewarp-multiavatar.csproj` does not set `IsAotCompatible`. Whether setting it raises a warning today is unknown until a build. | aa824708 |
| RR-library-07 | Accept | `timewarp-multiavatar.csproj:12` says 48 billion. Six parts with 48 options each give 48^6 = 12,230,590,464. | aa824708 |
| RR-dev-cli-01 | Accept | The pipeline here is private code in a runfile, with no tests, beside decisions DevCli already owns (`tools/dev-cli/endpoints/workflow-command.release.cs:277-318`). The main work belongs in timewarp-nuru. | aa824708 |
| RR-dev-cli-02 | Accept | `CleanAsync` sets no configuration and `BuildAsync` sets `Release` (`tools/dev-cli/endpoints/build-command.cs:66-69`, `:77-78`). Delete the option, because `dev clean` already does the job. | aa824708 |
| RR-dev-cli-03 | Accept | The handler prints success and returns; there is no `samples/` folder. The ganda audit requires the command, so deleting it waits for a timewarp-ganda change. The honest message can go in now. | aa824708 |
| RR-dev-cli-04 | Accept | `NoTag` logs a line and continues (`tools/dev-cli/endpoints/workflow-command.release.cs:64-66`), although the Design region says `HEAD` is the tagged commit. The trigger is constructed. If RR-dev-cli-01 is done, make this choice in the shared pipeline. | aa824708 |
| RR-dev-cli-05 | Accept | `tools/dev-cli/Directory.Build.props:8` turns off 17 ids and the comment explains only `RCS1194`. Which ids still fire is unknown until a self-install. | aa824708 |
| RR-dev-cli-06 | Accept | The root lookup exists three times, and quiet mode replaces the exit code with 1. The shared `test` route has no `--quiet`; no caller of it was found (round 1). Do this together with RR-build-ci-08. | aa824708 |
| RR-dev-cli-07 | Accept | `tools/dev-cli/source/` holds only the props file, which carries a second `<Version>`. The scaffold change belongs in timewarp-ganda. | aa824708 |
| RR-dev-cli-08 | Accept | Attestation runs in step 1, not in verify, and the push is step 6. Task 022 is still open and covers the guide's version-bump text. | aa824708 |
| RR-build-ci-02 | Accept | Both props files set `Unlicense`, the project embeds the artwork, and the readme points to the separate Multiavatar license. The metadata is wrong for as long as the package is published, so the verdict does not wait for the owner question below. | aa824708 |
| RR-build-ci-03 | Accept | Both `dotnet-quality: 'preview'` lines are still in the workflow (`.github/workflows/workflow.yml:67`, `:193`). | aa824708 |
| RR-build-ci-04 | Accept | The prompt file is at the repository root, and `.gitignore:63` covers only `oracle-*.log`. | aa824708 |
| RR-build-ci-05 | Accept | `Directory.Build.props:19` sets the level to 5. Round 1 narrows the effect: only newer C# compiler warnings are hidden; the .NET analyzers still run. The fix is unchanged. | aa824708 |
| RR-build-ci-06 | Accept | No manifest references Roslynator or GlobalUsingsAnalyzer, and 19 suppression baseline entries are `RCS` rules. The fix belongs in timewarp-ganda's template. | aa824708 |
| RR-build-ci-07 | Accept | `readme.md:28-43` documents a tool package and a program that this repository does not build. The working command is `ganda multiavatar`. | aa824708 |
| RR-build-ci-08 | Accept | A pull request runs `dev workflow`; a push runs three YAML steps (`.github/workflows/workflow.yml:69-91`). The coverage options must move into `dev test`, or they are lost. | aa824708 |
| RR-build-ci-09 | Accept | The duplicates are in the files, and the two `Authors` values differ. RR-build-ci-02 already removes both license lines. | aa824708 |
| RR-build-ci-10 | Accept | The workflow pins `checkout`, `setup-dotnet`, and `upload-artifact` at `v4`. The impact today is a warning. | aa824708 |

## Revise

The corrected finding below replaces the boundary text. Recommendations use this text.

| ID | Verdict | Rationale | Session |
|----|---------|-----------|---------|
| RR-library-02 | Revise | Synthesis correction, upheld in round 1. The `data` review found that every combination matches upstream. | aa824708 |
| RR-library-04 | Revise | Synthesis made the scope depend on RR-library-05. That finding keeps both loaders' types, so the condition is settled. | aa824708 |
| RR-library-05 | Revise | Round 1 chose the smaller fix, and round 2 upheld it (same model as round 1, fresh context). Includes RR-data-01. | aa824708 |
| RR-library-08 | Revise | Synthesis correction about lines 95-98, upheld in round 1. | aa824708 |
| RR-build-ci-01 | Revise | Synthesis correction of the impact, upheld in round 1. | aa824708 |
| RR-data-02 | Revise | Round 1 upheld the gap and found the Design line sufficient, because the 32 files stay. | aa824708 |
| RR-x-01 | Revise | Round 2's corrected claim, as written. `SelectReleaseTarget` in DevCli 4.0.0-beta.28 was read again and returns the first commit that has a successful run. | aa824708 |

### RR-library-02

**Opportunity.** The golden tests cover 54 of the 288 part and colour combinations. All 288 match upstream 1.0.7
today, but no test protects the other 234 from a later edit.

- **Fix:** have `generate-references.cjs` also produce the 48 `ver` avatars (each part `00` to `15` with each theme A,
  B, C), and compare all of them in one looped test. A checked-in list of 48 SHA-256 values is enough. Keep the eight
  hashed inputs. The two load tests then become redundant.
- **Order:** before RR-library-03 and RR-library-05, so the test proves that output does not change.

### RR-library-04

**Opportunity (evidence gap), constructed trigger.** `PartTemplates`, `ThemeService`, `ColorReplacementService`, and
`Theme` are public without a stated reason. `GetAllParts` and `GetThemeColors` hand out the shared caches, so a caller
that writes to a result changes every later avatar. No org caller does this.

- **Fix:** make the four types `internal`, and name the public types in a Design line on `MultiavatarGenerator`.
  `HashService` stays public because timewarp-ganda calls it. Delete `GetAllParts` once no test calls it.
  `InternalsVisibleTo` is needed only while the load tests call the loaders.
- **Order:** after RR-library-02 and RR-library-05.

### RR-library-05

**Opportunity.** The template loader's first lookup (`.data.svg-templates.`) never matches, because the assembly's
resource names say `svg_templates`. The fallback loads every template (`services/part-templates.cs:25-40`).
`ThemeService` carries a near copy of the same loop, and both skip a missing stream or a null result silently.

- **Fix:** keep the 32 files. Use one internal loader, with the prefix `svg_templates` for templates and `themes` for
  themes, that throws when a stream or a parse result is null. Delete the hyphen lookup, not the underscore one, and
  correct the Design example at `services/part-templates.cs:6`.
- **Not taken:** RR-data-01's larger fix, one merged JSON file. It is a new schema with no change in output.

### RR-library-08

**Opportunity.** Small dead code and stale text.

- **Evidence:**
  - `multiavatar-generator.cs:41` skips a key that cannot exist.
  - Lines 95-98 of the same file are not needed: replacing with no colours already returns the template unchanged.
  - `global-usings.cs:12` imports the library's own namespace.
  - `json-serializer-context.cs:14` sets a write option on a context that only reads.
- **Fix:** delete them. Correct Design line 8: a missing theme gives an uncoloured template, but a theme that lacks a
  part throws. The Purpose line in `global-usings.cs` also mentions the library's own namespace, so update it.
  Deleting the attribute at `json-serializer-context.cs:13` needs a build to confirm it.

### RR-build-ci-01

**Violation.** Two master pushes close together can make a good run fail, because both delete the same old artifact
and the second delete returns 404 (`.github/workflows/workflow.yml:165-166`). It has happened once (run 50495075722).

- **Impact:** a good commit is marked failed. A release is blocked only when that commit changes something outside
  `kanban/` and no later commit has a green run.
- **Fix:** delete the step at `.github/workflows/workflow.yml:118-167`, and lower or drop `actions: write` (line 55).
  The 7-day retention stays. Correct the sentence in `documentation/developer/guides/releasing.md` that says the two
  newest artifacts are kept.

### RR-data-02

**Opportunity (evidence gap).** Nothing records where the template and theme data came from. The `top` template in
`data/svg-templates/15-meta.json` has five `#111;` placeholders where upstream 1.0.7 has `#fff;`. Output is the same,
because every placeholder is replaced.

- **Fix:** add a Design line to the loader saying that the data was checked against upstream
  `@multiavatar/multiavatar` 1.0.7 and differs only in those placeholders. It must not say the data came from 1.0.7,
  because the original source is unknown. Do not write a script to regenerate the data.
- **Order:** in the same change as RR-library-05.

### RR-x-01

**Opportunity.** Every kanban-only push to `master` runs the full ci job and, on success, uploads a package. The
packed inputs did not change. `dev release` uses that run today, because the commit has a live `Packages-*` artifact.
Without the run, it would walk back to the last product commit.

- **Fix:** add `paths-ignore: ['kanban/**']` under `push` only. Ignore nothing else, because `kanban/` is the only
  folder the release walk skips. Correct `.github/workflows/workflow.yml:7-9` and
  `documentation/developer/guides/releasing.md:38`. Leave lines 45-47 of the guide.
- **Cost:** a release needs a CI rerun first when the last non-kanban artifact is older than its 7-day retention.

## Owner question

> Steven answered on 2026-12-25: see [decisions.md](decisions.md).

Do the upstream license terms allow this package to be published at all? The upstream text, quoted in RR-build-ci-02,
forbids re-packaging the existing avatar designs. This is a legal question for the owner, not a dispute about the
finding, so it is not an `Escalate` and does not park the review. The candidate task for RR-build-ci-02 must state it.

Status: complete
