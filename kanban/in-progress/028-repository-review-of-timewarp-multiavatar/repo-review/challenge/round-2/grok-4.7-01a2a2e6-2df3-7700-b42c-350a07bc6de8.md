# Challenge round 2

- Challenger: grok-4.7 / 01a2a2e6-2df3-7700-b42c-350a07bc6de8
- Profile: reviewer-grok
- Independence: `same model, fresh context` (degraded) for both findings. Round 1 revised them in grok-4.7 session 01a2a2d7-f097-7331-a559-85914abe6353. This session did not raise or revise them. No other model was the assigned challenger.
- Scope: the two round-1 revisions only (`RR-library-05`, `RR-x-01`). No misses. Claims under test are the round-1 corrected claims, not the frozen boundary text.
- Method: read-only. No build, test, or audit. Cited source in the snapshot checkout was read again. The published `TimeWarp.Multiavatar` 1.0.0-beta.20 assembly was searched for manifest name spellings. DevCli 4.0.0-beta.28 `release-guard.cs`, `release-command.cs`, `release-command.guards.cs`, and `ci-run-promotion.cs` were read again. `WorkflowFileCheck` was read from timewarp-ganda `master`. Coverage rows do not change: every cited path was already `examined`.

Result: 1 Uphold (`RR-library-05`), 1 Revise (`RR-x-01`). Round 2 is the last challenge round. The `RR-x-01` revision goes to disposition as written.

## RR-library-05

- **Independence:** same model, fresh context (degraded)
- **Verdict:** Uphold
- **Code:** `part-templates.cs:27-39` filters `.data.svg-templates.` first and uses `.data.svg_templates.` only when that list is empty. The beta.20 assembly contains the contiguous spelling `svg_templates` and `00-robo`, and it does not contain the contiguous spellings `svg-templates` or `00_robo`. Manifest names are stored as UTF-8; the C# literals are UTF-16, so a contiguous match is the resource name. The first filter matches nothing. The fallback loads the templates, and `Split` plus `Contains('-')` still finds `00-robo` (`part-templates.cs:50-51`). `themes` has no hyphen, and `theme-service.cs:27-29` matches `TimeWarp.Multiavatar.data.themes.` directly; the same assembly contains `data.themes`. The Design example at `part-templates.cs:6` shows `svg-templates`, which the assembly does not contain. The csproj embeds `data\**\*.json` with no `LogicalName` (`timewarp-multiavatar.csproj:17`). Both loops skip a null stream and a null deserialize (`part-templates.cs:54-62`, `theme-service.cs:44-53`).
- **Disproof:** the fallback is why avatars work today. Deleting it and leaving the hyphen filter would match nothing and throw at the empty-list check (`part-templates.cs:42-46`). That part of the revision holds. Merging the 32 files into one document would also remove the dead filter, and it is the larger fix synthesis left open. It is a new schema for strings that do not change output. A regeneration from the pinned upstream package writes the 32 files the data review compared, and the load test already fails a missing pair (`embedded-resources.load.cs:20-51`). The smaller fix is the one that removes the footgun.
- **Remedy:** the round-1 corrected claim stands. Keep the 32 files. One internal loader, prefix `svg_templates` for templates and `themes` for themes, throw when a stream or a parse is null, delete the hyphen branch, and correct the Design example.

## RR-x-01

- **Independence:** same model, fresh context (degraded)
- **Verdict:** Revise
- **Code:** `workflow.yml:11-13` has no `paths` filter on `push`. A push to `master` runs restore, Release build, test, and, on success, uploads `Packages-*` with `retention-days: 7` (`workflow.yml:75-116`). `SelectReleaseTarget` returns the first commit whose `SuccessfulRunId` is set, before it looks at paths (`release-guard.cs:229-232`). It walks past a commit only when that id is missing and `FindShippingPath` finds nothing outside `kanban/` (`release-guard.cs:110`, `release-guard.cs:234-240`). `SuccessfulRunId` is set only for a run with a live `Packages-*` artifact (`ci-run-promotion.cs:160-171`, called from `release-command.guards.cs:362-376`). A kanban-only commit that just went green is the release target. The tag is created at that target sha (`release-command.cs:329`). `WorkflowFileCheck` rejects a `paths` filter on `pull_request` and allows one on `push` (timewarp-ganda `master` `source/timewarp-ganda-audit/checks/workflow-file-check.cs:41-42`).
- **Disproof:** the round-1 reading of the walker holds, and so does `paths-ignore: ['kanban/**']` on `push` only. Those commits then have no run, the walker skips them, and the tag lands on the product commit, which is the case the DevCli comment describes (`release-guard.cs:58-66`). `releasing.md:45-47` matches that case and can stay. `workflow.yml:7-9` and `releasing.md:38` describe a push with no filter, so both need an edit once the filter exists. The cost sentence that adds the keep-last-2 prune (`RR-build-ci-01`) does not hold. The target is the newest commit with a live `Packages-*` artifact, and the prune keeps the newest artifacts (`ci-run-promotion.cs:35`, `workflow.yml:118-167`), so it does not drop the artifact this release promotes. Two later shipping pushes become the newer target; they do not leave this release pointing at a pruned run. The 7-day retention is the cost that remains: after seven days of only `kanban/` pushes, that artifact expires and the release needs a rerun. "Package bytes" was not compared. The packed inputs are unchanged, because a `kanban/`-only diff fails `FindShippingPath`. The "28 of 32 commits" count and the 55-second average stay unmeasured.
- **Remedy:** ignore only `kanban/**` on `push`. Update the workflow comment and `releasing.md:38`. Leave lines 45-47. State the 7-day expiry as the cost. Leave the keep-last-2 race on its own finding.
- **Corrected claim:** Every kanban-only push to `master` runs the full ci job and, on success, uploads a package. `SelectReleaseTarget` uses that run, because the commit has a live `Packages-*` artifact; it does not skip it. The packed inputs did not change. Ignore only `kanban/**` on `push`, and correct `workflow.yml:7-9` and `releasing.md:38`. Leave `releasing.md:45-47`. The cost is a rerun when the last non-kanban artifact is older than its 7-day retention.

## Misses

No miss was in scope. Round 2 covered only the two revisions.

Status: complete
