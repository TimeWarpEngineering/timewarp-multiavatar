# Run one pipeline for pull requests and pushes, on the shared `test` route

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 029
- 036

## Checklist

- [x] **RR-build-ci-08:** Pull requests and master pushes run two different pipelines.
- [x] **RR-dev-cli-06:** `build`, `test`, and `workflow` repeat the same plumbing; DevCli ships a shared `test` route.

## What to do

- Let a push run `dev workflow --mode merge`, and delete the restore, build, and test steps (lines 75-91).
- Opt in to DevCli's shared `test` route, with a small `IDevTestRunner` that calls `dotnet test`. Delete the local
  `test-command.cs`. This drops `dev test --quiet`, which has no known caller.
- Move the coverage options into that runner, or coverage is lost. Keep the step that uploads coverage, because the
  audit check `ci-code-coverage` requires it.
- Put the repeated repository root lookup in one helper, and let `dev build --quiet` return the real exit code.
- **New, cost:** `dev workflow` also installs the dev CLI (`workflow-command.cs:87-88`), so each push run takes longer.
  task 029 comes first, so only product pushes pay for it.
- **Done when:** a push run uploads both the package and the coverage file.

## Findings

### RR-build-ci-08

- **Where:** `.github/workflows/workflow.yml:69-91`, `tools/dev-cli/endpoints/workflow-command.cs:12`
- **Fix:** let the push run `dev workflow --mode merge`, and move the coverage options into `dev test`. Then delete
  the three YAML steps.

### RR-dev-cli-06

- **Where:** `endpoints/build-command.cs:46-59`, `endpoints/build-command.cs:86-111`,
  `endpoints/test-command.cs:42-55`, `endpoints/test-command.cs:65-87`, `endpoints/workflow-command.cs:97-111`
- **Fix:** opt in to the shared `test` route and delete `endpoints/test-command.cs`. This needs a small
  `IDevTestRunner` that calls `dotnet test`, because the ready-made Jaribu runner starts runfiles and these tests
  are a project. Fold the root lookup into one helper.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T10 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
