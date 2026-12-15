# SKS Pilot — Extracting business logic from a legacy WinForms application into .NET 10, with evidence

**[English](README.md) · [Español](README.es.md)**

> ▶ **Watch the 5-minute walkthrough:** https://www.youtube.com/watch?v=ouu_MKoAbAk

A practical demonstration of how to **take one business rule out of a legacy WinForms application and move
it to .NET 10**, with tests that verify the behaviour is preserved. Without rewriting the application and
without modifying the database.

The application is a point-of-sale and inventory system, originally in VB6 and translated to C#/.NET
Framework by a commercial tool. The translation compiles and runs, but it left two problems behind: the
business logic stayed coupled to data access, and a silent defect introduced by the translation itself
prevents one rule from working.

This repository shows the step that follows translation: **isolate the rule, test it, and move it to
.NET 10, keeping the legacy application as the reference.**

---

## Summary for decision makers

| | |
|---|---|
| **Situation** | The legacy application "works", but its business rules live inside the forms, mixed with SQL. Nobody can test them or change them without touching the interface. |
| **What was done** | One real rule (manual stock adjustment) was extracted to .NET 10, behind automated tests, without changing the database schema or the original application. |
| **What was found** | The automatic translation had introduced a defect: the application reported "Data modified successfully" while the stock was never updated. No test detected it. |
| **Evidence** | 21 tests passing; the data layer was regenerated from the schema and all 55 custom classes remained intact. |
| **What it enables** | Modernizing rule by rule, incrementally and verifiably, instead of betting on a full rewrite. |
| **What it does not claim** | That the result extrapolates in time or cost to other projects. It is a feasibility proof, not a guarantee. |

## Pilot results

| Result | Evidence |
|---|---|
| Entities generated | 18, from the existing SQLite schema |
| Tests | 21 passed, 0 failed, 0 skipped |
| Suite duration | 371 ms |
| Data layer regeneration | 55 of 55 custom files intact |
| End-to-end (use case + adapter) | 3 tests against a temporary copy of the database; the original file is unchanged |
| Platform of the extracted logic | .NET 10 |
| Legacy application | Unmodified |

These results belong to this pilot. They are not a guarantee of time, productivity or risk reduction for
other projects.

## The problem

In many modernization projects, the first milestone is getting the code to compile on a newer framework, or
replacing the interface. The most delicate part is left pending: the business rules.

- The rule that decides how much to charge, or how to adjust stock, still lives inside a form, next to a
  `SqlCommand`.
- Changing it requires touching the interface, and it cannot be tested in isolation.
- A defect introduced during translation can stay in production for years, because no test compares
  behaviour.

The question this pilot answers is narrow and verifiable:

> **Can a legacy business rule be moved to .NET 10, with proof that its behaviour is preserved, keeping the
> database and the original application as the reference?**

For this case, the answer is yes. The evidence is in the test suite and in the regeneration check.

## Approach: generate, map, extract, prove

The process has four steps, and it is the part that can be repeated on other projects:

1. **Generate the data layer from the legacy schema.** EntitySpaces Studio reads the existing SQLite
   database and generates typed entities deterministically. No schema migration, no code-first model, no
   hand-written mapping.
2. **Identify and map the rules with an AI agent.** The agent, guided by a *skill* (specialised instructions
   for this task), analyses the legacy logic and documents the rules. It relies on the entities generated
   from the real database, so it does not invent a data model. Each rule's contract is written before any
   code is touched.
3. **Extract the rule to .NET 10.** The calculation moves to a custom partial class of the entity. A use case
   coordinates the writes, and a data boundary isolates the ORM. This is how rules are migrated in a
   controlled, incremental way.
4. **Verify the behaviour.** Unit tests with a *fake store* (an in-memory implementation of the data
   boundary, no database and no ORM) validate the rule in milliseconds. Integration tests against the real
   database are rolled back on completion. One additional check verifies that the custom layer survives
   regeneration.

## Why EntitySpaces

EntitySpaces plays a concrete architectural role: generating a typed data layer from the existing schema and
keeping custom rules separate from generated code.

| Property | Implication for a legacy project |
|---|---|
| **Deterministic generation from the database** | The legacy schema remains the source of truth. Nothing is renamed, nothing is migrated. |
| **Typed entities instead of loose SQL** | Rules live next to their data, in partial classes that regeneration does not overwrite. |
| **Compatibility with legacy structures** | The provider works with the schema as it is: tables without a primary key, composite keys, views, triggers and procedures that return ad-hoc result sets. |
| **.NET 10** | The extracted logic runs on a current platform while the legacy application stays operational. |
| **BSD license** | No vendor runtime dependency; the generated code belongs to the project. |

