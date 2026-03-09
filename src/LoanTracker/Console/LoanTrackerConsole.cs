using System.Globalization;
using Microsoft.Extensions.Logging;
using LoanTracker.Models;
using LoanTracker.Services;
using LoanTracker.Validation;

namespace LoanTracker.Console;

/// <summary>Console presentation: menu and user input/output. Depends on ILoanService for testability and extensibility.</summary>
public sealed class LoanTrackerConsole
{
    private readonly ILoanService _service;
    private readonly ILogger _logger;

    public LoanTrackerConsole(ILoanService service, ILogger logger)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Run()
    {
        while (true)
        {
            WriteMenu();
            var input = ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input)) { _logger.LogDebug("Menu: empty input"); WriteLine("  Please enter a number from 1 to 6."); WriteLine(); continue; }
            _logger.LogDebug("Menu choice. Option={Option}", input);
            if (!Dispatch(input)) return;
            WriteLine();
        }
    }

    private void WriteMenu()
    {
        WriteLine("  1) Add a new loan");
        WriteLine("  2) View all loans");
        WriteLine("  3) View outstanding loans");
        WriteLine("  4) Mark a loan as repaid (full)");
        WriteLine("  5) Partial repayment");
        WriteLine("  6) Exit");
        WriteLine();
        Write("  What would you like to do? [1-6]: ");
    }

    /// <returns>False to exit, true to continue.</returns>
    private bool Dispatch(string input)
    {
        switch (input)
        {
            case "1": AddLoan(); return true;
            case "2": _logger.LogDebug("View all loans"); ViewAllLoans(); return true;
            case "3": _logger.LogDebug("View outstanding loans"); ViewOutstandingLoans(); return true;
            case "4": MarkRepaid(); return true;
            case "5": _logger.LogDebug("Partial repayment"); PartialRepayment(); return true;
            case "6": _logger.LogInformation("Application exiting."); WriteExit(); return false;
            default: _logger.LogWarning("Invalid menu option. Option={Option}", input); WriteLine("  Invalid option. Please choose 1, 2, 3, 4, 5, or 6."); return true;
        }
    }

    private void AddLoan()
    {
        WriteLine(); WriteLine("  —— New loan ——"); WriteLine("  (Type 'cancel' at any time to go back.)"); WriteLine();
        string? name = null;
        while (true)
        {
            Write("  Borrower name: ");
            var input = ReadLine()?.Trim();
            if (IsCancel(input)) { _logger.LogDebug("AddLoan cancelled at borrower name"); return; }
            try { name = LoanValidation.ValidateColleagueName(input); _logger.LogDebug("Borrower name validated. Borrower={Borrower}", input); break; }
            catch (ArgumentException ex) { _logger.LogWarning(ex, "Validation failed. Field=BorrowerName, Input={Input}", input); ShowError(ex.Message); }
        }
        var existingOutstanding = _service.GetOutstandingLoansForBorrower(name!);
        if (existingOutstanding.Count > 0)
        {
            _logger.LogDebug("Borrower has existing outstanding loans. Borrower={Borrower}, Count={Count}", name, existingOutstanding.Count);
            WriteLine(); WriteLine($"  {name} already has {existingOutstanding.Count} outstanding loan(s):");
            foreach (var loan in existingOutstanding) WriteLine($"    · {loan.Amount:N2} {loan.Currency}" + (string.IsNullOrEmpty(loan.Description) ? "" : $" — {loan.Description}"));
            while (true)
            {
                Write("  Add another loan for this person? (y/n): ");
                var confirm = ReadLine()?.Trim();
                if (IsCancel(confirm)) return;
                if (string.Equals(confirm, "n", StringComparison.OrdinalIgnoreCase)) { _logger.LogDebug("AddLoan cancelled: user chose not to add another loan"); WriteLine("  Cancelled."); return; }
                if (string.Equals(confirm, "y", StringComparison.OrdinalIgnoreCase)) break;
                ShowError("Please enter y (yes) or n (no).");
            }
            WriteLine();
        }
        decimal amount = 0;
        while (true)
        {
            Write("  Amount (e.g. 10.50): ");
            var amountInput = ReadLine()?.Trim();
            if (IsCancel(amountInput)) { _logger.LogDebug("AddLoan cancelled at amount"); return; }
            if (string.IsNullOrEmpty(amountInput)) { _logger.LogDebug("Amount empty"); ShowError("Amount is required."); continue; }
            if (!decimal.TryParse(amountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out amount)) { _logger.LogWarning("Amount parse failed. Input={Input}", amountInput); ShowError("Please enter a valid number (e.g. 10.50)."); continue; }
            try { amount = LoanValidation.ValidateAmount(amount); break; }
            catch (ArgumentOutOfRangeException ex) { _logger.LogWarning(ex, "Amount validation failed. Amount={Amount}", amount); ShowError(ex.Message); }
        }
        string currency = "EUR";
        while (true)
        {
            Write("  Currency (EUR, USD, GBP, PKR) ");
            var input = ReadLine()?.Trim();
            if (IsCancel(input)) { _logger.LogDebug("AddLoan cancelled at currency"); return; }
            if (string.IsNullOrEmpty(input)) { currency = "EUR"; break; }
            try { currency = LoanValidation.ValidateCurrency(input); break; }
            catch (ArgumentException ex) { _logger.LogWarning(ex, "Currency validation failed. Input={Input}", input); ShowError(ex.Message); }
        }
        string? desc = null;
        while (true)
        {
            Write("  Note (optional; leave empty to skip): ");
            var input = ReadLine()?.Trim();
            if (IsCancel(input)) { _logger.LogDebug("AddLoan cancelled at note"); return; }
            if (string.IsNullOrEmpty(input)) break;
            try { desc = LoanValidation.ValidateDescription(input); break; }
            catch (ArgumentException ex) { _logger.LogWarning(ex, "Note validation failed. Input={Input}", input); ShowError(ex.Message); }
        }
        try
        {
            var loan = _service.AddLoan(name!, amount, currency, desc);
            _logger.LogInformation("Loan added. Borrower={Borrower}, Amount={Amount}, Currency={Currency}, LoanId={LoanId}", loan.ColleagueName, loan.Amount, loan.Currency, loan.Id);
            WriteLine(); WriteLine($"  Done. {loan.ColleagueName} owes you {loan.Amount:N2} {loan.Currency}. Added to your list.");
        }
        catch (Exception ex) { _logger.LogError(ex, "Loan add failed. Borrower={Borrower}, Amount={Amount}, Currency={Currency}", name, amount, currency); ShowError(ex.Message); }
    }

    private void ShowError(string message) { WriteLine("  ! " + message + " Please try again."); WriteLine(); }

    private static string FormatTotalsByCurrency(IReadOnlyDictionary<string, decimal> byCurrency)
    {
        if (byCurrency.Count == 0) return "—";
        return string.Join(", ", byCurrency.OrderBy(kv => kv.Key).Select(kv => $"{kv.Value:N2} {kv.Key}"));
    }

    private static bool IsCancel(string? input) => string.Equals(input, "cancel", StringComparison.OrdinalIgnoreCase) || input == "q";

    private void ViewAllLoans()
    {
        var loans = _service.GetAllLoans().OrderByDescending(x => x.CreatedAt).ToList();
        _logger.LogDebug("ViewAllLoans. LoanCount={Count}", loans.Count);
        WriteLine(); WriteLine("  —— All loans ——"); WriteLine();
        if (loans.Count == 0) { WriteLine("  You don't have any loans yet."); WriteLine("  Add your first one with option 1."); return; }
        PrintLoanTable(loans, showNumber: false);
        WriteLine(); WriteLine("  ----------------------------------------");
        WriteLine("  Total lent:      " + FormatTotalsByCurrency(_service.GetTotalLentByCurrency()));
        WriteLine("  Total paid:      " + FormatTotalsByCurrency(_service.GetTotalPaidByCurrency()));
        WriteLine("  Total outstanding: " + FormatTotalsByCurrency(_service.GetTotalOutstandingByCurrency()));
    }

    private void ViewOutstandingLoans()
    {
        var loans = _service.GetOutstandingLoans().OrderByDescending(x => x.CreatedAt).ToList();
        _logger.LogDebug("ViewOutstandingLoans. Count={Count}", loans.Count);
        WriteLine(); WriteLine("  —— Outstanding loans ——"); WriteLine();
        if (loans.Count == 0) { WriteLine("  All clear! No one owes you money right now."); return; }
        PrintLoanTable(loans, showNumber: false);
        WriteLine(); WriteLine("  ----------------------------------------");
        WriteLine("  Total: " + FormatTotalsByCurrency(_service.GetTotalOutstandingByCurrency()));
    }

    private void MarkRepaid()
    {
        var loans = _service.GetOutstandingLoans().OrderByDescending(x => x.CreatedAt).ToList();
        WriteLine(); WriteLine("  —— Mark a loan as repaid ——"); WriteLine();
        if (loans.Count == 0) { WriteLine("  There are no outstanding loans to mark."); return; }
        PrintLoanTable(loans, showNumber: true);
        WriteLine();
        if (!TryReadLoanNumber(loans.Count, out var num, "to mark as repaid")) return;
        var loan = loans[num - 1];
        try
        {
            _service.MarkAsRepaid(loan.Id);
            _logger.LogInformation("Loan marked repaid. Borrower={Borrower}, Amount={Amount}, Currency={Currency}, LoanId={LoanId}", loan.ColleagueName, loan.Amount, loan.Currency, loan.Id);
            WriteLine(); WriteLine($"  Done. {loan.ColleagueName}'s loan of {loan.Amount:N2} {loan.Currency} has been marked as fully repaid.");
        }
        catch (Exception ex) { _logger.LogError(ex, "Mark repaid failed. LoanId={LoanId}, Borrower={Borrower}", loan.Id, loan.ColleagueName); WriteLine("  Error: " + ex.Message); }
    }

    private void PartialRepayment()
    {
        var loans = _service.GetOutstandingLoans().OrderByDescending(x => x.CreatedAt).ToList();
        WriteLine(); WriteLine("  —— Partial repayment ——"); WriteLine();
        if (loans.Count == 0) { WriteLine("  There are no outstanding loans."); return; }
        PrintLoanTable(loans, showNumber: true);
        WriteLine();
        if (!TryReadLoanNumber(loans.Count, out var num, "for partial repayment")) return;
        var loan = loans[num - 1];
        var remaining = loan.AmountOutstanding;
        WriteLine(); WriteLine($"  Remaining: {remaining:N2} {loan.Currency}");
        decimal repayAmount = 0;
        while (true)
        {
            Write("  Amount to repay: ");
            var amountInput = ReadLine()?.Trim();
            if (IsCancel(amountInput)) { WriteLine("  Cancelled."); return; }
            if (string.IsNullOrEmpty(amountInput)) { ShowError("Amount is required."); continue; }
            if (!decimal.TryParse(amountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out repayAmount)) { ShowError("Please enter a valid number."); continue; }
            if (repayAmount <= 0) { ShowError("Amount must be positive."); continue; }
            if (repayAmount > remaining) { ShowError($"Amount cannot exceed remaining ({remaining:N2} {loan.Currency})."); continue; }
            break;
        }
        try
        {
            _service.RecordPartialRepayment(loan.Id, repayAmount);
            _logger.LogInformation("Partial repayment. Borrower={Borrower}, Amount={Amount}, Currency={Currency}, LoanId={LoanId}, RemainingAfter={Remaining}", loan.ColleagueName, repayAmount, loan.Currency, loan.Id, remaining - repayAmount);
            WriteLine();
            var stillOwed = remaining - repayAmount;
            if (stillOwed <= 0) WriteLine($"  Done. {loan.ColleagueName}'s loan is now fully repaid.");
            else WriteLine($"  Done. {repayAmount:N2} {loan.Currency} recorded. {loan.ColleagueName} still owes {stillOwed:N2} {loan.Currency}.");
        }
        catch (Exception ex) { _logger.LogError(ex, "Partial repayment failed. LoanId={LoanId}", loan.Id); WriteLine("  Error: " + ex.Message); }
    }

    private bool TryReadLoanNumber(int count, out int num, string? promptInfix = null)
    {
        num = 0;
        var infix = string.IsNullOrEmpty(promptInfix) ? "" : promptInfix + " ";
        while (true)
        {
            Write($"  Enter the number of the loan {infix}(1–{count}), or 0 to cancel: ");
            var input = ReadLine()?.Trim();
            if (IsCancel(input) || string.IsNullOrEmpty(input)) { _logger.LogDebug("Loan selection cancelled"); WriteLine("  Cancelled."); return false; }
            if (!int.TryParse(input, out num) || num < 0 || num > count) { _logger.LogWarning("Invalid loan number. Input={Input}, ExpectedRange=1-{Count}", input, count); WriteLine($"  → Please enter 1–{count} or 0 to cancel. Try again."); WriteLine(); continue; }
            if (num == 0) { WriteLine("  Cancelled."); return false; }
            return true;
        }
    }

    private void WriteExit()
    {
        WriteLine(); WriteLine("  Thanks for using Loan Tracker. Bye!"); WriteLine();
    }

    private void PrintLoanTable(IReadOnlyList<Loan> loans, bool showNumber)
    {
        const int colNo = 4, colName = 18, colAmount = 20, colDate = 12, colNote = 22, colStatus = 12;
        var headerNo = showNumber ? "No. ".PadRight(colNo) : "";
        WriteLine("  " + headerNo + "Name".PadRight(colName) + "Amount".PadRight(colAmount) + "Date".PadRight(colDate) + "Note".PadRight(colNote) + "Status");
        WriteLine("  " + (showNumber ? "".PadRight(colNo) : "") + "".PadRight(colName, '─') + "".PadRight(colAmount, '─') + "".PadRight(colDate, '─') + "".PadRight(colNote, '─') + "".PadRight(colStatus, '─'));
        for (var i = 0; i < loans.Count; i++)
        {
            var l = loans[i];
            var no = showNumber ? (i + 1).ToString().PadRight(colNo) : "";
            var name = (l.ColleagueName.Length <= colName ? l.ColleagueName : l.ColleagueName[..(colName - 2)] + "..").PadRight(colName);
            var amountStr = l.IsRepaid ? $"{l.Amount:N2} {l.Currency}" : $"{l.AmountOutstanding:N2} of {l.Amount:N2} {l.Currency}";
            var amount = (amountStr.Length <= colAmount ? amountStr : amountStr[..(colAmount - 2)] + "..").PadRight(colAmount);
            var date = l.CreatedAt.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).PadRight(colDate);
            var note = (string.IsNullOrEmpty(l.Description) ? "—" : (l.Description!.Length <= colNote ? l.Description : l.Description[..(colNote - 2)] + "..")).PadRight(colNote);
            var status = l.IsRepaid ? (l.RepaidAt.HasValue ? $"Repaid {l.RepaidAt:dd-MMM-yy}" : "Repaid") : "Outstanding";
            WriteLine("  " + no + name + amount + date + note + status);
        }
    }

    private static void WriteLine(string? value = null) => System.Console.WriteLine(value ?? "");
    private static void Write(string value) => System.Console.Write(value);
    private static string? ReadLine() => System.Console.ReadLine();
}
