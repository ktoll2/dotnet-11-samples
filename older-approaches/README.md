# older-approaches

The same "a product, or not found, or forbidden" lookup, modeled the way it was done before union types. This is the "before" for the `unions` sample: each version lets a caller ignore an outcome.

## What it shows

| Approach | What the compiler says | What happens at runtime |
|---|---|---|
| Nullable return | Warning CS8602 (possibly null) | `NullReferenceException`. The caller cannot tell whether the product was not found or forbidden. |
| Exceptions | No warning | `ProductForbiddenException`. Nothing in the signature says the method can throw. |
| Result with a `Status` field | Warning CS8602 on `Product` | Works when the product was found, throws `NullReferenceException` when it was not. The `Status` was never read. |

`Program.cs` calls each approach the way a hurried caller would, and prints what happened.

## Requirements

- .NET SDK 11.0 or later
- `make` (optional)

## Run it

```bash
make run
```

The build prints its warnings first, then the program prints:

```text
nullable, id 2: NullReferenceException
exceptions, id 2: ProductForbiddenException
status, id 1: Keyboard
status, id 2: NullReferenceException
```

Without `make`:

```bash
dotnet run
```

## See the compiler warnings

```bash
make warnings
```

```text
Program.cs(73,20): warning CS8602: Dereference of a possibly null reference.
Program.cs(83,20): warning CS8602: Dereference of a possibly null reference.
Program.cs(90,20): warning CS8602: Dereference of a possibly null reference.
```

These are the unchecked callers: the nullable lookup, the status result for id 1, and the status result for id 2. The exceptions version produces no warning at all.

## Compare with unions

In the `unions` sample the return type is a `ProductLookup`, and a `switch` that leaves out a case produces warning CS8509. The caller has to deal with every outcome, or the compiler says so.

## Build output

Output goes to `artifacts/` in this folder, which is git-ignored and excluded from compilation in the csproj.
