# Architecture, patterns, testability, extensibility and code style

## Architecture (layers)

The solution is structured in clear layers so that each part has a single responsibility and dependencies point inward.

```
┌─────────────────────────────────────────────────────────┐
│  Presentation (Console)                                  │
│  LoanTrackerConsole — menu, input/output, calls service  │
└───────────────────────────┬─────────────────────────────┘
                            │ depends on
┌───────────────────────────▼─────────────────────────────┐
│  Application (Service)                                   │
│  ILoanService / LoanService — use cases, orchestration    │
└───────────────────────────┬─────────────────────────────┘
                            │ depends on
┌───────────────────────────▼─────────────────────────────┐
│  Domain                                                   │
│  Loan (model), LoanValidation (rules)                     │
└───────────────────────────┬─────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────┐
│  Infrastructure (Persistence)                             │
│  ILoanRepository / JsonLoanRepository, InMemoryLoanRepository │
└─────────────────────────────────────────────────────────┘
```

- **Presentation:** Console UI only. Depends on `ILoanService` and `ILogger`; no direct use of repository or file.
- **Application:** Implements use cases (add loan, mark repaid, partial repayment, totals). Depends on `ILoanRepository` and validation. No UI or I/O.
- **Domain:** Model and validation rules. No dependencies on persistence or UI.
- **Infrastructure:** Persistence (file JSON or in-memory). Depends only on the domain model.

**Composition root:** `Program.cs` builds the object graph (repository → service → console + logger) and starts the app. No business logic lives in `Program.cs`.

---

## Patterns

| Pattern | Where | Purpose |
|--------|--------|--------|
| **Repository** | `ILoanRepository`, `JsonLoanRepository`, `InMemoryLoanRepository` | Abstract persistence. Swap storage (file, DB, in-memory) without changing service or UI. |
| **Application service** | `ILoanService`, `LoanService` | Single place for use cases. Testable and reusable from console, API, or tests. |
| **Validation in one place** | `LoanValidation` | All input rules (name, amount, currency, description) live in one type. Easy to change and test. |
| **Dependency injection (constructor)** | `LoanService(ILoanRepository)`, `LoanTrackerConsole(ILoanService, ILogger)` | Dependencies are explicit and injectable; no hidden `new` for collaborators. |

---

## Testability

- **Service and repository:** Unit tests use `InMemoryLoanRepository` and call `LoanService` directly. No file I/O or console; tests are fast and deterministic.
- **Repository abstraction:** `ILoanRepository` allows mocking or in-memory implementation so service tests do not touch the file system.
- **Service abstraction:** `ILoanService` allows the console to be tested with a fake service if you add UI-level tests later.
- **Validation:** Rules are in `LoanValidation` and used by the service; validation behaviour is covered by existing service tests.
- **Structured logging:** `ILogger` is injected into the console; it can be replaced with a test logger if needed.

---

## Extensibility

- **New storage:** Implement `ILoanRepository` (e.g. `SqlLoanRepository`) and register it in the composition root. No change to service or console.
- **New UI:** Reuse `ILoanService` from a web API, desktop UI, or script. Same business rules and persistence.
- **New currencies:** Extend `LoanValidation.SupportedCurrencies` and any related validation. Totals remain per-currency.
- **Configuration:** Data path is chosen in `Program.cs`. It can be moved to config or environment (e.g. `IOptions`, env var) without changing layers.
- **New use cases:** Add methods to `ILoanService` and `LoanService`; then expose them from the console or another client.

---

## Code style

- **Variables:** `var` for local variables when the type is clear from the right-hand side.
- **Naming:** Clear, consistent names: `ILoanService`, `GetOutstandingLoans`, `AmountOutstanding`, `RecordPartialRepayment`.
- **Single responsibility:** Each class has one role (e.g. console = UI, service = use cases, repository = persistence).
- **Readability:** Short methods where possible; shared logic (e.g. loan number selection) extracted into helpers like `TryReadLoanNumber`.
- **Documentation:** XML comments on public interfaces and key types; `ARCHITECTURE.md` (this file) for design and structure.
- **Errors:** Validation and domain rules throw with clear messages; UI catches and displays them without exposing internals.
- **Formatting:** Consistent indentation and line length; one statement per line unless a short block is clearer on one line.
