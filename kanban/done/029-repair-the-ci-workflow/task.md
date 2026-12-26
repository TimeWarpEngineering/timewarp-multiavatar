# Repair the CI workflow

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-build-ci-01:** Two close master pushes fail a good run: both delete the same old artifact.
- [x] **RR-x-01:** Kanban-only pushes to master run a full build that releases do not need.
- [x] **RR-build-ci-03:** CI builds the shipped package with .NET 11 rc.3 although 11.0.101 is released.
- [x] **RR-build-ci-10:** Workflow uses action versions built for deprecated Node 20.

## What to do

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

## Findings

### RR-build-ci-01

- **Where:** `.github/workflows/workflow.yml:118-167`, mainly `workflow.yml:165-166`; the grant at
  `workflow.yml:54-55`
- **Fix:** delete the step at `.github/workflows/workflow.yml:118-167`, and lower or drop `actions: write` (line 55).
  The 7-day retention stays. Correct the sentence in `documentation/developer/guides/releasing.md` that says the two
  newest artifacts are kept.

### RR-x-01

- **Where:** `.github/workflows/workflow.yml:7-9`, `.github/workflows/workflow.yml:12-13`
- **Fix:** add `paths-ignore: ['kanban/**']` under `push` only. Ignore nothing else, because `kanban/` is the only
  folder the release walk skips. Correct `.github/workflows/workflow.yml:7-9` and
  `documentation/developer/guides/releasing.md:38`. Leave lines 45-47 of the guide.

### RR-build-ci-03

- **Where:** `.github/workflows/workflow.yml:67`, `.github/workflows/workflow.yml:193`
- **Fix:** delete both `dotnet-quality` lines. 18 org repos do not have the line.

### RR-build-ci-10

- **Where:** `.github/workflows/workflow.yml:58`, `workflow.yml:63`, `workflow.yml:98`, `workflow.yml:111`,
  `workflow.yml:185`, `workflow.yml:190`
- **Fix:** move to the current major versions. timewarp-nuru, timewarp-jaribu, and timewarp-state already use
  `checkout@v7` and `upload-artifact@v7`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T2 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
