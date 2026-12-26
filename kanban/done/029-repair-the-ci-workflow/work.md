## Session

- Implementation: task 029, Codex (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:50:30Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session fedf45c9-00ec-42a7-bd3e-ea36c2ea9279, max-turns 80, artifacts verdict.json — 2026-12-26T17:53:35Z

## Goal (implementer restatement)

Repair the CI workflow.

- **RR-build-ci-01:** Two close master pushes fail a good run: both delete the same old artifact.
- **RR-x-01:** Kanban-only pushes to master run a full build that releases do not need.
- **RR-build-ci-03:** CI builds the shipped package with .NET 11 rc.3 although 11.0.101 is released.
- **RR-build-ci-10:** Workflow uses action versions built for deprecated Node 20.
- Delete the step that prunes artifacts (lines 118-167), and drop `actions: write` (line 55). The 7-day retention stays.
- Add `paths-ignore: ['kanban/**']` under `push` only, and ignore nothing else. Correct the comment at lines 7-9.
- Delete both `dotnet-quality` lines (67 and 193).
- Move `checkout`, `setup-dotnet`, and `upload-artifact` to their current major versions.
- In `documentation/developer/guides/releasing.md`, correct line 35 (artifact pruning) and line 38 (no paths filter). Leave lines 45-47.
- **Cost:** a release needs a CI rerun first when the last non-kanban artifact is older than 7 days.
- **Settle first:** whether a rerun can upload the same `Packages-<run_number>` name while the first one still exists. Rerunning one old master run shows it.
- **Challenge:** the final wording of RR-x-01 was checked only by the model that revised it, in a fresh session.
- **Done when:** a kanban-only push starts no run, and a product push is green on a released .NET 11 SDK.
- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done

## Notes

- Verified the four findings against the claimed workflow and guide. GitHub reported latest releases checkout v7.0.1, setup-dotnet v6.1.0 and upload-artifact v7.0.2.
- Before editing, reran [master run 190](https://github.com/TimeWarpEngineering/timewarp-multiavatar/actions/runs/51981401194/attempts/2) with unexpired Packages-190 (17925022844). Attempt 2 succeeded and uploaded Packages-190 (17926811104). The release job was skipped. This exercised the previous workflow.

## Results

Master pushes that change only kanban files skip CI. Pull requests keep reporting checks. Package uploads expire after seven days so concurrent builds no longer race to delete artifacts. Both jobs select released .NET 11 SDKs and use current action majors. The release guide explains how to regenerate an expired package.

### How to validate

- Smoke — Run `./bin/dev build`. Passed on SDK 11.0.101 with zero warnings and errors and produced the beta.21 package.
- No production code or test files changed. PyYAML assertions passed for push and PR triggers, kanban-only, mixed and product paths, CI permissions, package retention, SDK selection and action versions.
- Smoke after merge — Inspect Actions for the next kanban-only and product pushes to master.
- Expect no run for the kanban-only push and green CI using a released 11.0.x SDK with a seven-day Packages-* artifact for the product push. Live trigger verification requires the changed workflow on master.
- `ganda repo audit --fix` passed with 47 checks, zero failures and two advisories. The package project URL returned HTTP 404 and the `_Imports.cs` pattern at `.editorconfig:11` matched no file.

### Review disposition

- Round 1, effort 1, roster `general`, commit a62d17a. Disposition: accepted-exceptions, with 0 open findings.
- Counts: 0 bugs, 0 suggestions, 1 nit (`wontfix`).
- M1 (nit, `wontfix`): `actions/create-github-app-token@v2` in the release job still targets Node 20. The card names only `checkout`, `setup-dotnet` and `upload-artifact`, and says to change only what it names. Decided by the reviewer.
- Review files: `review/review-framework.md` and `review/round-1/`.
