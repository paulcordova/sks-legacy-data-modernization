# SKS Pilot — Legacy Data Modernization with EntitySpaces

**[English](README.md) · [Español](README.es.md)**

A working demonstration of moving **business logic out of a legacy WinForms application on .NET Framework
and into .NET 10**, with tests that prove the behaviour is preserved — without rewriting the application
and without changing the database.

The application used here is a POS/inventory sample that was translated from VB6 to C#/.NET Framework by a
commercial migration tool. The translation compiles and runs. The business logic, however, stayed glued to
data access — and one write silently stopped working. This repository shows the step after translation.

---

## Why this pilot exists

Most modernization projects begin by deciding which UI technology will replace the old one, and finish when
the code compiles on a newer framework. The hard part begins there:

- the rule that decides *what to charge* is still inside a form, next to a `SqlCommand`;
- changing it requires touching the UI, and no one can test it;
- a translation defect can sit in production for years because nothing compares behaviour.

This pilot answers a narrower, verifiable question: **can the logic of one legacy rule be moved to .NET 10,
behind tests, while the legacy database and the legacy behaviour remain the reference?**

The answer here is yes, and the evidence is in the test suite.

## What we did — and what is repeatable

1. **Generated the data layer from the legacy schema.** EntitySpaces Studio reads the existing SQLite
   database and generates typed entities deterministically: no schema migration, no code-first model, no
   hand-written mapping.
2. **Mapped the logic with an AI-agent skill.** The skills exist to **migrate rules**, not to replace the
   data layer. The agent analyses the legacy logic while leaning on the classes EntitySpaces generates, so
   it **cannot invent a model**: the data model already exists in the database and is expressed as typed
   code. The output is a contract, written before any code.
3. **Extracted the rule to .NET 10.** The calculation moved into a custom partial class of the generated
   entity; a use case orchestrates the writes; a data boundary hides the ORM. This lets the rules moved out
   of the legacy be handled in a **controlled, incremental** way, module by module.
4. **Proved that nothing changed.** Small tests that use a **fake store** — an in-memory implementation of
   the data boundary, with no database and no ORM — verify the rule in milliseconds; tests against the real
   database run inside a transaction that is rolled back; and a check proves the custom layer survives
   regeneration.

That sequence is the product, not the code: generate, map, extract, prove.

## Why EntitySpaces is the key piece

| Property | What it means for a legacy project |
|---|---|
| **Deterministic generation from the database** | The legacy schema stays the source of truth. Nothing is renamed, nothing is migrated |
| **Typed entities instead of loose SQL** | Rules can live next to their data, in a partial class that is not overwritten |
| **Stored procedures and legacy types** | The provider works against the schema as it is, including the awkward parts: tables without a primary key, composite keys, views, triggers and procedures that return ad-hoc result sets |
| **.NET 10** | The extracted layer runs on the current platform while the legacy app keeps running |
| **BSD license** | No runtime lock-in; the generated code belongs to the project |

![The legacy data model](images/07-database-model.jpg)

*The data model is read as it is: the generator interprets it, it is not redesigned.*

## Why an AI agent and a skill

Deciding *which* lines are a business rule is judgment, and judgment is not automatable. What a skill
provides is **repeatability**: the same inventory, the same classification, the same acceptance criteria.
And at four checkpoints a person decides: **the rule map** (G1), **the layer contract** (G2), **the extracted
class** (G3) and **the parity evidence** (G4). The agent reads the legacy code; the skill keeps it honest;
the tests decide whether it is right.

## Evidence

### The data layer is generated, not written

![EntitySpaces Studio generating the data layer](images/01-studio-generated-classes.jpg)

*Studio generated 18 entities from the existing SQLite schema.*

![Tables selected for generation](images/02-studio-tables.jpg)

*The classes come from the tables in the legacy database; there is no code-first model and no `DbContext`
to maintain — everything is compiled and strongly typed.*

### The rule lives in a custom class

![The extracted stock rule in Visual Studio](images/04-vs-stock-logic.jpg)

*The calculation and its invariants live in `Stocks.Adjustment.cs`; the generated stub is never edited.*

### The tests prove it

![Unit tests in Visual Studio](images/05-vs-unit-tests.jpg)

*18 tests: unit tests with a fake store, integration tests against the real database, a rollback test and
the regeneration check.*

```text
Passed!  - Failed: 0, Passed: 18, Skipped: 0, Duration: 346 ms
```

### Regeneration proof

Regenerating rewrites the generated classes; the custom layer must not change. This is one real
regeneration, with the checks that prove it.

![Studio before regeneration](images/08-studio-before-regeneration.jpg)

*Before: the data layer and the custom layer as they are.*

![Custom layer not modified](images/09-studio-regeneration-custom-not-modified.jpg)

*After regenerating: the generator reports the custom classes were not modified.*

