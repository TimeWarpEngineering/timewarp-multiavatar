# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 41207bcd01e4999b564b65f74d395f2afb224bbb..9ea12b972b2a6c14a41a19c0b06de559b960b4fb
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: Directory.Packages.props:11

Opportunity. The recorded validation does not cover the committed package pins. Trigger (produced): the commit bumps TimeWarp.Nuru and Nuru.DevCli to beta.31, Amuru and Amuru.Tools to beta.18, Build.Tasks to 2.0.1-beta.5 and Jaribu.TestingPlatform to beta.27. The pin file was last written at 02:36:31, but the solution was last restored and built at 02:35:49 to 02:35:52. tests/timewarp-multiavatar-tests/obj/project.assets.json still resolves Build.Tasks beta.4 and Jaribu.TestingPlatform beta.25. Results does not mention the bumps, and it says no targeted test run applies although the test platform package changed. Impact: the claim that ./bin/dev build passed with zero warnings describes the old pins, so nothing recorded shows that the library and tests build and pass on the committed ones. Only bin/dev was rebuilt afterwards (02:37:52). Fix: keep the bumps, rerun ./bin/dev build and ./bin/dev test on the current tree, then update Results and How to validate with those outcomes and one line naming the bumps from ganda repo audit --fix. Recurrence: run the audit fix before the final build and test, so the record describes the committed tree.

## Reviewer summary

I reviewed task 035 at 9ea12b9 against the task card and the original repository review (task 028). The implementer's goal restatement matches the card, so there is no misread to record.

The settings changes are correct. The library sets IsAotCompatible. WarningLevel, the second central-package switch, EnableNETAnalyzers, the root Authors and RepositoryUrl, the version-side asset settings and documentation/.gitkeep are gone. source/Directory.Build.props still supplies the package metadata, and both license lines remain. The dev CLI NoWarn list went from 15 ids to three, each with a reason, and the suppression baseline matches.

One suggestion is open (M1). `ganda repo audit --fix` policy accepts the package pin bumps in Directory.Packages.props, so the bumps are not the problem. The record is: Results never mentions them, and the recorded Release build ran before them. The files on disk show the solution was last restored and built with TimeWarp.Build.Tasks beta.4 and Jaribu.TestingPlatform beta.25. The commit pins beta.5 and beta.27. bin/dev was rebuilt after the bump, but the library and test projects were not, and no test run is recorded with the new test platform.

I ran no build, test or audit; I only read the diff, build output timestamps, project.assets.json and the walk logs. No pull request or CI run exists for this branch yet. I added a short Review note to Results in work.md and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1
