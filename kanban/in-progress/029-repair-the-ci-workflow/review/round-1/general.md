# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 9ce002b5868a558e7477f787293161a82f6ad2e7..a62d17a2aa9d082e7a38f1897efc3146d0b7f7a6
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: .github/workflows/workflow.yml:164

Opportunity. The release job still uses actions/create-github-app-token@v2, whose action.yml declares node20, so the deprecated-runtime theme of RR-build-ci-10 is not fully gone from the workflow. Trigger (produced): a release event or confirmed break-glass dispatch when REBUILD_APP_ID is set. Impact: a Node 20 deprecation warning is expected on that job; GitHub already forces such actions onto Node 24. Fix: move to the current major (latest release is v3.5.0) after reading its breaking changes. Recurrence: an audit check on action majors. Wontfix rationale: the card names only checkout, setup-dotnet and upload-artifact and says to change only what it names, so this belongs in a follow-up.

## Reviewer notes

Reviewed the full diff master...a62d17a against the task card, the implementer restatement and the recorded results.

Restatement: it matches the card, so there is no misread to record.

RR-build-ci-01: the prune step, its step id and `actions: write` are removed, nothing else references them, and the 7-day retention stays. The race is gone because nothing deletes artifacts any more.

RR-x-01: `paths-ignore` is under `push` only, and pull requests stay unfiltered. In DevCli 4.0.0-beta.28, `SelectReleaseTarget` returns the first commit with a successful run and refuses to pass a commit that changes anything outside `kanban/`. The ignored path is therefore the same set the release walk skips. This also answers the card's challenge about the finding's wording.

RR-build-ci-03: both `dotnet-quality` lines are gone. The log of run 190 shows the old setting installed 11.0.100-rc.3. A released SDK in CI is not yet observed and needs a post-merge run.

RR-build-ci-10: the three named actions are on their latest majors and declare node24. Their major-version release notes show no break for this workflow, which uses hosted runners and no pull_request_target. M1 records the one remaining Node 20 action.

Settle-first item: GitHub shows run 190 attempt 2 succeeded with a new Packages-190 artifact. The notes correctly say this exercised the previous workflow.

Guide: the new retention, rerun and trigger text agrees with the workflow, and the release walk-back paragraph is unchanged as asked.

Audit-applied edits (BannedSymbols.txt, the suppression baseline and tools/dev-cli/Directory.Build.props) are baseline policy. The props change removes the IL2026 and IL3050 suppressions, which tightens the check. The local bin/dev binary is timestamped after that edit, which suggests the dev CLI still compiles with it.

Conclusion: no bugs or suggestions, and one out-of-scope nit marked wontfix.