![Generated classes modified](images/10-studio-regeneration-generated-modified.jpg)

*The generated classes were rewritten, as expected.*

![Only the generation date changed](images/11-studio-regeneration-date-only.jpg)

*When the schema does not change, the only difference is the generation date.*

```text
Baseline: 55 files in SKS.Data\Custom
Custom intact: 55 files
```

### The defect that started it

The defect below comes from the **VB6 → WinForms translation step**, not from the original business logic.
In the translated code (`Upgraded/frmAdjustStockManual.cs`, line 125):

```csharp
modConnection.ExecuteSql($"Update Products Set UnitsInStock = UnitsInStock + {deltaStock.ToString()}" +
                         $" Where ProductId = '& currentIdProduct &'");
```

The second line is an interpolated string **without braces**: the `WHERE` compares against the literal
`& currentIdProduct &`. `Products.UnitsInStock` is never updated, while the UI reports
"Data modified successfully". The original VB6 concatenated the value correctly, so this is a translation
defect — and it is exactly the kind of thing nothing catches without parity tests.

![The stock table](images/06-stock-table.jpg)

*The table the rule updates: 18 tests run against it and leave it untouched.*

## Before and after

| | Before | After |
|---|---|---|
| Where the rule lives | Inside the form, next to the SQL | `Stocks.Adjustment.cs` (entity) |
| Transaction | None: four independent statements | `esTransactionScope` around the use case |
| Testability | Requires the app and a database | Unit tests in milliseconds; integration tests with rollback |
| Error surface | Silent partial writes | All-or-nothing; failure is visible |
| Regeneration | Manual edits inside generated code | Custom layer untouched by regeneration |

## Architecture

```
        ApplyStockAdjustment            use case: orchestrates, does not compute
                |
                | IStockStore           boundary: knows how to load and persist
                |
        EsStockStore (EntitySpaces)     adapter: generated entities + esTransactionScope
                |
        Stocks / ManualStocks /         entity rules live in Custom\Stocks.Adjustment.cs
        StockLog / Products
```

Rules applied:

- **The entity computes and validates** (`IsValidAdjustment`, `DeltaPrice`, `ApplyAdjustment`).
- **The use case only orders calls** and owns the transaction boundary.
- **The adapter contains no business rules.**
- **The stock is loaded inside the transaction**, shrinking the read-modify-write window. Real concurrency
  protection depends on the target database (row locking or rowversion); SQLite serializes writers but does
  not lock readers.

## Layout

```
SKS.Data/            data layer
  Generated/         entities produced by the generator (18 tables)
  Custom/            custom partial classes (the rule lives in Stocks.Adjustment.cs)
SKS.Logic/           use case + data boundary + EntitySpaces adapter
SKS.Logic.Tests/     unit and integration tests
SKS.Regeneration/    checks that Custom\ survives a regeneration
images/              screenshots used in this document
data/                where Orders.db goes (not committed: third-party sample)
```

![The .NET 10 solution](images/03-vs-solution.jpg)

*The solution: data layer, use case, tests. The legacy application is not modified.*

## Run it

The path in the first command is **wherever you downloaded the sample database**; adjust it to your machine.
You can use the command line or **Visual Studio 2026**: open `SKS.slnx` and run the tests from the Test
Explorer.

```powershell
# 1. get the sample database (see data/README.md)
pwsh data/prepare-data.ps1 -Source "C:\path\to\Orders.db"

# 2. restore and run tests
dotnet test SKS.Logic.Tests\SKS.Logic.Tests.csproj

# 3. regeneration check
pwsh SKS.Regeneration/check-regeneration.ps1 -Baseline   # snapshot of Custom\
#    ... regenerate with the generator ...
pwsh SKS.Regeneration/check-regeneration.ps1             # exit 0 = Custom\ untouched
```

The suite uses a real SQLite database. Writes run inside an ambient scope and are rolled back, so the
database is never modified. If `Orders.db` is missing, the suite is skipped with an explicit message.

## Database note

This pilot uses **SQLite** for portability: a single file, no server, easy to clone and to roll back.
EntitySpaces also supports **SQL Server, Oracle, PostgreSQL, MySQL and MariaDB** with the same generation
model: switching engines means switching the provider, not rewriting the layer.

## What this is not

- **Not the migration method.** The rules, templates and portable package live elsewhere; this repository
  shows the result of applying them.
- **Not the original application.** No third-party source code is vendored; the sample is referenced by link
  and obtained separately.
- **Not a product.** It is one extraction, end to end, with evidence.

## Original projects

The sample application (VB6 source and a WinForms translation):
<https://github.com/GAPVelocityAI/SKSWinForms>

EntitySpaces, the data layer used here (2026.11, BSD):
<https://github.com/paulcordova/EntitySpaces>

## License

MIT. See [LICENSE](LICENSE).
