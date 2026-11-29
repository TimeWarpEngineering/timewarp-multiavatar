# Round 2 — merged findings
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
- Description: (carried from round 1) The `ci` job did not need its `actions: write` grant, and
  the comment beside it gave the wrong reason.
- Suggestion: Drop the grant and its comment.
- Source: general (round 1)
- Disposition notes: Verified in `f867891`. The grant and its comment are gone. The job token is
  `contents: read` and `id-token: write`. The upload step did not change.

No new findings on the fix delta (`f867891`, `f99f54e`).

## Duplicates / conflicts

- None (single reviewer).

## Evidence

- No screenshots were listed for this review; none viewed.
