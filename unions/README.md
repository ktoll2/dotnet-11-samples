# unions

C# 15 union types: declaring one, switching over it, and what happens when it goes through System.Text.Json.

## What it shows

```csharp
public union ProductLookup(Product, ProductNotFound, ProductForbidden);
```

A `ProductLookup` is exactly one of three case types. `Program.cs` covers:

- **Switching:** `LookUpProductById` returns plain case values, and the union's implicit conversion makes each one a `ProductLookup`. `ToUserMessage` is a `switch` expression with no discard arm. The compiler knows the full set of cases.
- **Identity:** a union is its own type (a struct), not its case. `typeof(ProductLookup) == typeof(Product)` is `false`, while `lookup is Product` is `true`.
- **Writing JSON:** serializing a `ProductLookup` writes the case value itself, with no wrapper or type tag.
- **Reading JSON:** this works when the cases look different on the wire. A `union Identifier(int, string, Product)` reads `42`, `"abc"` and an object correctly. It throws when more than one case is an object, which is the `ProductLookup` shape.

## Requirements

- .NET SDK 11.0 or later
- `make` (optional)

## Run it

```bash
make run
```

Expected output:

```text
Switching over a union:
  Found Keyboard
  Not allowed to see 2
  No product 3

A union is its own type, not its case:
  typeof(ProductLookup) == typeof(Product): False
  lookup.GetType(): ProductLookup
  lookup is Product: True

Writing JSON writes the case value itself:
  {"Id":1,"Name":"Keyboard"}

Reading JSON works when the cases look different:
  42 -> number 42
  "abc" -> text abc
  {"Id":1,"Name":"Keyboard"} -> product Keyboard

Reading JSON fails when several cases are objects:
  JsonException: JSON value type 'Object' is ambiguous for union type 'ProductLookup' because multiple case types can use this value type. Specify a custom type classifier to support deserialization. Path: $ | LineNumber: 0 | BytePositionInLine: 1.
```

Without `make`:

```bash
dotnet run
```

## See the exhaustiveness warning

```bash
make warning
```

This builds with the `ProductForbidden` arm compiled out of the `switch` (the `OMIT_FORBIDDEN_CASE` define) and prints:

```text
warning CS8509: The switch expression does not handle all possible values of its input type (it is not exhaustive). For example, the pattern 'ProductForbidden' is not covered.
```

It is a warning and the build still succeeds. Treat warnings as errors if you want it enforced.

## Build output

Output goes to `artifacts/` in this folder, which is git-ignored and excluded from compilation in the csproj. Each Makefile target uses its own subfolder because builds with different defines should not share output.
