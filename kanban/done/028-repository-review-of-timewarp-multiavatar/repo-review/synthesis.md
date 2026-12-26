# Synthesis

- Session: claude-opus-5-6 / 9e42022e-aba4-46be-90c5-24c9ac95f07b
- Input: the four boundary files, 28 findings. The same model wrote all four, in separate sessions, so their
  agreement is not independent.
- Snapshot: d6f2ea3 in the source checkout. Its `master` has moved, but only the host `task.md` differs.
- Method: read-only. No build, test, or audit run. The code behind each merge, correction, and link below was
  read again. CI facts come from `gh` reads on 2026-12-23.

Result: 28 open findings. One was merged and one is new. Three are Violations.

"DevCli" is the source of `TimeWarp.Nuru.DevCli` 4.0.0-beta.28, read from the package cache.

## Merged

**RR-data-01 into RR-library-05.** Both describe the code that loads the embedded data. RR-library-05 reports the
duplicated loader and its lookup that never matches. RR-data-01 reports why there are two loaders: each avatar type
is split over two files. The evidence of both carries over. The surviving finding has two possible fixes, and the
challenger should judge which is right:

1. **Larger:** one embedded JSON file and one typed read (from RR-data-01). It removes both loaders, the name search,
   and the name parsing.
2. **Smaller:** keep the 32 files, use one shared loader, and drop the lookup that never matches (from RR-library-05).

## New finding

### RR-x-01

**Opportunity. Every kanban-only push to master runs a full build and uploads a package, although the release tooling
is built to work without those runs.**

- **Location:** `.github/workflows/workflow.yml:7-9`, `.github/workflows/workflow.yml:12-13`
- **Trigger (produced):** any push that changes only `kanban/`. Of the 32 first-parent commits on `master` from
  2026-12-16 to the snapshot, 28 are kanban-only. Runs for pushes in that period took 55 seconds on average.
- **Evidence:**
  - The workflow comment gives the reason: every master commit gets a run whose artifact a later release promotes.
    Releases do not need that. `dev release` walks back over kanban-only commits, up to 50, to the newest commit with
    a successful run and a live package (DevCli `endpoints/release-command.guards.cs:310-388`,
    `services/release-guard.cs:58-66`, `services/release-guard.cs:112`).
  - The one-workflow standard that the comment cites covers `pull_request` only. The audit check
    `workflow-file-check.cs` in timewarp-ganda looks for a filter there, not on `push`.
  - By text search, 20 of the other 28 org workflows filter `push` by path. The comment in timewarp-terminal's
    workflow says a kanban-only merge must not rebuild and upload packages.
- **Impact:** most master runs rebuild a package that has not changed. They also cause RR-build-ci-01: the run that
  failed was for a kanban-only commit, five seconds after another one.
- **Fix:** add `paths-ignore: ['kanban/**']` under `push`, and correct the comment and `releasing.md:38`. Do not
  ignore more than `kanban/`, because that is the only folder `dev release` walks past.
- **Cost of the fix:** a package would no longer be refreshed by board commits, so a release more than 7 days after
  the last product merge needs a CI rerun first. A longer `retention-days` avoids that; the package is about 48 KB.
- **Recurrence:** none proposed.
- **Disagreement settled:** the `build-ci` review listed this under "Checked, no finding" because the comment gives a
  reason. The DevCli code shows that the reason no longer holds.

## Corrections to boundary findings

The boundary files are frozen. Where they differ from this section, this section applies.

| ID | Correction |
|----|------------|
| RR-build-ci-01 | The impact is smaller than stated. `dev release` walks past a failed kanban-only commit, and the one failed run was for such a commit (f19fdf3, "land kanban 022"). A release is blocked only when the failed commit changes something outside `kanban/` and no later commit has a green run. It is still a Violation: a good commit is marked failed. |
| RR-library-02 | No longer an open risk in today's data. The `data` review compared all 288 combinations with upstream 1.0.7, and the avatars match. The finding is now only that no test protects them from a later edit. |
| RR-library-04 | Smaller if RR-library-05 takes the larger fix, because `PartTemplates` and `ThemeService` then disappear. `HashService` stays public: `ganda multiavatar --output-hash` calls it. |
| RR-library-08 | Its claim about `multiavatar-generator.cs:95-98` and RR-data-01's claim both hold. A missing theme **file** reaches those lines and gives an uncoloured template. A theme that lacks a **part** throws (`theme-service.cs:77`). Neither happens today. Deleting the lines changes no output, because replacing with no colours returns the template unchanged. |

## Links between findings

These affect the order of work. They are not new findings.

- **Data and its test.** Add the 48-avatar test (RR-library-02) before RR-library-05 or RR-library-03, so the test
  proves that output does not change. Do RR-library-05 before RR-library-04. RR-data-02 fits in the same change as
  RR-library-05's larger fix.
- **Typed selection.** RR-library-03 changes what `HashService.GetPartSelection` returns. timewarp-ganda uses the
  value only inside interpolated strings, so its source needs no change if `ToString()` keeps the `"07C"` form.
- **License.** The license expression is set in both `Directory.Build.props:36` and `source/Directory.Build.props:26`.
  NuGet accepts an expression or a license file, not both, so RR-build-ci-02 must remove both lines. That covers
  part of RR-build-ci-09. A third copy, in `tools/dev-cli/source/`, goes with RR-dev-cli-07.
