## Session

- 2026-12-27 · implementer-codex · task 038
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:00:27Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 37e659b4-d0aa-40cf-8629-f5bfa6bd81b3, max-turns 80, artifacts verdict.json — 2026-12-26T19:01:44Z

## Goal (implementer restatement)

- Correct the releasing guide and two Design sentences (RR-dev-cli-08).
- Check that each place still looks as described before changing it.
- Do open task 022, which covers `releasing.md:18-19` and `:25-28`.
- Rewrite the guide's bump step (first product walk after a release carries it).
- Do not file or walk a bump-only task.
- A stable version, a major/minor move, or a prerelease that is not `-beta.N` is still a deliberate bump.
- A kanban-only walk does not bump. Until a product walk merges, `dev release` refuses the already-tagged version.
- Keep the attested-bump / no-hand-commits rule.
- Reword the version-typed-once line and bump remedies.
- Point at timewarp-ganda task 827 and `released-version.md`.
- Correct `workflow-command.cs:7-9` (the attestation is checked in step 1, not in verify).
- Correct `workflow-command.release.cs:5` (the push is the sixth step).
- Add the two Design sentences to task 022 and close it as done by this task.
- Change only what this card names. Stop before a release.

## Spec corrections

- Task 022 says “current `1.0.0-beta.18`”. The latest local release tag is `v1.0.0-beta.20` and source/Directory.Build.props now has `1.0.0-beta.21`. Use that transition as an example.

## Review

- Round 1: Done

## Notes

All four passages still matched the review. The handler calls RunAttestationGateAsync before step 2, VerifyPackageSet in step 5 and PushPackagesAsync in step 6.

## Results

The release guide now explains when the first product walk increments a tagged beta, which version changes need an explicit task, and how the walk attests the bump. The workflow comments place attestation in step 1, package verification in step 5 and the NuGet push in step 6. This completes task 022 without changing release behavior.

### How to validate

- **Smoke** — Compare the guide with the linked timewarp-ganda rule and follow the step banners in `RunReleaseWorkflowAsync`.
- **Expect** — A tagged beta advances on the first product walk. Kanban-only walks leave it alone. The handler checks attestation before step 2, verifies package names in step 5 and pushes in step 6 before requesting a site rebuild.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded.
- `./bin/dev build` passed with zero warnings and zero errors.
- No targeted tests applied. A comparison with HEAD confirmed only comments changed in C#, and a source-order check passed for the release calls.
- `ganda repo audit --fix` passed with 47 checks passing and zero failures. Two advisories remain outside this task. The package project URL returned HTTP 404 and the `_Imports.cs` pattern in `.editorconfig` matched no files.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit `5c5d803`: 0 findings (0 bug, 0 suggestion, 0 nit).
- Disposition: `clean`. The implementer restatement matches this card and task 022.
- Review files: `review/review-framework.md` and `review/round-1/`.
