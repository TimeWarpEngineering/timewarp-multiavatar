# Work — task 024

## Goal (implementer restatement)

- Goal: Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2.
- Read the spec blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`; when it cannot be read, end Blocked.
- Save the pinned procedure script (`tools-timewarp-path-migration.sh`) outside the checkout; run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the Allowed updates edits, one commit, then post-checks Q1 to Q9; record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a stopping `paths-ignore` filter, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind and its result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json` and `.timewarp/region-annotations-baseline.json` are all missing.
- Recheck first: test those conditions in the claimed worktree before changing anything.

## Review

- Round 1: Done

## Notes

- Recheck first: at claim, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc` and `.timewarp/suppression-baseline.json` were tracked, so the change was still needed.
- `work.md` was kept outside the checkout while `ttp apply` ran (it refuses an untracked file) and was committed after the migration commit, so the migration commit holds only the moves and the allowed edits.
- My first P5 probe script ran `git config core.hooksPath /dev/null` in its scratch worktree, which wrote the shared repository config. It was restored to `.githooks` (the value before) at once, the script was fixed to pass `-c core.hooksPath=/dev/null` per commit only, and `core.hooksPath` was `.githooks` after every later probe.
- Git hooks (`.githooks/`), `core.hooksPath`, the `.gitignore` entry `/.timewarp/signals/` and the `[ganda.audit]` section of `.editorconfig` are unchanged.

## Results

Moved this repository's three tracked TimeWarp tool files from `.timewarp/` to their ADR-0015 canonical paths with `git mv`, bytes and mode unchanged: `.timewarp/dev.jsonc` to `.tools/timewarp/dev-cli/dev.jsonc`, `.timewarp/ganda.jsonc` to `.tools/timewarp/ganda/ganda.jsonc`, and `.timewarp/suppression-baseline.json` to `.tools/timewarp/ganda/audit/suppression-baseline.json`. The line-cap, source-comments and region-annotations baselines were never tracked here. The same commit replaces the moved `dev.jsonc` path in three prose lines of `documentation/developer/guides/releasing.md` and in one code comment in `tools/dev-cli/endpoints/workflow-command.cs`, the only edits the spec's Allowed updates table permits for this repository. No key, value or baseline entry changed; no package bump and no release. Follows the tools-timewarp-paths migration spec revision 2 (timewarp-flow blob `cfcfe8af`, procedure blob `0e503cd4`).

### How to validate

Smoke:

- `git show --stat --summary 355644d` lists three renames at 100% and two prose/comment edits.
- `ganda config repo check-version` from the root and from `source/` prints `Config file: .../.tools/timewarp/ganda/ganda.jsonc`.
- `ganda repo audit --verbose` reports `analyzer-suppressions` PASS with 39 suppressions, none above the baseline.
- Append `#pragma warning disable CA1822` to any tracked `.cs` file and rerun the audit, then `git checkout -- <file>`.

Expect:

- `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc` and `.timewarp/suppression-baseline.json` are gone; the canonical files keep blobs `6191096a`, `ebb684f5` and `20d3905b`.
- The CA1822 probe fails `analyzer-suppressions` and names `.tools/timewarp/ganda/audit/suppression-baseline.json`.
- A pull request that changes `readme.md` still classifies `decision: build` (the moved `dev.jsonc` is read).

### Gates

- `./bin/dev build`: pass (0 warnings, 0 errors).
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: pass (the dev-cli comment edit compiles; run once after changing `tools/dev-cli/`).
- Test files: none. The change adds or edits no test file; the only code edit is a comment in `WorkflowCommand`, and no file under `tests/` names `WorkflowCommand`.
- `ganda repo audit --fix`: pass (45 passed, 0 failed, 0 warnings). Its fix wrote the ignored `.vscode/` window-icon files, so it left no tracked change to commit.

### Migration evidence

