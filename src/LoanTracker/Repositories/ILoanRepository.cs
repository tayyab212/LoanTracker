using LoanTracker.Models;

namespace LoanTracker.Repositories;

public interface ILoanRepository
{
    IReadOnlyList<Loan> GetAll();
    Loan? GetById(Guid id);
    void Add(Loan loan);
    void Update(Loan loan);
}
