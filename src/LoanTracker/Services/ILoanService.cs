using LoanTracker.Models;

namespace LoanTracker.Services;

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
