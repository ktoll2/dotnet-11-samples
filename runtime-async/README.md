# runtime-async-demo

A small console app that shows what .NET 11's Runtime Async changes in compiled code.

## What it shows

The C# compiler normally rewrites each `async` method into a compiler-generated nested state machine type. With `runtime-async=on`, suspension and resumption are handled by the runtime instead, so those types are no longer generated.

`Program.cs` awaits one async method, then counts the compiler-generated nested types on `Program` using reflection:

| `runtime-async` | Compiler-generated nested types |
|---|---|
| on | 0 |
| off | 2 |

The program's behavior is identical either way (`Result: 1`). Only the compiled shape differs.

## Requirements

- .NET SDK 11.0 or later
- `make` (optional, for the shortcuts below)

## Run it

```bash
make compare
```

Expected output:

```text
== runtime-async=on
Result: 1
Compiler-generated nested types: 0
== runtime-async=off
Result: 1
Compiler-generated nested types: 2
```

Other targets:

| Target | What it does |
|---|---|
| `make run` | Run with the feature on, as set in the project file |
| `make run-off` | Run with the feature turned off |
| `make compare` | Run both and print both counts |
| `make clean` | Remove build output |

Without `make`:

```bash
dotnet run                    # feature on
dotnet run -p:Features=       # feature off
```

## How the feature is enabled

It is a compiler feature flag in [runtime-async-demo.csproj](runtime-async-demo.csproj):

```xml
<Features>runtime-async=on</Features>
```

The `-p:Features=` override on the command line clears it.

## A trap when toggling the flag

`dotnet run` can reuse the previous build when only the `Features` property changed, so a second run with the flag flipped may report the old result. Running the two modes back to back with plain `dotnet run` and `dotnet run -p:Features=` in the same folder showed this: both reported 0.

The Makefile avoids this by building each mode into its own subfolder of `artifacts/` in this directory (`artifacts/on` and `artifacts/off`). That folder is listed in `.gitignore`, and the csproj excludes it from compilation. Without that exclusion, the compiler picks up the generated files from the other build and fails with duplicate-attribute errors. Override the location with `make ARTIFACTS=some/path compare`; if you point it inside this directory, add it to the csproj's `DefaultItemExcludes` too.

If you run `dotnet` directly and see unexpected counts, delete `bin` and `obj`, or use `dotnet build --no-incremental`.

## Status

Runtime Async is opt-in in .NET 11. The official announcement describes it as a preview feature, while the docs overview says it no longer needs `EnablePreviewFeatures` for `net11.0` projects. This demo ran on SDK 11.0.100.