- **What package users read.** RR-build-ci-02, RR-library-07, and RR-build-ci-07 all correct text shipped in the
  package. One release can carry all three.
- **Workflow file.** RR-build-ci-01, RR-x-01, RR-build-ci-03, and RR-build-ci-10 edit `workflow.yml`. The first two
  also make `releasing.md:35-39` wrong, so update the guide with them (RR-dev-cli-08).
- **`dev test`.** RR-build-ci-08 moves the coverage options into `dev test`, and RR-dev-cli-06 replaces that command
  with the shared route. Do them together, or the coverage options are lost. RR-build-ci-08 is safe for pushes: the
  classifier always builds when the event is not a pull request (`services/pull-request-build-classifier.cs:99-102`).
- **Release pipeline.** RR-dev-cli-01 replaces the files that RR-dev-cli-04 and part of RR-dev-cli-08 would edit.
- **One build answers three questions.** RR-library-06, RR-dev-cli-05, and RR-build-ci-05 each depend on which
  warnings appear once a setting changes.

## Common cause

Several findings come from files that the org copies into each repository instead of sharing: RR-dev-cli-01,
RR-dev-cli-03, RR-dev-cli-07, RR-build-ci-01, RR-build-ci-03, RR-build-ci-05, and RR-build-ci-06. The boundary
reviews found the same text in 5 to 20 other repositories. They stay separate because each has its own fix.

- RR-dev-cli-01 is fixed in timewarp-nuru.
- RR-dev-cli-03 and RR-build-ci-06 are fixed in timewarp-ganda.
- The others can be fixed here. RR-dev-cli-07 also needs a change to ganda's scaffold.

## Ranking

Violations first, then Opportunities by how much code or risk they remove. Where a finding has a correction above, the
corrected version is ranked.

| Rank | ID | Kind | Why here |
|------|----|------|----------|
| 1 | RR-build-ci-02 | Violation | Every published package states the wrong license |
| 2 | RR-build-ci-01 | Violation | Marks good master commits as failed; has happened once |
| 3 | RR-dev-cli-02 | Violation | A build option does not do what it says; no caller found |
| 4 | RR-library-01 | Opportunity | Debug output in every consumer; removes a dependency |
| 5 | RR-x-01 | Opportunity | Removes most master runs and the usual cause of rank 2 |
| 6 | RR-dev-cli-01 | Opportunity | 685 copied lines with no tests, on the release path |
| 7 | RR-library-02 | Opportunity | The test that makes ranks 8, 10, and 11 safe |
| 8 | RR-library-05 | Opportunity | Two loaders become one; includes RR-data-01 |
| 9 | RR-build-ci-03 | Opportunity | The package is built with a superseded release candidate |
| 10 | RR-library-03 | Opportunity | Invalid overrides cannot be written |
| 11 | RR-library-04 | Opportunity | Smaller public API; shared data cannot be changed |
| 12 | RR-build-ci-07 | Opportunity | The install command in the readme fails |
| 13 | RR-library-07 | Opportunity | Wrong number in the NuGet description |
| 14 | RR-build-ci-08 | Opportunity | One pipeline instead of two |
| 15 | RR-dev-cli-05 | Opportunity | AOT warnings are hidden in a tool published with AOT |
| 16 | RR-build-ci-05 | Opportunity | Newer compiler warnings are hidden |
| 17 | RR-library-06 | Opportunity | The AOT claim has no check |
| 18 | RR-dev-cli-06 | Opportunity | Removes a local command and repeated code |
| 19 | RR-dev-cli-03 | Opportunity | A check that cannot fail |
| 20 | RR-build-ci-06 | Opportunity | Rules configured for analyzers that are not installed |
| 21 | RR-dev-cli-07 | Opportunity | Dead file with a second version number |
| 22 | RR-build-ci-09 | Opportunity | Duplicate build settings |
| 23 | RR-library-08 | Opportunity | Small dead code |
| 24 | RR-build-ci-10 | Opportunity | A deprecation warning today |
| 25 | RR-dev-cli-08 | Opportunity | Documentation drift; task 022 covers part of it |
| 26 | RR-build-ci-04 | Opportunity | One stray file |
| 27 | RR-data-02 | Opportunity | The source of the data is not recorded; no effect on output |
| 28 | RR-dev-cli-04 | Opportunity, constructed | Needs a manual dispatch that nobody has made |

## Still open

- **Can a rerun upload the same artifact name?** `releasing.md` relies on `gh run rerun` to rebuild a missing package.
  No master run here has ever been rerun, so this is untested when the first `Packages-<run_number>` still exists. That
  is the state after a failure like RR-build-ci-01. Rerunning one old master run would settle it.
- **Do the upstream license terms allow this package?** This is a question for the owner (RR-build-ci-02).
- **Evidence gaps** in `architecture.md`: the reason for depending on `TimeWarp.Terminal` (RR-library-01) and which
  types are public API (RR-library-04) belong to findings. The third, whether consumers must be on `net11.0`, does
  not. It becomes a free choice if RR-library-01 is accepted.

Status: complete