![The legacy data model](images/07-database-model.jpg)

*The data model is read as it exists: the generator interprets it, it does not redesign it.*

## The role of AI and human control

Deciding which lines of code constitute a business rule requires technical judgement. AI helps
systematize the analysis, the documentation and the extraction, but validation is always a person's
responsibility.

The *skill* provides **repeatability**: the same inventory, the same classification and the same acceptance
criteria for every rule. The process includes four checkpoints where a person reviews and decides:

| Checkpoint | What is decided |
|---|---|
| **G1 — Rule map** | Which rules are extracted and in what order. |
| **G2 — Layer contract** | How the rule is delimited and what its dependencies are. |
| **G3 — Extracted class** | Whether the implementation is correct and maintainable. |
| **G4 — Parity evidence** | Whether the behaviour matches the expected one. |

The agent analyses the legacy code; the skill structures the process; the tests provide evidence; human
review validates the result.

## Technical evidence

### The data layer is generated, not written by hand

![EntitySpaces Studio generating the data layer](images/01-studio-generated-classes.jpg)

*Studio generated 18 entities from the existing SQLite schema.*

![Tables selected for generation](images/02-studio-tables.jpg)

*The classes come from the tables in the legacy database. There is no code-first model and no `DbContext` to
maintain: everything is compiled and strongly typed.*

### The rule lives in a custom class

![The extracted stock rule in Visual Studio](images/04-vs-stock-logic.jpg)

*The calculation and its invariants live in `Stocks.Adjustment.cs`. Generated code is never edited.*

### The tests prove it

![Unit tests in Visual Studio](images/05-vs-unit-tests.jpg)

*21 tests: unit tests with a fake store, integration against the real database with rollback, and the
regeneration check.*

```text
Passed!  - Failed: 0, Passed: 21, Skipped: 0, Duration: 371 ms
```

### Regeneration proof

Regenerating rewrites the generated classes, but the custom layer must not change. This is one real
regeneration, with the checks that verify it.

![Studio before regenerating](images/08-studio-before-regeneration.jpg)

*Before: the data layer and the custom layer as they are.*

![Custom layer not modified](images/09-studio-regeneration-custom-not-modified.jpg)

*After regenerating: the generator reports that the custom classes were not modified.*

![Generated classes modified](images/10-studio-regeneration-generated-modified.jpg)

*The generated classes were rewritten, as expected.*

![Only the generation date changed](images/11-studio-regeneration-date-only.jpg)

*When the schema does not change, the only difference is the generation date. That is what makes the
generation "deterministic".*

```text
Baseline: 55 files in SKS.Data\Custom
Custom intact: 55 files
```

### The defect that started the pilot

The defect was introduced in the VB6 → WinForms step; it does not belong to the original business logic. In
the translated code (`Upgraded/frmAdjustStockManual.cs`, line 125):

```csharp
modConnection.ExecuteSql($"Update Products Set UnitsInStock = UnitsInStock + {deltaStock.ToString()}" +
                         $" Where ProductId = '& currentIdProduct &'");
```

The second line is an interpolated string **without braces**, so the variable is never evaluated: the
`WHERE` compares `ProductId` against the literal text `& currentIdProduct &`. No row matches,
`Products.UnitsInStock` is never updated, and the interface still shows "Data modified successfully".

The original VB6 concatenated the value correctly. This is a **translation defect**, not a business rule,
and it is exactly the kind of error that goes unnoticed without behavioural tests.

Two observations that apply to any similar project:

- **This pattern is probably not unique.** If a translation tool produced it once, it is worth searching for
  it across the rest of the code base.
- **Building SQL by concatenation is also a risky practice** (SQL injection), independently of this defect.

![The stock table](images/06-stock-table.jpg)

*The table the rule updates: the 21 tests run against it and leave it untouched.*

## Before and after

| Aspect | Before | After |
|---|---|---|
| Where the rule lives | Inside the form, next to the SQL | `Stocks.Adjustment.cs` (entity) |
| SQL construction | Strings concatenated by hand | Generated typed entities |
| Transaction | Four independent statements, no transaction | `esTransactionScope` around the use case |
| Testability | Requires the application and a database | Unit tests in milliseconds; integration with rollback |
| Error surface | Partial writes and silent failures | Atomic operation; the failure becomes visible |
| Regeneration | Manual edits inside generated code | Custom layer intact |

