# Delete dead dev CLI commands and files

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-dev-cli-02:** `dev build --clean` cleans Debug and then builds Release.
- [ ] **RR-dev-cli-03:** `dev verify-samples` reports success without checking anything; the ganda audit requires the command.
- [ ] **RR-dev-cli-07:** Dead `tools/dev-cli/source/Directory.Build.props` and unneeded global usings.
- [ ] **RR-build-ci-04:** A walk's prompt file with a CI log is committed at the repository root.

## What to do

- Delete the `--clean` option and `CleanAsync` from `dev build`. `dev clean` already does the job.
- Delete `tools/dev-cli/source/` and the unneeded lines in `tools/dev-cli/global-usings.cs`.
- Delete `oracle-ci-fix-1-20261207t014134725z.prompt.md`.
- Delete `verify-samples-command.cs` and set `dev-cli-capabilities.require-verify-samples = false` under
  `[ganda.audit]`, with a reason and the task id.
- **New:** that setting did not exist when the findings were written. timewarp-ganda task 915 added it on 2026-12-23
  (commit d213619af), and no ganda release has it yet. If this task runs before one does, print "No samples in this
  repository" and leave the deletion for later. The other three parts do not wait.

## Findings

### RR-dev-cli-02

- **Where:** `endpoints/build-command.cs:66-69`, `endpoints/build-command.cs:77-78`
- **Fix:** delete the option and `CleanAsync`. The shared `dev clean` removes `bin` and `obj` for every
  configuration.

### RR-dev-cli-03

- **Where:** `endpoints/verify-samples-command.cs:22-27`
- **Fix:** in timewarp-ganda, drop `verify-samples` from the required list and the scaffold for repos without
  samples; then delete the file here. Until then, print "No samples in this repository".

### RR-dev-cli-07

- **Where:** `tools/dev-cli/source/Directory.Build.props:1-20`, `tools/dev-cli/global-usings.cs:8-18`
- **Fix:** delete the props file and those using lines. The audit does not bring the file back: the scaffold skips
  a repo that already has `tools/dev-cli/dev.cs`. Remove the scaffold entry in timewarp-ganda too.

### RR-build-ci-04

- **Where:** `oracle-ci-fix-1-20261207t014134725z.prompt.md`
- **Fix:** delete it.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T9 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
