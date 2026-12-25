# Proposed architecture

- Session: claude-opus-5-6 / 7e833b2f-8b4e-4ea9-b76e-6128f044a1c0
- Compare with the observed diagram in `architecture.md`. Task numbers are from `recommendations.md`.

Only changes that an accepted or revised finding supports are shown. The set of projects stays the same.

## Proposed

```mermaid
graph TD
  Tests[timewarp-multiavatar-tests] -->|E1| Lib[TimeWarp.Multiavatar<br/>no runtime packages]
  Tests -->|E2| Jaribu[TimeWarp.Jaribu.TestingPlatform]
  Dev[dev CLI runfile] -->|E4| Nuru[TimeWarp.Nuru]
  Dev -->|E5| DevCli[TimeWarp.Nuru.DevCli<br/>also owns the release pipeline and test route]
  Dev -->|E6| Amuru[TimeWarp.Amuru]
  Dev -->|E7| Tools[TimeWarp.Amuru.Tools]
  Dev -->|E8| Terminal[TimeWarp.Terminal]
  All[every project] -.->|E9, build only| Gen[TimeWarp.SourceGenerators]
  All -.->|E10, build only| Tasks[TimeWarp.Build.Tasks]
```

## What changes

| Change | Findings | Task |
|--------|----------|------|
| Edge E3, library to `TimeWarp.Terminal`, is removed. The package then has no runtime dependencies. | RR-library-01 | T5 |
| The tests stop using `TimeWarp.Terminal`, which they get only through E1 and E3. | RR-library-01 | T5 |
| The release pipeline moves from this repository into `TimeWarp.Nuru.DevCli`. E5 stays; more code sits behind it. | RR-dev-cli-01 | T12, T13 |
| The local `test` command is replaced by the shared DevCli route, plus a small runner here. | RR-dev-cli-06 | T10 |

Two changes do not show in the diagram:

- **Library API.** The public types become `MultiavatarGenerator`, `HashService`, and the new types for a part
  selection. The loader, theme, and colour types become `internal` (RR-library-03, RR-library-04; T7).
- **CI.** Pull requests and master pushes both run `dev workflow`. Pushes that change only `kanban/` run nothing
  (RR-build-ci-08, RR-x-01; T10, T2).

## Constraints after the change

Numbers are from `architecture.md`. Constraints not listed stay as they are.

| # | Constraint | Machine check today | Machine check proposed |
|---|------------|---------------------|------------------------|
| C3 | Output equals upstream | Tests, for 54 of 288 combinations | Tests, for all 288 (T4) |
| C5 | Library stays friendly to trimming and AOT | None | `IsAotCompatible` (T8) |
| C6 | Unknown theme gives no colours | None | Invalid themes no longer compile (T7) |
| C7 | A release promotes the tested artifact | Runtime gates, no test | The same gates, tested in DevCli (T12) |
| New | The library has no runtime package references | None | A Design line, or a test that reads the package references (T5) |

## Evidence gaps

- **Why the library depends on `TimeWarp.Terminal`:** closed by T5, which removes the edge.
- **Which types are public API:** closed by T7, which names them in a Design line.
- **Whether consumers must be on `net11.0`:** still open. Task 006 tied it to `TimeWarp.Terminal`, so T5 makes it a
  free choice. No task proposes a change.

Status: complete
