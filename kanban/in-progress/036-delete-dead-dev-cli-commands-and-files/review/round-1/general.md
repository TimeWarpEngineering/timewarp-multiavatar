# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7bb5b755e71b75e5efe0bf5960f10e80f1163032..e378d634a09c216077f46163e3cc5184b5880fb5
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: open

- Location: tools/dev-cli/global-usings.cs:8

Opportunity. One of the unneeded global usings the card names is still there. RR-dev-cli-07 says to delete "those using lines" at global-usings.cs:8-18. The change removed ten of the eleven and kept `global using System.Diagnostics;` (old line 14). The checklist item is ticked and work.md gives no reason for keeping it. Trigger (produced): the file as committed. A search of tools/dev-cli and of the TimeWarp.Nuru.DevCli 4.0.0-beta.28 sources that its props file compiles (content/any/endpoints and content/any/services) found no unqualified use of a System.Diagnostics type; dev-audit-runner.cs:70,72 and attestation-verifier.cs:146 write the full name. The package's test and benchmark files do use Stopwatch unqualified, but the props file does not compile them. Impact: a dead line stays and the finding is only partly fixed; behavior is not affected. Fix: delete line 8, then run self-install, which compiles the dev CLI. If that fails because generated code needs the using, keep the line and record the reason in work.md. I did not compile without the line. Recurrence: none proposed for a single line.

## Reviewer notes

Reviewed the full diff against origin/master, the card, the goal restatement, the recorded results, the source review's RR-dev-cli-07 entry and T9 recommendation, and the DevCli 4.0.0-beta.28 package sources compiled into the dev CLI.

RR-dev-cli-02: the option, the call and CleanAsync are gone. ExecuteAsync still serves BuildAsync, and no caller of `--clean` remains outside kanban. The shared `dev clean` removes bin and obj directories.

RR-dev-cli-03: the fallback text matches the card. The fallback is the right branch, because the newest ganda GitHub release (v1.0.0-beta.39, 2026-11-29) is older than the task 915 commit of 2026-12-23. The Purpose and Design regions and the route description now say what the command does. This is not a silenced check: the command no longer claims a verification it did not do, and the card asks for this text.

RR-dev-cli-07: the props file is deleted. ImplicitUsings is on in the root Directory.Build.props and covers the removed common namespaces. System.Text.Json is still used by workflow-command.release-gates.cs. System.Diagnostics was in the card's range and was left in place (M1).

RR-build-ci-04: the prompt file is deleted.

The recorded self-install, Release build, smoke commands and audit cover the change. No tests cover the dev CLI commands and none were changed. No scope creep and no misread. Conclusion: one open nit.
