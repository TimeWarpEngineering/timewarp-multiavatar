# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-multiavatar
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-multiavatar/master (branch master)
- Host task: 028 (kanban/to-do/028-repository-review-of-timewarp-multiavatar)

## Snapshot identity

- Reviewed revision: d6f2ea3ecd218149c437da5b4e4e67297780d066
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/028-repository-review-of-timewarp-multiavatar
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-multiavatar/task-028-repository-review-of-timewarp-multiavatar at 84595d999a46a002b9ab08e71f076c951d8b77a4

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Boundaries

The snapshot is a clean checkout: `git status --porcelain` in the source checkout is empty. Its
`master` has since moved to 84595d9, and `git diff --stat d6f2ea3 HEAD` there shows one file, the
excluded host `task.md`. No finding rests on an uncommitted file.

102 tracked files are outside `kanban/`. Each belongs to exactly one boundary.

| Order | Slug | Paths | Files | Why this risk order |
|-------|------|-------|-------|---------------------|
| 1 | `library` | `source/Directory.Build.props`, `source/timewarp-multiavatar/` except `data/`, `tests/` | 32 | The one shipped package, its public API, and the tests that hold it to upstream output |
| 2 | `dev-cli` | `tools/dev-cli/`, `.tools/timewarp/dev-cli/dev.jsonc`, `documentation/developer/guides/releasing.md` | 12 | Release gates and the NuGet push; no tests cover it |
| 3 | `build-ci` | `.github/`, `.githooks/`, `msbuild/`, `.tools/timewarp/ganda/`, `assets/`, `skills/.gitkeep`, `documentation/.gitkeep`, and the root files (`Directory.*.props`, `.editorconfig`, `BannedSymbols.txt`, `global.json`, the `.slnx`, `readme.md`, `glossary.md`, `.gitignore`, `.envrc`, the `oracle-ci-fix-1-*.prompt.md` file) | 26 | Builds and uploads the bytes that a release promotes |
| 4 | `data` | `source/timewarp-multiavatar/data/` | 32 | Embedded SVG templates and themes; static, and tests load every entry |

Neighbours a reviewer may read: `library` and `data` read each other; `dev-cli` and `build-ci`
read each other (the workflow calls the dev CLI). All may read the two consumers' call sites
named in `inventory.md`.

Out of scope: `kanban/` (108 files) is task history. Reviewers use it only as intent through
`ganda why`. The package cache under `~/.nuget/packages` is evidence about siblings, not code
under review.

## Budgets

Limits are in `state.md`. Four boundary reviews are planned of a limit of 6; the other two are
spare for a second reviewer. Every boundary fits the 40-file limit. Challenge rounds: 2. Debate
iterations: 3 each. Launcher units per run: 24.

Status: complete
