# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 45934489f96c25665748d41cfe4bf06134f9202e..ce232ea68390220ee99914e425169d897c4f1911
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: tools/dev-cli/endpoints/workflow-command.release-gates.cs:128

Opportunity. Amuru beta.19 with validation off reports a missing executable as a result (NotFound = true, ExitCode -1) instead of throwing Win32Exception, so the old handlers no longer saw a missing gh and the release gate lost its 'install gh' guidance. Fixed in 94c83ed: LocateCiRunAsync deletes the try/catch and returns GhUnavailable when runListCommandOutput.NotFound is true, before the ExitCode check. NotifySoftwareSiteAsync (workflow-command.release.cs:394) deletes its try/catch and assigns exitCode directly. Confirmed by reading the decompiled beta.19 capture and run paths; the recorded smoke test returned GhUnavailable without gh and GhFailed with a failing stub.

## Reviewer notes

Reviewed the delta since round 1 (4593448..ce232ea). Its product changes are limited to workflow-command.release-gates.cs and workflow-command.release.cs. M1 is fixed at both sites. In the decompiled Amuru beta.19, CaptureAsync and RunAsync both go through ExecuteCliAsync and FinishCli, which turn a missing program into NotFound with exit code -1 when validation is off, and both gh calls set WithNoValidation. The NotFound check comes before the generic exit code check, so GhUnavailable and GhFailed stay distinct. Site notification stays non-fatal for a missing gh. No other Win32Exception handler remains in tools/dev-cli. The recorded results cover the fix with a build and a two-case smoke test of the compiled method. The full test suite is left to CI. No new findings.
