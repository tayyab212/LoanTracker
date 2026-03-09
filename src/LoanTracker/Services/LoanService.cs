using LoanTracker.Models;
using LoanTracker.Repositories;
using LoanTracker.Validation;

namespace LoanTracker.Services;

/// <summary>Application service for loan operations; keeps domain logic testable.</summary>
public sealed class LoanService : ILoanService
{
    private readonly ILoanRepository _repository;

    public LoanService(ILoanRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public IReadOnlyList<Loan> GetAllLoans() => _repository.GetAll();

    public IReadOnlyList<Loan> GetOutstandingLoans() => _repository.GetAll().Where(l => !l.IsRepaid).ToList();

    /// <summary>Outstanding loans for a given borrower (name match is case-insensitive).</summary>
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
        var loan = new Loan { Id = Guid.NewGuid(), ColleagueName = name, Amount = validatedAmount, AmountRepaid = 0, Currency = validatedCurrency, CreatedAt = DateTime.Now, Description = validatedDescription, IsRepaid = false };
        _repository.Add(loan);
        return loan;
    }

    public void MarkAsRepaid(Guid id)
    {
        var loan = _repository.GetById(id);
        if (loan == null) throw new InvalidOperationException($"Loan with id {id} not found.");
        loan.AmountRepaid = loan.Amount;
        loan.IsRepaid = true;
        loan.RepaidAt = DateTime.Now;
        _repository.Update(loan);
    }

    /// <summary>Record a partial repayment. When total repaid reaches Amount, loan is marked fully repaid.</summary>
    public void RecordPartialRepayment(Guid id, decimal amount)
    {
        var loan = _repository.GetById(id);
        if (loan == null) throw new InvalidOperationException($"Loan with id {id} not found.");
        if (loan.IsRepaid) throw new InvalidOperationException("This loan is already fully repaid.");
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Repayment amount must be positive.");
        if (amount > loan.AmountOutstanding) throw new ArgumentOutOfRangeException(nameof(amount), $"Repayment cannot exceed remaining amount ({loan.AmountOutstanding:N2} {loan.Currency}).");
        loan.AmountRepaid += amount;
        if (loan.AmountRepaid >= loan.Amount) { loan.IsRepaid = true; loan.RepaidAt = DateTime.Now; }
        _repository.Update(loan);
    }

    /// <summary>Total outstanding per currency (remaining amount on unpaid loans).</summary>
    public IReadOnlyDictionary<string, decimal> GetTotalOutstandingByCurrency()
    {
        var dict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var loan in GetOutstandingLoans())
        {
            dict.TryGetValue(loan.Currency, out var sum);
            dict[loan.Currency] = sum + loan.AmountOutstanding;
        }
        return dict;
    }

    /// <summary>Total lent (all loans) per currency.</summary>
    public IReadOnlyDictionary<string, decimal> GetTotalLentByCurrency()
    {
        var dict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var loan in GetAllLoans())
        {
            dict.TryGetValue(loan.Currency, out var sum);
            dict[loan.Currency] = sum + loan.Amount;
        }
        return dict;
    }

    /// <summary>Total paid back (sum of AmountRepaid) per currency.</summary>
    public IReadOnlyDictionary<string, decimal> GetTotalPaidByCurrency()
    {
        var dict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var loan in GetAllLoans())
        {
            if (loan.AmountRepaid <= 0) continue;
            dict.TryGetValue(loan.Currency, out var sum);
            dict[loan.Currency] = sum + loan.AmountRepaid;
        }
        return dict;
    }

    /// <summary>Sum of all outstanding amounts (ignores currency). Prefer GetTotalOutstandingByCurrency for multi-currency.</summary>
    public decimal GetTotalOutstanding() => GetOutstandingLoans().Sum(l => l.AmountOutstanding);
}
