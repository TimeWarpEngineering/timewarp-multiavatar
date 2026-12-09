# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** `task/020-move-release-workflow-to-the-promote-only-pipeline` vs `master`:
`.github/workflows/workflow.yml`, `tools/dev-cli/endpoints/workflow-command.cs`,
`workflow-command.release.cs`, `workflow-command.release-gates.cs`,
`documentation/developer/guides/releasing.md`, and the task `## Results` record.

## Summary

The change splits `workflow.yml` into a `ci` job (push, pull request, dispatch `mode=merge`) and a
`release` job (release event, confirmed break-glass dispatch, probe). The release job no longer
restores, builds, or packs. It runs `dev workflow --mode release`, which ports the
`timewarp-terminal` promotion pipeline (tag gate, tag pin, ancestor-of-master, check-version,
locate-run, download `Packages-*`, verify names, isolated push with the OIDC key) and adds the
ganda attestation gate as `timewarp-nuru` does. Risk is low: the workflow and the dev-cli code are
a near line-for-line port of the sibling (only the snupkg handling is dropped, which matches this
repo's single nupkg and no symbol package). No issues found.

## What was checked

- **Goal restatement vs task.** The restatement matches every requirement (promote, no
  rebuild, probe, break-glass with `confirm=release` pinned to the tag, `workflow.yml` name kept,
  releasing guide, no release cut). No misread.
- **No rebuild at release.** The `ci` job's `if` excludes `release` and any dispatch mode other
  than `merge`. The `release` job has no restore, build, or pack step. `ResolveProjectVersionAsync`
  runs `dotnet msbuild -getProperty:Version` (evaluation only, no build). Compiling
  `tools/dev-cli/dev.cs` is the dev tool, not the product.
- **Artifact source.** `GeneratePackageOnBuild` is Release-only and `PackageOutputPath` is the
  packages directory (`source/Directory.Build.props:9-16`), so `Build (CI)` produces
  `artifacts/packages/TimeWarp.Multiavatar.<Version>.nupkg`; `Test` uses `--no-build`, so the
  uploaded bytes are the built bytes.
- **Break-glass and probe.** NuGet login, rebuild-token mint, and `Run release pipeline` are all
  gated on `release` or `mode=release && confirm=release`; a wrong confirm fails at the validation
  step before login. Probe only logs in. A plain dispatch (`merge`) builds and tests and does not
  publish. Tag pin and ancestor check still apply to break-glass.
- **Permissions.** `id-token: write` moved from `ci` to `release`. `actions: write` on `ci`
  matches `timewarp-terminal` (keep-last-two prune). `release` has `actions: read` and
  `packages: read`.
- **Attestation in Actions.** `AttestationVerifyRunner` (TimeWarp.Nuru.DevCli 4.0.0-beta.21
  content) does a best-effort `git fetch origin +refs/notes/ganda-audit:…`, so the default
  `actions/checkout` refspec not carrying notes does not break the gate. `.timewarp/dev.jsonc`
  has no `attestation.mode`, so release requires a valid note, as the guide says.
- **Stale references.** No remaining `mode=dry` / `nupkgs/` reference outside kanban.
- **Docs.** `releasing.md` matches the workflow and the code (version SSOT, upload retention,
  six steps, break-glass, probe, tokens, feeds, attestation remedy).
- **Recorded gates.** `## Results` records `./bin/dev build` passing, a local
  `workflow --mode release` refusing at the tag pin before any restore/build/pack, and a
  successful probe run (actions run 48338551092). No tests touch `WorkflowCommand`; CI runs the
  suite on the PR. The full promote path cannot be exercised before a real release; the task
  says so and keeps the post-merge `dev release --dry-run` item open. That record covers the change.

## Considered and not raised

- Push has no paths filter while `timewarp-terminal` uses an allowlist, so every kanban land on
  master uploads a `Packages-*` artifact and runs the keep-last-two prune. A release artifact
  could be pruned only if two more green master runs finish between `dev release` tagging and the
  release job's download (minutes). The guide already documents the `gh run rerun` + break-glass
  resume. Not worth a fix pass.

## Issues

None.
