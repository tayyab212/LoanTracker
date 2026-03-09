using LoanTracker.Models;
using LoanTracker.Repositories;
using LoanTracker.Validation;

namespace LoanTracker.Services;

public sealed class LoanService : ILoanService
{
    private readonly ILoanRepository _repository;

    public LoanService(ILoanRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<Loan> GetAllLoans() => _repository.GetAll();

    public IReadOnlyList<Loan> GetOutstandingLoans() => _repository.GetAll().Where(l => !l.IsRepaid).ToList();

    public IReadOnlyList<Loan> GetOutstandingLoansForBorrower(string borrowerName)
    {
        if (string.IsNullOrWhiteSpace(borrowerName)) return Array.Empty<Loan>();
        var name = borrowerName.Trim();
        return GetOutstandingLoans().Where(l => string.Equals(l.ColleagueName, name, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public Loan AddLoan(string colleagueName, decimal amount, string currency = "EUR", string? description = null)
    {
        var name = LoanValidation.ValidateColleagueName(colleagueName);
        var validatedAmount = LoanValidation.ValidateAmount(amount);
        var validatedCurrency = LoanValidation.ValidateCurrency(currency);
        var validatedDescription = LoanValidation.ValidateDescription(description);

        var loan = new Loan
        {
            Id = Guid.NewGuid(),
            ColleagueName = name,
            Amount = validatedAmount,
            AmountRepaid = 0,
            Currency = validatedCurrency,
            CreatedAt = DateTime.Now,
            Description = validatedDescription,
            IsRepaid = false
        };
        _repository.Add(loan);
        return loan;
    }

    public void MarkAsRepaid(Guid id)
    {
        var loan = _repository.GetById(id);
        if (loan == null)
            throw new InvalidOperationException($"Loan with id {id} not found.");

        loan.AmountRepaid = loan.Amount;
        loan.IsRepaid = true;
        loan.RepaidAt = DateTime.Now;
        _repository.Update(loan);
    }

    public void RecordPartialRepayment(Guid id, decimal amount)
    {
        var loan = _repository.GetById(id);
        if (loan == null)
            throw new InvalidOperationException($"Loan with id {id} not found.");
        if (loan.IsRepaid)
            throw new InvalidOperationException("This loan is already fully repaid.");
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Repayment amount must be positive.");
        if (amount > loan.AmountOutstanding)
            throw new ArgumentOutOfRangeException(nameof(amount), $"Repayment cannot exceed remaining amount ({loan.AmountOutstanding:N2} {loan.Currency}).");

        loan.AmountRepaid += amount;
        if (loan.AmountRepaid >= loan.Amount)
        {
            loan.IsRepaid = true;
            loan.RepaidAt = DateTime.Now;
        }
        _repository.Update(loan);
    }

    public IReadOnlyDictionary<string, decimal> GetTotalOutstandingByCurrency()
    {
        var result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var loan in GetOutstandingLoans())
        {
            var cur = loan.Currency;
            var current = result.TryGetValue(cur, out var s) ? s : 0;
            result[cur] = current + loan.AmountOutstanding;
        }
        return result;
    }

    public IReadOnlyDictionary<string, decimal> GetTotalLentByCurrency()
    {
        var result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var loan in GetAllLoans())
        {
            var cur = loan.Currency;
            var current = result.TryGetValue(cur, out var s) ? s : 0;
            result[cur] = current + loan.Amount;
        }
        return result;
    }

    public IReadOnlyDictionary<string, decimal> GetTotalPaidByCurrency()
    {
        var result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var loan in GetAllLoans())
        {
            if (loan.AmountRepaid <= 0) continue;
            var cur = loan.Currency;
            var current = result.TryGetValue(cur, out var s) ? s : 0;
            result[cur] = current + loan.AmountRepaid;
        }
        return result;
    }

    public decimal GetTotalOutstanding() => GetOutstandingLoans().Sum(l => l.AmountOutstanding);
}
