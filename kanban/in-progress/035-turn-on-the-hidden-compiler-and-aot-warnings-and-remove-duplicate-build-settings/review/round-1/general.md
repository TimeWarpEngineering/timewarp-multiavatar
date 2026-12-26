# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 41207bcd01e4999b564b65f74d395f2afb224bbb..9ea12b972b2a6c14a41a19c0b06de559b960b4fb
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: Directory.Packages.props:11

Opportunity. The recorded validation does not cover the committed package pins. Trigger (produced): the commit bumps TimeWarp.Nuru and Nuru.DevCli to beta.31, Amuru and Amuru.Tools to beta.18, Build.Tasks to 2.0.1-beta.5 and Jaribu.TestingPlatform to beta.27. The pin file was last written at 02:36:31, but the solution was last restored and built at 02:35:49 to 02:35:52. tests/timewarp-multiavatar-tests/obj/project.assets.json still resolves Build.Tasks beta.4 and Jaribu.TestingPlatform beta.25. Results does not mention the bumps, and it says no targeted test run applies although the test platform package changed. Impact: the claim that ./bin/dev build passed with zero warnings describes the old pins, so nothing recorded shows that the library and tests build and pass on the committed ones. Only bin/dev was rebuilt afterwards (02:37:52). Fix: keep the bumps, rerun ./bin/dev build and ./bin/dev test on the current tree, then update Results and How to validate with those outcomes and one line naming the bumps from ganda repo audit --fix. Recurrence: run the audit fix before the final build and test, so the record describes the committed tree.

## Reviewer notes

Reviewed the full branch diff against the task card, the implementer restatement and the task 028 findings RR-library-06, RR-build-ci-05, RR-dev-cli-05 and RR-build-ci-09.

Correctness: central package management stays on through Directory.Packages.props. Authors and RepositoryUrl still come from source/Directory.Build.props, whose values already won. The BannedApiAnalyzers asset settings remain on the reference. IsAotCompatible is set on the library project, and the library's only JSON call uses generated type metadata. Both license lines are untouched, as the card requires.

Suppressions: the dev CLI list drops from 15 ids to CA1515, CA1849 and CA2007. The work.md notes record how often each fired with the list empty. The CA1849 reason matches the synchronous terminal writes in the local endpoints. IL2104 and IL3053 are no longer suppressed. CA1303 was removed because the implementer recorded that it no longer fires. The suppression baseline shrinks to match, so no check was silenced or weakened.

Record: the self-install, property evaluation and audit entries cover the settings changes. The Release build entry predates the package pin bumps in the same commit, and the bumps are not mentioned (M1). Conclusion: the code change is sound, and the record needs one refresh.
