# Coverage

Each boundary reviewer adds the rows for its own boundary.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `kanban/` | none | skipped | Out of scope: task history, used only as intent |
| `source/Directory.Build.props` | library | examined | read in full |
| `source/timewarp-multiavatar/` except `data/` | library | examined | read every file |
| `tests/` except `references/*.svg` | library | examined | read every file |
| `tests/timewarp-multiavatar-tests/references/*.svg` | library | examined | all 10 equal upstream 1.0.7 output; checked in the `data` unit |
| `tools/dev-cli/` | dev-cli | examined | read every file |
| `.tools/timewarp/dev-cli/dev.jsonc` | dev-cli | examined | read in full |
| `documentation/developer/guides/releasing.md` | dev-cli | examined | read in full, compared with the code last |
| `.github/`, `.githooks/`, `msbuild/`, `.tools/timewarp/ganda/` | build-ci | examined | read every file |
| Root files listed for `build-ci` in `scope.md` | build-ci | examined | read in full; the prompt file's log body was skimmed and searched |
| `assets/` | build-ci | sampled | file types and references checked; images not viewed |
| `skills/.gitkeep`, `documentation/.gitkeep` | build-ci | examined | empty files |
| `source/timewarp-multiavatar/data/themes/` | data | examined | read in full; every entry compared with upstream 1.0.7 |
| `source/timewarp-multiavatar/data/svg-templates/` | data | examined | every entry compared with upstream 1.0.7 by script; avatars not viewed as images |
