# Round 1 — general
**Date:** 2026-12-07
**Scope reviewed:** branch `task/017-adopt-time-warp-source-generators-1-0-0-beta-21` vs `master`. Product diff plus `## Goal (implementer restatement)`, `## Results`, and `### How to validate`.

## Summary

The change pins `TimeWarp.SourceGenerators` at 1.0.0-beta.21 in `Directory.Packages.props` and adds the approved `.editorconfig` block that sets TWA0023, TWA0053 and TWA0054 to `none`, each line naming task 018. The block matches the task text, sits in the `[*.cs]` section, and is the only severity line for each of those three rules. No source file was edited to clear those rules.

beta.21 also reported TW0007 on the file-level `using System.Text.Json.Serialization;` in `json-serializer-context.cs`. That using now lives in `global-usings.cs`, which is what `dotnet_diagnostic.TW0007.filename = global-usings.cs` already required. `JsonSerializable` and `JsonSerializerContext` still resolve through that global using. The two `EmbeddedResources_Load_Given_` tests load parts and themes through `MultiavatarJsonContext`, and the recorded run is 2 passed, 0 failed, which matches the two methods in that class. The goal restatement matches the original task. The audit checkbox stays open for the host audit node. Risk is low.

## Issues

None.
