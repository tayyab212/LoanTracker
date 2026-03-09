using LoanTracker.Models;

namespace LoanTracker.Services;

/// <summary>Application service for loan operations. Abstraction for testability and extensibility (e.g. console, API).</summary>
public interface ILoanService
{
    IReadOnlyList<Loan> GetAllLoans();
    IReadOnlyList<Loan> GetOutstandingLoans();
    IReadOnlyList<Loan> GetOutstandingLoansForBorrower(string borrowerName);
    Loan AddLoan(string colleagueName, decimal amount, string currency = "EUR", string? description = null);
    void MarkAsRepaid(Guid id);
    void RecordPartialRepayment(Guid id, decimal amount);
    IReadOnlyDictionary<string, decimal> GetTotalOutstandingByCurrency();
    IReadOnlyDictionary<string, decimal> GetTotalLentByCurrency();
    IReadOnlyDictionary<string, decimal> GetTotalPaidByCurrency();
    decimal GetTotalOutstanding();
}
