# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A class library multi-targeting `net8.0` and `net10.0`, published to NuGet as `Mehedi.Application.SharedKernel`. It provides base types and interfaces for the **Application layer** of Clean Architecture / CQRS projects, built on `Mehedi.Mediator` (MediatR is intentionally not used; do not reintroduce it, and the publish workflow fails if the package depends on it). It depends on `Mehedi.Core.SharedKernel` (domain-layer types such as `IQueryModel`, `BaseDomainEvent`). Consumers implement the interfaces here in their Infrastructure layer.

## Commands

```bash
dotnet build Mehedi.Application.SharedKernel.slnx -c Release   # also runs all analyzers; any warning is an error
dotnet test Mehedi.Application.SharedKernel.slnx -c Release    # runs the tests on net8.0 and net10.0
dotnet test tests/Mehedi.Application.SharedKernel.Tests -c Release -f net10.0 --filter "FullyQualifiedName~ResultTests"   # one class, one TFM
dotnet pack src/Mehedi.Application.SharedKernel -c Release -o artifacts   # one .nupkg (+ .snupkg) with lib/net8.0 and lib/net10.0
```

Building needs the .NET 10 SDK (`global.json`) with the .NET 8 runtime for the net8.0 tests.

## Build setup

- **`Directory.Build.props`** sets for every project: `TargetFrameworks`, nullable, `AnalysisMode=All`, `TreatWarningsAsErrors`, the `SonarAnalyzer.CSharp` analyzer (the SonarQube C# rules), and `VersionPrefix`. Projects outside `src/` are automatically non-packable and get test-friendly `NoWarn`s.
- **`Directory.Packages.props`** — Central Package Management: versions live only here; `.csproj` files use `<PackageReference Include="..." />` with no `Version`. Library dependencies are pinned to the **lowest supported versions** (e.g. `Microsoft.Extensions.Logging.Abstractions` 8.0.3 for both TFMs) so the package never forces consumers to upgrade; Dependabot is told to ignore them.
- **`.editorconfig`** switches off a few analyzer rules (CA1000, CA2225, CA1721, CA1711/S2166, CA1040) only because obeying them would break the published public API; each has its reason beside it. Fix new analyzer findings in code rather than adding to that list.
- Public members need XML doc comments (`GenerateDocumentationFile` makes a missing one a build error). Escape generics in doc text as `Result&lt;T&gt;`.

## Release process

- `.github/workflows/build.yml` builds, tests and packs on every push/PR to `master` (Ubuntu + Windows).
- `.github/workflows/publish.yml` runs only when a `vX.Y.Z` tag is pushed: the version comes from the tag (`-p:Version=`), it tests, packs, checks the package has both TFMs and no MediatR dependency, pushes to nuget.org via trusted publishing (OIDC, `NuGet/login@v1` as user `rabbicse`; no stored API key), and creates a GitHub release. Nothing is committed back.
- Every public member change is a change to a published package: changing or removing members on the interfaces (`IWriteDbContext`, `IReadDbContext`, etc.) breaks downstream implementers, so it needs a major version.

## Architecture

- **Responses/** — Ardalis.Result-style result pattern. `Result<T>` carries `Value`, `ResultStatus`, `Errors`, `ValidationErrors`, `SuccessMessage`, `CorrelationId`, with static factories (`Success`, `Error`, `Invalid`, `NotFound`, `Forbidden`, `Unauthorized`, `Conflict`, `CriticalError`, `Unavailable`) and implicit conversions to/from `T` and from non-generic `Result`. Non-generic `Result` (in `Result.Void.cs`) derives from `Result<Result>`. `IResult` is the non-generic view used to map results to HTTP responses. `PagedResult<T>` + `PagedInfo` for paging. Properties use `System.Text.Json` attributes (`[JsonInclude]`/`[JsonIgnore]`) because setters are protected.
- **Persistence/** — CQRS split: `IWriteDbContext` (relational/EF Core-oriented: `SaveChangesAsync`, `Entities<T>()`, raw SQL and SQL function helpers) and `IReadDbContext` (NoSQL read-model store over `IQueryModel`: upsert, delete, paging, wildcard/fuzzy search; list methods return `(long total, IEnumerable<T>)` tuples).
- **Services/** — `IEventStoreRepository` + `EventStoreEvent` (a `BaseDomainEvent` from Core; `AggregateId` is a `string` since Core 2.0.0) for event sourcing; `ICacheService`.
- **Behaviors/** — `Mehedi.Mediator` `IPipelineBehavior` implementations (`LoggingBehavior` logs each request and its duration via source-generated `LoggerMessage` methods).
- **BackgroundJobs/** — in-process job queue without Hangfire: `AddChannelBackgroundJobs` registers `IBackgroundJobQueue` (bounded `Channel`, in memory: queued jobs are lost on shutdown) and the hosted `BackgroundJobProcessor`, which runs each job in its own DI scope with retries. `EnqueueAsync(IBaseRequest)` queues a mediator command, sent via `ISender.Send(object)`.
- **Extensions/** — helpers (generic type names, assembly scanning, Newtonsoft.Json helpers).

## Conventions

- File-scoped namespaces matching folder (`Mehedi.Application.SharedKernel.<Folder>`), primary constructors, `ArgumentNullException.ThrowIfNull` on public entry points, `ConfigureAwait(false)` in library code.
- Tests are xUnit in `tests/Mehedi.Application.SharedKernel.Tests` and run on both TFMs.
