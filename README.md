# sks-modernization-showcase

A legacy .NET application was migrated with a **commercial VB6-to-.NET translation tool**. The translation
produced code that compiles and runs, but the business rule stayed glued to data access — and one write
silently stopped working.

This repository shows the step after translation: **extracting one business rule into a testable layer,
with evidence that the behaviour is preserved**, and proving that the extracted layer survives
regeneration of the generated data layer.

---

## What this repository demonstrates

1. **A real defect introduced by translation.** The stock adjustment updates the movement and the audit
   log, but never updates the product stock: the `WHERE` clause compares against a literal string.
2. **The rule extracted** from a form into an entity (`Stocks.Ajuste.cs`), with the calculation and its
   invariants where they belong.
3. **A use case that orchestrates** four writes in one explicit transaction (`ApplyStockAdjustment`),
   behind a data boundary (`IStockStore`) that hides the ORM.
4. **Tests that leave no trace**: unit tests with a fake store, integration tests against the real database
   inside an ambient transaction that is rolled back.
5. **Regeneration proof**: the generated layer can be rebuilt and the custom layer stays intact.

## The defect

In the translated code (`Upgraded/frmAdjustStockManual.cs`, line 125 of the original sample):

```csharp
modConnection.ExecuteSql($"Update Products Set UnitsInStock = UnitsInStock + {deltaStock.ToString()}" +
                         $" Where ProductId = '& currentIdProduct &'");
```

The second line is an interpolated string **without braces**: the `WHERE` compares against the literal
`& currentIdProduct &`. The effect: `Products.UnitsInStock` is never updated, while the UI reports
"Data modified successfully". The original VB6 concatenated the value correctly, so this is a translation
defect, not a business one.

## Before and after

| | Before | After |
|---|---|---|
| Where the rule lives | Inside the form, next to the SQL | `Stocks.Ajuste.cs` (entity) |
| Transaction | None: four independent statements | `esTransactionScope` around the use case |
| Testability | Requires the application and a database | Unit tests in milliseconds, integration tests with rollback |
| Error surface | Silent partial writes | All-or-nothing; the failure is visible |
| Regeneration | Manual edits inside generated code | Custom layer untouched by regeneration |

## Design

```
        ApplyStockAdjustment            use case: orchestrates, does not compute
                |
                | IStockStore           boundary: knows how to load and persist
                |
        EsStockStore (EntitySpaces)     adapter: generated entities + esTransactionScope
                |
        Stocks / ManualStocks /         entity rules live in Custom\Stocks.Ajuste.cs
        StockLog / Products
```

Rules applied:

- **The entity computes and validates** (`IsValidAdjustment`, `DeltaPrice`, `ApplyAdjustment`).
- **The use case only orders calls** and owns the transaction boundary.
- **The adapter contains no business rules.**
- **The stock is loaded inside the transaction**, shrinking the read-modify-write window. Real concurrency
  protection still depends on the target database (row locking or rowversion); SQLite serializes writers
  but does not lock readers.

## Layout

```
SKS.Data/            data layer
  Generated/         entities produced by the generator (18 tables)
  Custom/            custom partial classes (the rule lives in Stocks.Ajuste.cs)
SKS.Logic/           use case + data boundary + EntitySpaces adapter
SKS.Logic.Tests/     unit and integration tests
SKS.Regeneration/    checks that Custom\ survives a regeneration
data/                where Orders.db goes (not committed: third-party sample)
```

> `SKS.Data/sks-sample-ES.esprj` is the generator project, included for reference. Its connection path
> points to the original workspace and must be adjusted before regenerating.

## Run it

```powershell
# 1. get the sample database (see data/README.md)
pwsh data/prepare-data.ps1 -Source "C:\path\to\Orders.db"

# 2. restore and test
dotnet test SKS.Logic.Tests\SKS.Logic.Tests.csproj

# 3. regeneration check
pwsh SKS.Regeneration/check-regeneration.ps1 -Baseline   # snapshot of Custom\
#    ... regenerate with the generator ...
pwsh SKS.Regeneration/check-regeneration.ps1             # exit 0 = Custom\ untouched
```

The test suite uses a real SQLite database. Writes run inside an ambient scope and are rolled back, so the
database is never modified. If `Orders.db` is missing, the suite is skipped with an explicit message.

## What this is not

- **Not the migration kit.** The rules, templates and portable package live elsewhere; this repo shows the
  result, not the method.
- **Not the original application.** No third-party source code is vendored here; the sample is referenced
  by link and obtained separately.
- **Not a product.** It is a demonstration of one extraction, end to end.

## Original project

The sample application (VB6 source and a WinForms translation) is public:
<https://github.com/GAPVelocityAI/SKSWinForms>

The defect above lives in the translated code; the original VB6 concatenates the value correctly.

## License

MIT. See [LICENSE](LICENSE).