```text
Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161
Plan:
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: legacy-only => move
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: missing => none
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
Apply: result: moved 3, removed 0 identical legacy copies (exit 0)
Checks:
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; merge-base --is-ancestor 23859d8d exit 0
- P2 ran: Directory.Packages.props:19 TimeWarp.Nuru.DevCli 4.0.0-beta.26
- P3 ran: origin/HEAD tracks .timewarp/dev.jsonc 100644 6191096ac6170a71bf724391e4220fa2112bef73, .timewarp/ganda.jsonc 100644 ebb684f56db3948bf66b641d2b33feb774acc24e, .timewarp/suppression-baseline.json 100644 20d3905bcad9d8f3d928e7de5da22119bfe1af08; nothing under .tools
- P4 ran: root and source/ both print Config file: .timewarp/ganda.jsonc (legacy-only), strategy not set (git-tag), packages not set; no conflict warning
- P5 ran: scratch worktree at 6ce4b02, root and source/: readme.md pull_request decision: build ("Build path changed: readme.md"); kanban-only pull_request decision: skip; kanban-only push decision: build; no conflict warning, no could not be read
- P6 ran: ganda repo audit --verbose passes (43 passed, 0 failed, 1 warning vscode-window-icon); analyzer-suppressions 39, none above the baseline; source-file-line-cap PASS (no line-cap baseline); source-comments SKIP (off); region-annotations PASS
- P7 ran: ttp refs: documentation/developer/guides/releasing.md:43, :75, :145 and tools/dev-cli/endpoints/workflow-command.cs:16 name .timewarp/dev.jsonc; nothing names .tools/
- P8 ran: ttp triggers exit 0; workflow.yml push and pull_request run for every legacy path (no-filter)
- P9 source review: releasing.md:43, :75, :145 prose (replace); workflow-command.cs:16 code comment (replace); no code, test, build item or script reads a legacy path; dev.jsonc buildPaths name neither namespace; no workflow filter to widen; ganda.jsonc declares no worktree.onCreate
- Q1 ran: ttp check: three canonical files keep mode 100644 and their origin/HEAD blobs; check: pass
- Q2 ran: git diff -M --stat origin/HEAD...HEAD: three renames at 100%, releasing.md 6 +-3, workflow-command.cs 2 +-1, plus the task's kanban task.md from the claim commits; the migration commit 355644d alone holds only the three renames and the two allowed edits
- Q3 ran: root and source/ print Config file: .tools/timewarp/ganda/ganda.jsonc, same strategy and packages as P4; no conflict warning
- Q4 ran: scratch worktree at 355644d, root and source/: the same decisions as P5 (readme.md build, kanban-only pull_request skip, kanban-only push build); no conflict warning
- Q5 ran: Q3 and Q4 in the claimed linked worktree, root and source/; Q3 in git clone --no-local of the branch at 355644d prints Config file: .tools/timewarp/ganda/ganda.jsonc from root and source/; clone removed
- Q6 ran: ganda repo audit --verbose passes (44 passed, 0 failed, 1 warning vscode-window-icon; dev-audit now runs instead of skipping because the diff has build paths); analyzer-suppressions 39, line-cap PASS, source-comments SKIP, region-annotations PASS, equal to P6; CA1822 probe in source/timewarp-multiavatar/global-usings.cs fails analyzer-suppressions naming .tools/timewarp/ganda/audit/suppression-baseline.json; reverted, git status clean
- Q7 ran: base 6ce4b02 to an apply-only commit: pull_request decision: build ("Build path changed: .timewarp/dev.jsonc"), push decision: build; 355644d to a probe changing only .tools/timewarp/ganda/ganda.jsonc: pull_request decision: build ("Build path changed: .tools/timewarp/ganda/ganda.jsonc")
- Q8 ran: ttp triggers exit 0; workflow.yml push and pull_request run for every canonical path, legacy decisions equal P8
- Q9 n/a: ganda.jsonc declares no worktree.onCreate
- Q10 host: see the walk's audit and the pull request checks
- Q11 after merge: Flow 273
```

### Review disposition

Round 1 was clean at `077493d953e6f1cd5e8c541fd9f42ddf7838d92a` (general, effort 1). Zero bugs, suggestions or nits. Zero open, fixed or wontfix findings. The goal matches the task. All three moves preserve blobs and modes, and the four path substitutions match the allowed updates. The recorded discovery, classifier and suppression checks cover the migration. Q10 belongs to the host and Q11 follows merge.

See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 560c3544-0ce9-46e0-87f0-5e38b749ef7b, max-turns 500, Done — 2026-12-21T09:07:20Z
- Review round 1 — Codex general reviewer, session 01a297db-5895-7f23-a4c3-466b0510c896, uncapped, effort 1. Reference search assisted by gpt-6-luna.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T09:08:31Z