## Architecture

```text
ApplyStockAdjustment             use case: coordinates, does not compute
        |
        | IStockStore            boundary: knows how to load and persist
        |
EsStockStore (EntitySpaces)      adapter: generated entities + esTransactionScope
        |
Stocks / ManualStocks /          entity rules in Custom\Stocks.Adjustment.cs
StockLog / Products
```

Design rules applied:

- **The entity computes and validates** (`IsValidAdjustment`, `DeltaPrice`, `ApplyAdjustment`).
- **The use case only coordinates calls** and owns the transactional boundary.
- **The adapter contains no business rules.** Changing the ORM or the engine does not touch the rule.
- **The stock is loaded inside the transaction**, reducing the read-modify-write window. Effective
  concurrency protection depends on the target engine (row locking or rowversion). SQLite serializes
  writers but does not lock readers.

## Taking it to a real project

This pilot is not a migration plan, but it does suggest how to start with limited risk:

- **Choose a small rule with business impact and little dependency on the interface.** Price calculations,
  stock, discounts or taxes are usually good candidates.
- **Keep the database as it is.** The legacy schema is the reference; nothing is renamed or migrated during
  the extraction.
- **Write the contract and the rule's tests first,** and only then move the code.
- **Have people review at every checkpoint (G1–G4).** AI accelerates the analysis; it does not replace the
  decision.
- **Repeat rule by rule.** Each extraction is independent and verifiable, and the legacy application stays
  operational in the meantime.

## Frequently asked questions

**Does the application have to be rewritten?**
No. The approach extracts rules one by one; the legacy application is not modified.

**Does the database have to be migrated?**
No. The existing schema is the source of truth, and the entities are generated from it.

**What happens if the schema changes?**
The data layer is regenerated. The custom classes, where the rules live, are not overwritten, and an
automated check verifies it.

**What role does AI play?**
It accelerates the analysis and documentation of rules within a structured process. Decisions are made by
people at four checkpoints, and the final evidence is the tests.

**Does it work with other database engines?**
Yes. See the note below.

## How to run the pilot

The path in the first command is wherever you downloaded the sample database; adjust it to your machine. You
can use the command line or **Visual Studio 2026**: open `SKS.slnx` and run the tests from the Test Explorer.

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

The suite uses a real SQLite database. Writes run inside an ambient scope and are rolled back on completion,
so the database is never modified. If `Orders.db` is missing, the suite is skipped with an explicit message.

## Repository layout

```text
SKS.Data/            data layer
  Generated/         entities produced by the generator (18 tables)
  Custom/            custom partial classes (the rule lives in Stocks.Adjustment.cs)
SKS.Logic/           use case + data boundary + EntitySpaces adapter
SKS.Logic.Tests/     unit and integration tests
SKS.Regeneration/    verifies that Custom\ survives a regeneration
images/              screenshots used in this document
data/                where Orders.db goes (not included: third-party sample)
```

![The .NET 10 solution](images/03-vs-solution.jpg)

*The solution contains the data layer, the logic and the tests. The legacy application is not modified.*

## Database note

SQLite is used in this pilot for portability: a single file, no server, easy to clone and to roll back.

EntitySpaces also supports **SQL Server, Oracle, PostgreSQL, MySQL and MariaDB** with the same generation
model. Changing engines means changing the provider, not rewriting the layer.

## Scope and limitations

- **It is a feasibility proof, not a complete migration method.** The rules, templates and portable package
  live elsewhere; this repository shows the result of applying them.
- **It extracts one rule.** The pilot demonstrates extracting one rule from a WinForms application. It can
  serve as a reference for broader initiatives focused on business logic and backend.
- **It does not migrate the interface.** It does not cover replacing WinForms with another UI technology
  (web, modern desktop or other), nor reconnecting the legacy interface to the extracted logic.
- **It does not include the original application.** Third-party code is referenced by link and obtained
  separately.
- **It is not a product.** It is one extraction, end to end, with evidence.

## Original projects

The sample application (VB6 source and WinForms translation):

<https://github.com/GAPVelocityAI/SKSWinForms>

EntitySpaces, the data layer used here (2026.11, BSD):

<https://github.com/paulcordova/EntitySpaces>

## License

MIT. See [LICENSE](LICENSE).
