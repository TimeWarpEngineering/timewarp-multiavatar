# Review framework

## Budget (by-diff)

- Lines changed: 1179
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

## Scope (round 1)

**Date:** 2026-12-09
**Host task:** kanban/in-progress/020-move-release-workflow-to-the-promote-only-pipeline/
**Diff scope:** branch `task/020-move-release-workflow-to-the-promote-only-pipeline` vs `master` (commit 46adea0 plus kanban commits)
**Plan / brief:** promote-only release pipeline (tag-gate -> check-version -> locate-run -> download-artifact -> verify -> push); probe and break-glass dispatch; `documentation/developer/guides/releasing.md`
**Reviewer roster:** general (one reviewer, effort 3 by diff size)
**Session IDs:** review oracle, Claude Code (claude-opus-5-5), headless print mode

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Re-verify falsifiable claims by reading the diff and the kitchen `## Results` / `### How to validate` record
- No full build, test run, audit, or hooks; those belong to the implementer's record, the host audit node, and CI
- Prior rounds are immutable; new work goes in `round-(N+1)/`
