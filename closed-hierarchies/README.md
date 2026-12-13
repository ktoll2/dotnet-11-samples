# closed-hierarchies

C# 15 closed classes: a class hierarchy where the compiler knows every subtype, so a `switch` over it can be complete.

## What it shows

Two projects, because the guarantee is about assemblies:

- `Payments` declares `closed class PaymentResult` with three subtypes: `Approved`, `Declined` and `RequiresReview`. All share an `OrderId`, and each adds its own data.
- `App` references `Payments` and switches over a `PaymentResult` with no discard arm. The compiler accepts that as complete.

```csharp
public closed class PaymentResult(string orderId)
{
    public string OrderId { get; } = orderId;
}
```

Two checks come from the compiler:

- Leave a subtype out of the `switch` and you get a **warning** (CS8509).
- Derive from `PaymentResult` in `App`, outside the assembly that declares it, and you get an **error** (CS9382).

## Requirements

- .NET SDK 11.0 or later
- `make` (optional)

## Run it

```bash
make run
```

Expected output:

```text
Order A-100 paid, authorization X7F2
Order A-101 declined: insufficient funds
Order A-102 is waiting for manual review
```

Without `make`:

```bash
dotnet run --project App
```

## See the missing-case warning

```bash
make warning
```

This builds with the `RequiresReview` arm compiled out (the `OMIT_REVIEW_CASE` define) and prints:

```text
warning CS8509: The switch expression does not handle all possible values of its input type (it is not exhaustive). For example, the pattern 'Payments.RequiresReview' is not covered.
```

The build still succeeds. Treat warnings as errors if you want it enforced.

## See the derivation error

```bash
make error
```

`App/Chargeback.cs` derives from `PaymentResult`. It is left out of normal builds, and `make error` includes it with `-p:ShowDerivationError=true`:

```text
error CS9382: 'Chargeback': cannot use a closed type 'PaymentResult' from another assembly as a base type.
```

This is an error, so that build fails.

## Build output

Output goes to `artifacts/` in this folder, which is git-ignored. Each Makefile target uses its own subfolder because builds with different settings should not share output.
