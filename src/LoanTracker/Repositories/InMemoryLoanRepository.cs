using LoanTracker.Models;

namespace LoanTracker.Repositories;

/// <summary>In-memory implementation for testing.</summary>
public sealed class InMemoryLoanRepository : ILoanRepository
{
    private readonly List<Loan> _loans = new();

    public IReadOnlyList<Loan> GetAll() => _loans.ToList();

    public Loan? GetById(Guid id) => _loans.FirstOrDefault(l => l.Id == id);

    public void Add(Loan loan) => _loans.Add(loan);

    public void Update(Loan loan)
    {
        var idx = _loans.FindIndex(l => l.Id == loan.Id);
        if (idx >= 0) _loans[idx] = loan;
    }
}
