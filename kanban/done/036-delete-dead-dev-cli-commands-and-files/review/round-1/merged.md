# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7bb5b755e71b75e5efe0bf5960f10e80f1163032..e378d634a09c216077f46163e3cc5184b5880fb5
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: nit — Status: open

- Axis: general
- Location: tools/dev-cli/global-usings.cs:8

Opportunity. One of the unneeded global usings the card names is still there. RR-dev-cli-07 says to delete "those using lines" at global-usings.cs:8-18. The change removed ten of the eleven and kept `global using System.Diagnostics;` (old line 14). The checklist item is ticked and work.md gives no reason for keeping it. Trigger (produced): the file as committed. A search of tools/dev-cli and of the TimeWarp.Nuru.DevCli 4.0.0-beta.28 sources that its props file compiles (content/any/endpoints and content/any/services) found no unqualified use of a System.Diagnostics type; dev-audit-runner.cs:70,72 and attestation-verifier.cs:146 write the full name. The package's test and benchmark files do use Stopwatch unqualified, but the props file does not compile them. Impact: a dead line stays and the finding is only partly fixed; behavior is not affected. Fix: delete line 8, then run self-install, which compiles the dev CLI. If that fails because generated code needs the using, keep the line and record the reason in work.md. I did not compile without the line. Recurrence: none proposed for a single line.

## Reviewer summary

Round 1 review of task 036 at e378d63: one open nit, so a one-line fix pass is needed. Everything else matches the card.

What is right:
- `dev build` no longer has `--clean` or `CleanAsync`, and nothing outside kanban still refers to them.
- The dead `tools/dev-cli/source/Directory.Build.props` and the stray prompt file at the repository root are gone.
- `verify-samples` now prints "No samples in this repository". That is the fallback the card asks for until a ganda release contains task 915. The newest GitHub release is still v1.0.0-beta.39 from 2026-11-29, which is older than that change.

What is open (M1): `global using System.Diagnostics;` is still in `global-usings.cs`. The card's line range covers it, and I found no code compiled into the dev CLI that needs it. The implementer's record gives no reason for keeping it.

Checks: I did not run a build, test or audit. The recorded results cover the change: self-install passed, the Release build had 0 warnings and 0 errors, the smoke commands passed, and the audit had 47 passed and 0 failed. I ran the already installed `./bin/dev verify-samples` once and it printed the expected line. The goal restatement matches the task, so there is no misread to record. I added the round 1 review status to `work.md`.

Follow-up: deleting `verify-samples-command.cs` and adding the audit opt-out is deferred, as the card allows. No open card in this repository tracks it. It is recorded only in the file's Design region and in the `work.md` notes. Timewarp-ganda task 944 covers the audit and scaffold side.

## Reviewer detail

fix pass needed for open findings M1
