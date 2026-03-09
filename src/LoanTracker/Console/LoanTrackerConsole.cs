using System.Globalization;
using Microsoft.Extensions.Logging;
using LoanTracker.Models;
using LoanTracker.Services;
using LoanTracker.Validation;

namespace LoanTracker.Console;

public sealed class LoanTrackerConsole
{
    private readonly ILoanService _service;
    private readonly ILogger<LoanTrackerConsole> _logger;

    public LoanTrackerConsole(ILoanService service, ILogger<LoanTrackerConsole> logger)
    {
        _service = service;
        _logger = logger;
    }

    public void Run()
    {
        while (true)
        {
            System.Console.WriteLine("  1) Add a new loan");
            System.Console.WriteLine("  2) View all loans");
            System.Console.WriteLine("  3) View outstanding loans");
            System.Console.WriteLine("  4) Mark a loan as repaid (full)");
            System.Console.WriteLine("  5) Partial repayment");
            System.Console.WriteLine("  6) Exit");
            System.Console.WriteLine();
            System.Console.Write("  What would you like to do? [1-6]: ");

            var input = System.Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                System.Console.WriteLine("  Please enter a number from 1 to 6.");
                System.Console.WriteLine();
                continue;
            }

            if (input == "6")
            {
                _logger.LogInformation("Application exiting.");
                System.Console.WriteLine();
                System.Console.WriteLine("  Thanks for using Loan Tracker. Bye!");
                System.Console.WriteLine();
                return;
            }

            if (input == "1") AddLoan();
            else if (input == "2") ViewAllLoans();
            else if (input == "3") ViewOutstandingLoans();
            else if (input == "4") MarkRepaid();
            else if (input == "5") PartialRepayment();
            else
            {
                System.Console.WriteLine("  Invalid option. Please choose 1, 2, 3, 4, 5, or 6.");
            }

            System.Console.WriteLine();
        }
    }

    private void AddLoan()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("  -- New loan --");
        System.Console.WriteLine("  (Type 'cancel' or 'q' to go back.)");
        System.Console.WriteLine();

        var name = ReadBorrowerName();
        if (name == null) return;

        var existing = _service.GetOutstandingLoansForBorrower(name);
        if (existing.Count > 0)
        {
            System.Console.WriteLine();
            System.Console.WriteLine($"  {name} already has {existing.Count} outstanding loan(s):");
            foreach (var loan in existing)
            {
                var descPart = string.IsNullOrEmpty(loan.Description) ? "" : " - " + loan.Description;
                System.Console.WriteLine($"    - {loan.Amount:N2} {loan.Currency}{descPart}");
            }
            System.Console.Write("  Add another loan for this person? (y/n): ");
            var confirm = System.Console.ReadLine()?.Trim();
            if (IsCancel(confirm)) return;
            if (string.Equals(confirm, "n", StringComparison.OrdinalIgnoreCase))
            {
                System.Console.WriteLine("  Cancelled.");
                return;
            }
            if (!string.Equals(confirm, "y", StringComparison.OrdinalIgnoreCase))
            {
                ShowError("Please enter y or n.");
                return;
            }
            System.Console.WriteLine();
        }

        var amount = ReadAmount();
        if (amount == null) return;

        var currency = ReadCurrency();
        if (currency == null) return;

        string? desc = null;
        System.Console.Write("  Note (optional): ");
        var noteInput = System.Console.ReadLine()?.Trim();
        if (IsCancel(noteInput)) return;
        if (!string.IsNullOrEmpty(noteInput))
        {
            try
            {
                desc = LoanValidation.ValidateDescription(noteInput);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
                return;
            }
        }

        try
        {
            var loan = _service.AddLoan(name, amount.Value, currency, desc);
            _logger.LogInformation("Loan added. Borrower={Borrower}, Amount={Amount}, Currency={Currency}", loan.ColleagueName, loan.Amount, loan.Currency);
            System.Console.WriteLine();
            System.Console.WriteLine($"  Done. {loan.ColleagueName} owes you {loan.Amount:N2} {loan.Currency}. Added to your list.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Loan add failed");
            ShowError(ex.Message);
        }
    }

    private void ShowError(string message)
    {
        System.Console.WriteLine("  ! " + message + " Try again.");
        System.Console.WriteLine();
    }

    private static bool IsCancel(string? input)
    {
        return string.Equals(input, "cancel", StringComparison.OrdinalIgnoreCase) || input == "q";
    }

    private string? ReadBorrowerName()
    {
        System.Console.Write("  Borrower name: ");
        var input = System.Console.ReadLine()?.Trim();
        if (IsCancel(input)) return null;
        try
        {
            return LoanValidation.ValidateColleagueName(input);
        }
        catch (ArgumentException ex)
        {
            ShowError(ex.Message);
            return null;
        }
    }

    private decimal? ReadAmount()
    {
        System.Console.Write("  Amount (e.g. 10.50): ");
        var input = System.Console.ReadLine()?.Trim();
        if (IsCancel(input)) return null;
        if (string.IsNullOrEmpty(input)) { ShowError("Amount is required."); return null; }
        if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)) { ShowError("Please enter a valid number."); return null; }
        try
        {
            LoanValidation.ValidateAmount(value);
            return value;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ShowError(ex.Message);
            return null;
        }
    }

    private string? ReadCurrency()
    {
        System.Console.Write("  Currency (EUR, USD, GBP, PKR) ");
        var input = System.Console.ReadLine()?.Trim();
        if (IsCancel(input)) return null;
        if (string.IsNullOrEmpty(input)) return "EUR";
        try
        {
            return LoanValidation.ValidateCurrency(input);
        }
        catch (ArgumentException ex)
        {
            ShowError(ex.Message);
            return null;
        }
    }

    private static int? AskForLoanNumber(int maxCount, string action)
    {
        System.Console.Write($"  Enter the number of the loan to {action} (1-{maxCount}), or 0 to cancel: ");
        var input = System.Console.ReadLine()?.Trim();
        if (IsCancel(input) || string.IsNullOrEmpty(input))
        {
            System.Console.WriteLine("  Cancelled.");
            return null;
        }
        if (!int.TryParse(input, out var num) || num < 0 || num > maxCount)
        {
            System.Console.WriteLine($"  Please enter a number between 1 and {maxCount}, or 0 to cancel.");
            return null;
        }
        if (num == 0)
        {
            System.Console.WriteLine("  Cancelled.");
            return null;
        }
        return num;
    }

    private static string FormatTotals(IReadOnlyDictionary<string, decimal> byCurrency)
    {
        if (byCurrency.Count == 0) return "-";
        var parts = new List<string>();
        foreach (var kv in byCurrency.OrderBy(k => k.Key))
            parts.Add($"{kv.Value:N2} {kv.Key}");
        return string.Join(", ", parts);
    }

    private void ViewAllLoans()
    {
        var loans = _service.GetAllLoans().OrderByDescending(x => x.CreatedAt).ToList();
        System.Console.WriteLine();
        System.Console.WriteLine("  -- All loans --");
        System.Console.WriteLine();

        if (loans.Count == 0)
        {
            System.Console.WriteLine("  You don't have any loans yet. Add your first one with option 1.");
            return;
        }

        PrintTable(loans, showNumber: false);
        System.Console.WriteLine();
        System.Console.WriteLine("  ----------------------------------------");
        System.Console.WriteLine("  Total lent:      " + FormatTotals(_service.GetTotalLentByCurrency()));
        System.Console.WriteLine("  Total paid:      " + FormatTotals(_service.GetTotalPaidByCurrency()));
        System.Console.WriteLine("  Total outstanding: " + FormatTotals(_service.GetTotalOutstandingByCurrency()));
    }

    private void ViewOutstandingLoans()
    {
        var loans = _service.GetOutstandingLoans().OrderByDescending(x => x.CreatedAt).ToList();
        System.Console.WriteLine();
        System.Console.WriteLine("  -- Outstanding loans --");
        System.Console.WriteLine();

        if (loans.Count == 0)
        {
            System.Console.WriteLine("  All clear. No one owes you money right now.");
            return;
        }

        PrintTable(loans, showNumber: false);
        System.Console.WriteLine();
        System.Console.WriteLine("  ----------------------------------------");
        System.Console.WriteLine("  Total: " + FormatTotals(_service.GetTotalOutstandingByCurrency()));
    }

    private void MarkRepaid()
    {
        var loans = _service.GetOutstandingLoans().OrderByDescending(x => x.CreatedAt).ToList();
        System.Console.WriteLine();
        System.Console.WriteLine("  -- Mark a loan as repaid --");
        System.Console.WriteLine();

        if (loans.Count == 0)
        {
            System.Console.WriteLine("  No outstanding loans to mark.");
            return;
        }

        PrintTable(loans, showNumber: true);
        System.Console.WriteLine();
        var num = AskForLoanNumber(loans.Count, "mark as repaid");
        if (num == null) return;
        var loan = loans[num.Value - 1];
        try
        {
            _service.MarkAsRepaid(loan.Id);
            _logger.LogInformation("Loan marked repaid. Borrower={Borrower}, Amount={Amount}", loan.ColleagueName, loan.Amount);
            System.Console.WriteLine();
            System.Console.WriteLine($"  Done. {loan.ColleagueName}'s loan of {loan.Amount:N2} {loan.Currency} has been marked as fully repaid.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Mark repaid failed");
            System.Console.WriteLine("  Error: " + ex.Message);
        }
    }

    private void PartialRepayment()
    {
        var loans = _service.GetOutstandingLoans().OrderByDescending(x => x.CreatedAt).ToList();
        System.Console.WriteLine();
        System.Console.WriteLine("  -- Partial repayment --");
        System.Console.WriteLine();

        if (loans.Count == 0)
        {
            System.Console.WriteLine("  No outstanding loans.");
            return;
        }

        PrintTable(loans, showNumber: true);
        System.Console.WriteLine();
        var num = AskForLoanNumber(loans.Count, "add a partial repayment to");
        if (num == null) return;
        var loan = loans[num.Value - 1];
        var remaining = loan.AmountOutstanding;
        System.Console.WriteLine();
        System.Console.WriteLine($"  Remaining: {remaining:N2} {loan.Currency}");

        decimal repayAmount;
        while (true)
        {
            System.Console.Write("  Amount to repay: ");
            var s = System.Console.ReadLine()?.Trim();
            if (IsCancel(s)) { System.Console.WriteLine("  Cancelled."); return; }
            if (string.IsNullOrEmpty(s)) { ShowError("Amount is required."); continue; }
            if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out repayAmount))
            {
                ShowError("Please enter a valid number.");
                continue;
            }
            if (repayAmount <= 0) { ShowError("Amount must be positive."); continue; }
            if (repayAmount > remaining)
            {
                ShowError($"Amount cannot exceed remaining ({remaining:N2} {loan.Currency}).");
                continue;
            }
            break;
        }

        try
        {
            _service.RecordPartialRepayment(loan.Id, repayAmount);
            _logger.LogInformation("Partial repayment. Borrower={Borrower}, Amount={Amount}", loan.ColleagueName, repayAmount);
            System.Console.WriteLine();
            var stillOwed = remaining - repayAmount;
            if (stillOwed <= 0)
                System.Console.WriteLine($"  Done. {loan.ColleagueName}'s loan is now fully repaid.");
            else
                System.Console.WriteLine($"  Done. {repayAmount:N2} {loan.Currency} recorded. {loan.ColleagueName} still owes {stillOwed:N2} {loan.Currency}.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Partial repayment failed");
            System.Console.WriteLine("  Error: " + ex.Message);
        }
    }

    private static string Cell(string text, int width)
    {
        if (string.IsNullOrEmpty(text)) return "".PadRight(width);
        if (text.Length <= width) return text.PadRight(width);
        return (text.Substring(0, width - 2) + "..").PadRight(width);
    }

    private void PrintTable(IReadOnlyList<Loan> loans, bool showNumber)
    {
        const int colNo = 4, colName = 18, colAmount = 20, colDate = 12, colNote = 22;
        var sep = "  " + new string('-', 72);

        if (showNumber)
            System.Console.WriteLine("  " + Cell("No.", colNo) + Cell("Name", colName) + Cell("Amount", colAmount) + Cell("Date", colDate) + Cell("Note", colNote) + "Status");
        else
            System.Console.WriteLine("  " + Cell("Name", colName) + Cell("Amount", colAmount) + Cell("Date", colDate) + Cell("Note", colNote) + "Status");
        System.Console.WriteLine(sep);

        for (var i = 0; i < loans.Count; i++)
        {
            var l = loans[i];
            var name = Cell(l.ColleagueName, colName);
            var amountStr = l.IsRepaid ? $"{l.Amount:N2} {l.Currency}" : $"{l.AmountOutstanding:N2} of {l.Amount:N2} {l.Currency}";
            var amount = Cell(amountStr, colAmount);
            var date = Cell(l.CreatedAt.ToString("dd-MMM-yy", CultureInfo.InvariantCulture), colDate);
            var noteText = string.IsNullOrEmpty(l.Description) ? "-" : l.Description;
            var note = Cell(noteText, colNote);
            var status = l.IsRepaid ? (l.RepaidAt.HasValue ? "Repaid " + l.RepaidAt.Value.ToString("dd-MMM-yy") : "Repaid") : "Outstanding";

            if (showNumber)
                System.Console.WriteLine("  " + Cell((i + 1).ToString(), colNo) + name + amount + date + note + status);
            else
                System.Console.WriteLine("  " + name + amount + date + note + status);
        }
    }
}
