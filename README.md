[![Nuget](https://img.shields.io/nuget/v/Mehedi.Application.SharedKernel)](https://www.nuget.org/packages/Mehedi.Application.SharedKernel/)
[![Nuget](https://img.shields.io/nuget/dt/Mehedi.Application.SharedKernel)](https://www.nuget.org/packages/Mehedi.Application.SharedKernel/)

# Mehedi.Application.SharedKernel
Some useful base classes and interfaces, mainly used with the Application layer inside CleanArchitecture template. Also, a template to make your own Application layer SharedKernel nuget package.

## Technologies
- .NET 8 and .NET 10 (multi-targeted)
- C#
- Mehedi.Mediator
- xUnit

## Prerequisites
- Mehedi.Mediator (>= 1.0.0)
- Microsoft.Extensions.Logging.Abstractions (>= 8.0.3)
- Newtonsoft.Json (>= 13.0.3)
- Mehedi.Core.SharedKernel (>= 2.0.0)

## Build and test
```
dotnet build Mehedi.Application.SharedKernel.slnx -c Release
dotnet test Mehedi.Application.SharedKernel.slnx -c Release
```
The build runs the .NET analyzers and SonarAnalyzer (SonarQube C# rules); any warning fails it.

## Packaging
```
dotnet pack src/Mehedi.Application.SharedKernel -c Release -o artifacts
```
One package contains both `lib/net8.0` and `lib/net10.0`.

## Releasing
Push a version tag; the `Publish to NuGet` workflow tests, packs and publishes that version:
```
git tag v2.0.0
git push origin v2.0.0
```

## References
- [Ardalis.SharedKernel](https://github.com/ardalis/Ardalis.SharedKernel)
- [Clean Architecture Solution Template](https://github.com/jasontaylordev/CleanArchitecture)
- [ASP.NET Core C# CQRS Event Sourcing, REST API, DDD, SOLID Principles and Clean Architecture](https://github.com/jeangatto/ASP.NET-Core-Clean-Architecture-CQRS-Event-Sourcing)
