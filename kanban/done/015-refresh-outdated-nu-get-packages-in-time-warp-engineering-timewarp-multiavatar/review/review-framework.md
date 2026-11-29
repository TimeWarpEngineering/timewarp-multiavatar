# Review framework

## Budget (by-diff)

- Lines changed: 72
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-11-29
**Host task:** kanban/in-progress/015-refresh-outdated-nu-get-packages-in-time-warp-engineering-timewarp-multiavatar/
**Diff scope:** branch `task/015-refresh-outdated-nu-get-packages-in-time-warp` vs `master` (commit d128313; product files `Directory.Packages.props`, `source/Directory.Build.props`)
**Plan / brief:** task.md Description and `## Goal (implementer restatement)`
**Effort:** 1 (general only)
**Reviewer roster:** general (review oracle, claude-opus-5-5)
**Session IDs:** review oracle session not reported by harness

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Re-verify falsifiable claims by reading the diff and the kitchen `## Results` / `### How to validate`
- Do not re-run a full build, test run, audit, or hooks
- Prior rounds are immutable; new work goes in `round-(N+1)/`
