# dotnet-11-samples

Small, runnable samples for features in .NET 11 and C# 15. Each sample lives in its own folder with its own README, and everything here was built and run on .NET SDK 11.0.100.

## Samples

| Folder | What it shows |
|---|---|
| [unions](unions) | C# 15 union types: declaring one, an exhaustive `switch`, the missing-case warning, and JSON serialization and deserialization. |
| [older-approaches](older-approaches) | The "before" for unions: nullable returns, exceptions and status fields, and what the compiler and runtime do when a caller ignores an outcome. |
| [unions-across-the-wire](unions-across-the-wire) | A Minimal API that returns unions, reads them from JSON bodies, uses a type classifier when the cases are ambiguous, and shows the generated OpenAPI `anyOf`. |
| [async-validation](async-validation) | Async validation in a Minimal API: an async property rule, an async object rule, and an async options check that stops the app starting when a dependency is unreachable. |
| [closed-hierarchies](closed-hierarchies) | C# 15 `closed` classes across two assemblies: an exhaustive `switch` over the subtypes, and the error for deriving from another assembly. |
| [runtime-async](runtime-async) | Runtime Async: the compiler stops generating async state machine types. Compares builds with the feature on and off. |

## Requirements

- [.NET SDK 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) or later
- `make` (optional, some samples include a Makefile for shortcuts)
- `curl` for the `unions-across-the-wire` and `async-validation` demos, and optionally `jq`

To check your SDK:

```bash
dotnet --version
```

If you have several SDKs installed, a `global.json` in a parent folder can pin an older one. The samples target `net11.0` and will not build on SDK 10 or earlier.

## Running a sample

Each folder is self-contained. Change into it and follow its README:

```bash
cd runtime-async
make compare
```

## Notes

- Some features are still preview or experimental in .NET 11. A sample's README says so when that applies.
- Build output goes into `bin/`, `obj/` and `artifacts/` folders, all ignored by git.
