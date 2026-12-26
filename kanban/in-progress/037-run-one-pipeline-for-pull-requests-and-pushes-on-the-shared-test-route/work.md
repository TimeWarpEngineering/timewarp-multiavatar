## Session

- Task 037, implementer-codex, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:46:42Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session d99b9ae9-ccbb-426a-8f8a-ba1f05bcc90e, max-turns 120, artifacts verdict.json — 2026-12-26T18:48:23Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:51:49Z

## Goal (implementer restatement)

Run one pipeline for pull requests and pushes, on the shared `test` route

- 029
- 036
- **RR-build-ci-08:** Pull requests and master pushes run two different pipelines.
- **RR-dev-cli-06:** `build`, `test`, and `workflow` repeat the same plumbing; DevCli ships a shared `test` route.
- Let a push run `dev workflow --mode merge`, and delete the restore, build, and test steps (lines 75-91).
- Opt in to DevCli's shared `test` route, with a small `IDevTestRunner` that calls `dotnet test`. Delete the local `test-command.cs`. This drops `dev test --quiet`, which has no known caller.
- Move the coverage options into that runner, or coverage is lost. Keep the step that uploads coverage, because the audit check `ci-code-coverage` requires it.
- Put the repeated repository root lookup in one helper, and let `dev build --quiet` return the real exit code.
- **New, cost:** `dev workflow` also installs the dev CLI (`workflow-command.cs:87-88`), so each push run takes longer. task 029 comes first, so only product pushes pay for it.
- **Done when:** a push run uploads both the package and the coverage file.
- **Where:** `.github/workflows/workflow.yml:69-91`, `tools/dev-cli/endpoints/workflow-command.cs:12`
- **Fix:** let the push run `dev workflow --mode merge`, and move the coverage options into `dev test`. Then delete the three YAML steps.
- **Where:** `endpoints/build-command.cs:46-59`, `endpoints/build-command.cs:86-111`, `endpoints/test-command.cs:42-55`, `endpoints/test-command.cs:65-87`, `endpoints/workflow-command.cs:97-111`
- **Fix:** opt in to the shared `test` route and delete `endpoints/test-command.cs`. This needs a small `IDevTestRunner` that calls `dotnet test`, because the ready-made Jaribu runner starts runfiles and these tests are a project. Fold the root lookup into one helper.
- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

- Confirmed the separate YAML pipeline, duplicated root checks and quiet failure code on the claimed tree. Tasks 029 and 036 are present.
- The project uses Jaribu on Microsoft.Testing.Platform. Its help lists class, method and tag selectors. A trial with `--filter` failed with unknown option, so the shared route now rejects it before execution. Individual .cs files lack the standalone guard and the runner directs callers to `--filter-class`.
- Keep standalone test runs able to build. The Release test command uses incremental compilation after the workflow build.

## Results

Master pushes and merge dispatches now run the same dev workflow as pull requests. The shared test route runs the Release test project and produces Cobertura coverage. A missing coverage artifact now fails the upload. The master-only package upload and release flow are unchanged. Build and workflow share repository discovery, and quiet builds preserve the child exit code.

### How to validate

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed after adding the shared route's diagnostics import and using Amuru and Terminal.
- `./bin/dev build` passed with zero warnings and errors. Verified the Release nupkg archive under `artifacts/packages`.
- `./bin/dev test --filter-class HashService_GenerateHash` passed all three cases in `tests/timewarp-multiavatar-tests/hash-service.generate-hash.cs`. Verified class data in `artifacts/coverage/coverage.cobertura.xml`. No test files changed or directly cover the CLI. CI runs the full project.
- Smoke with a temporary dotnet stub returning 37 confirmed `./bin/dev build --quiet` printed the failure and returned 37. The previous CLI returned 1.
- Smoke with `./bin/dev test --filter x` confirmed exit 1 before execution. A project source file passed individually also returned 1.
- Smoke on the next product push to master by inspecting its CI run. Expect the merge workflow to upload both `Packages-<run number>` with the nupkg and `coverage` with coverage.cobertura.xml. Hosted uploads remain unverified locally.
- `ganda repo audit --fix` passed with 47 checks, zero failures and two advisory warnings. The package project URL returned HTTP 404 and the .editorconfig pattern for _Imports.cs matched no file.

#### Round 1 fixes

- M1 updated the release guide and source comments to describe the shared workflow and test route. M2 documented standalone builds, supported selectors, project-only tests and the coverage path in the runner.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed.
- `./bin/dev build` passed with zero warnings and errors and produced the Release package.
- No test files changed or were named in the findings. This pass changed only documentation and comments.
- Smoke checked the CI steps with Python and PyYAML. The merge command, coverage directory and package artifact name matched the guide in the expected order.
- `ganda repo audit --fix` passed 47 checks with zero failures. The package URL and unmatched path warnings remain.

### Review disposition

- Clean after 2 rounds. Roster: general (effort 2 in round 1, effort 1 in round 2).
- Final counts: 0 open, 2 fixed (M1 suggestion, M2 nit), 0 wontfix. Round 2 raised no new findings.
- Records: `review/review-framework.md`, `review/round-1/`, `review/round-2/`.
