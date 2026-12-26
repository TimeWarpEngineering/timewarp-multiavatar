# Use the shared release pipeline and delete the local copy

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 038
- TimeWarpEngineering/timewarp-nuru#647

This waits for the next release of `TimeWarp.Nuru.DevCli`, which has the shared release pipeline (TimeWarpEngineering/timewarp-nuru#647). Steven decides about releases.

## Checklist

- [ ] **RR-dev-cli-01:** Release pipeline is a hand-kept copy of code in 14 org repos, and the copies enforce different gates.
- [ ] **RR-dev-cli-04:** A break-glass release can publish a version that has no tag (constructed).

## What to do

- **TimeWarpEngineering/timewarp-nuru#647, timewarp-nuru:** one tested service in DevCli that runs the release steps and returns a closed outcome. Each
  repository passes in its package set, whether it has symbol packages, and whether to notify the site.
- **Decide in TimeWarpEngineering/timewarp-nuru#647:** should a release with no tag be refused? RR-dev-cli-04 recommends yes for this repository, which
  ships one package. The `tw-release` skill describes resuming an untagged partial publish, so repositories with
  several packages may need the opposite.
- **task 039, here:** take the DevCli release, then delete `workflow-command.release.cs` and
  `workflow-command.release-gates.cs` (685 lines).
- 13 other org repositories carry a copy. Moving them is outside this review.

## Findings

### RR-dev-cli-01

- **Where:** `endpoints/workflow-command.release.cs:21-437`, `endpoints/workflow-command.release-gates.cs:15-246`,
  `endpoints/workflow-command.release.cs:277-318`
- **Fix:** move the pipeline into `TimeWarp.Nuru.DevCli` as one tested service that returns a closed outcome.
  Pass in what differs per repo: package set, symbol packages, and whether to notify the site. Then delete both
  files here. The work belongs in timewarp-nuru; this repository only takes the package bump and the deletion.

### RR-dev-cli-04

- **Where:** `endpoints/workflow-command.release.cs:64-66`, Design region
  `endpoints/workflow-command.release.cs:10-12`
- **Fix:** treat `NoTag` as a refusal that says to run `dev release`. If RR-dev-cli-01 is accepted, make this
  choice in the shared pipeline.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T13 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
