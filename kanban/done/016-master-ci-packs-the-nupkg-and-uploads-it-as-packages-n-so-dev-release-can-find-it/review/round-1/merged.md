# Round 1 — merged findings
**Date:** 2026-11-29
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: suggestion — Status: fixed
- File: .github/workflows/workflow.yml:45
- Description: `actions: write` was added to the `ci` job, with a comment that says
  upload-artifact needs it. `actions/upload-artifact@v4` uploads with the runner's
  `ACTIONS_RUNTIME_TOKEN` and needs no `GITHUB_TOKEN` scope. The same job already uploads
  `coverage` without it. The siblings (timewarp-terminal, timewarp-amuru) grant it only for
  their keep-last-two prune of old `Packages-*` artifacts, and this repo has no prune step. The
  grant widens a token that also carries `id-token: write`, and the comment gives the wrong reason.
- Suggestion: Drop `actions: write` and its comment from `.github/workflows/workflow.yml`.
  Leave the upload step as is.
- Source: general
- Disposition notes: Fix pass removed `actions: write` and its comment. The upload step is unchanged. 2026-11-29.

## Duplicates / conflicts

- None (single reviewer).

## Evidence

- No screenshots were listed for this review; none viewed.
