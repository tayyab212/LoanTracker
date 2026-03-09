# Loan Tracker

A small .NET console application to track money you lend to colleagues (e.g. lunch money). Store names and amounts in a file, list all loans or only outstanding ones, and mark loans as repaid.

## How to Use

### Run the application

```bash
cd src/LoanTracker
dotnet run
```

Or open `LoanTracker.sln` in Visual Studio, set **LoanTracker** as the startup project, and press F5.

### Menu options

| Option | Description |
|--------|-------------|
| **1) Add loan** | Enter borrower name, amount, currency (EUR/USD/GBP/PKR), optional note. Validated and saved immediately. |
| **2) View all loans** | Lists every loan with totals (Total lent, Total paid, Total outstanding). |
| **3) View outstanding** | Lists only unpaid loans and total outstanding per currency. |
| **4) Mark as repaid (full)** | Choose an outstanding loan by number to mark it fully repaid. |
| **5) Partial repayment** | Choose an outstanding loan and enter an amount to record a partial payment. |
| **6) Exit** | Quit the application. |

### Where is data stored?

Loans are stored in a JSON file:

- **Windows:** `%LocalAppData%\LoanTracker\loans.json`
- **Linux/macOS:** `~/.local/share/LoanTracker/loans.json` (or equivalent)

You can open this file in a text editor to inspect or backup your data.

## Architecture and Design

- **Layers:** Presentation (console) → Application (service) → Domain (model, validation) → Infrastructure (repository). See **ARCHITECTURE.md** for details.
- **Models:** `Loan` holds Id, ColleagueName, Amount, AmountRepaid, Currency, CreatedAt, optional Description, IsRepaid, RepaidAt.
- **Repository pattern:** `ILoanRepository` abstracts persistence (`JsonLoanRepository`, `InMemoryLoanRepository`).
- **Application service:** `ILoanService` / `LoanService` implement use cases (add, list, mark repaid, partial repayment, totals). The console depends on the interface for testability and extensibility.
- **Console:** `LoanTrackerConsole` handles menu and I/O; `Program.cs` is the composition root (wires repository, service, logger, console).

See **ARCHITECTURE.md** for patterns, testability, extensibility and code style.

## Running Tests

From the solution folder:

```bash
dotnet test
```

Tests cover:

- **LoanService:** Add loan (validation, storage), get outstanding, mark as repaid, total outstanding.
- **JsonLoanRepository:** GetAll when file is missing, Add/GetAll persistence, Update (e.g. mark repaid).

## Requirements

- .NET 10.0 (or change `TargetFramework` in the `.csproj` files to e.g. `net8.0` if you use an older SDK).

## License

Use and extend as you like for your team.
