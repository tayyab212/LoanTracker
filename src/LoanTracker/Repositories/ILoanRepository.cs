using LoanTracker.Models;

namespace LoanTracker.Repositories;

/// <summary>Abstraction for persisting and retrieving loans (testability + extensibility).</summary>
public interface ILoanRepository
{
    IReadOnlyList<Loan> GetAll();
    Loan? GetById(Guid id);
    void Add(Loan loan);
    void Update(Loan loan);
}
