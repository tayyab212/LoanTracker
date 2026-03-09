# Loan Tracker

Console app to track money you lend to colleagues. Add loans, view them, mark repaid or record partial payments. Data is saved to a JSON file on your machine.

## Run it

```bash
cd src/LoanTracker
dotnet run
```

Or open the solution in Visual Studio and run the LoanTracker project.

At startup the app shows where the JSON file lives (e.g. `%LocalAppData%\LoanTracker\loans.json` on Windows). You can backup or inspect that file anytime.

## What you can do

1. **Add a loan** – Name, amount, currency (EUR, USD, GBP, PKR), optional note. Same person can have multiple loans; you get a prompt if they already have outstanding ones.
2. **View all loans** – Full list plus totals (lent, paid, outstanding per currency).
3. **View outstanding** – Only unpaid loans and total outstanding.
4. **Mark as repaid** – Pick a loan by number to mark it fully paid.
5. **Partial repayment** – Pick a loan and enter how much they paid. If it covers the rest, the loan is marked repaid automatically.
6. **Exit** – Quit. Type `cancel` or `q` in any prompt to go back.

## Tests

```bash
dotnet test
```

xUnit. Service and repository tests use an in-memory store so no file I/O. See the test project for what’s covered.

## How it’s built

The console only talks to a service. The service uses a repository to load and save loans. So: **Console → Service → Repository**. Validation (names, amounts, currencies) lives in one class and is used when adding or editing data.

- **App code** is under `src/LoanTracker` (Program.cs starts the app, Console/ has the menu and prompts, Services/ and Repositories/ do the work).
- **Tests** are in `tests/LoanTracker.Tests`; they use a fake in-memory repository so no real file is touched.
- **Data** is one JSON file; the repository interface lets you swap that for something else (e.g. a database) without changing the rest of the app.

.NET 10. Change `TargetFramework` in the csproj if you need an older version.
