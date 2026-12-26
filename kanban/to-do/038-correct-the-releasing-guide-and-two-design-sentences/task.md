# Correct the releasing guide and two Design sentences

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-dev-cli-08:** Documentation drift: releasing guide version bump (open task 022) and two Design sentences.

## What to do

- Do open task 022, which covers `releasing.md:18-19` and `:25-28`.
- In the same change, correct `workflow-command.cs:7-9` (the attestation is checked in step 1, not in verify) and
  `workflow-command.release.cs:5` (the push is the sixth step).
- Task 022 does not mention the two Design sentences. Add them to it rather than filing a second task.

## Findings

### RR-dev-cli-08

- **Where:** `documentation/developer/guides/releasing.md:18-19`,
  `documentation/developer/guides/releasing.md:25-28`, `endpoints/workflow-command.cs:7-9`,
  `endpoints/workflow-command.release.cs:5`
- **Fix:** do task 022, and correct the two Design sentences in the same change.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot d6f2ea3ec.
- Change only what this card names. Stop before a release.
- This includes the open task 022. Do its checklist here too, and close it as done by this task.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T11 of the repository review in task 028. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
