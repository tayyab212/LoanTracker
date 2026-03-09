using LoanTracker.Models;
using LoanTracker.Repositories;

namespace LoanTracker.Tests;

public class JsonLoanRepositoryTests : IDisposable
{
    private readonly string _tempPath;

    public JsonLoanRepositoryTests()
    {
        _tempPath = Path.Combine(Path.GetTempPath(), "LoanTrackerTests", Guid.NewGuid().ToString("N") + ".json");
    }

    public void Dispose() { try { if (File.Exists(_tempPath)) File.Delete(_tempPath); } catch { } }

    [Fact]
    public void GetAll_ReturnsEmpty_WhenFileDoesNotExist()
    {
        var repo = new JsonLoanRepository(_tempPath);
        Assert.Empty(repo.GetAll());
    }

    [Fact]
    public void Add_AndGetAll_PersistsLoan()
    {
        var repo = new JsonLoanRepository(_tempPath);
        var loan = new Loan { Id = Guid.NewGuid(), ColleagueName = "Daniel", Amount = 10m, Currency = "EUR", CreatedAt = DateTime.Now, IsRepaid = false };
        repo.Add(loan);
        var all = repo.GetAll();
        Assert.Single(all);
        Assert.Equal(loan.Id, all[0].Id);
        Assert.Equal("Daniel", all[0].ColleagueName);
    }

    [Fact]
    public void Update_ModifiesPersistedLoan()
    {
        var repo = new JsonLoanRepository(_tempPath);
        var loan = new Loan { Id = Guid.NewGuid(), ColleagueName = "Daniel", Amount = 10m, Currency = "EUR", CreatedAt = DateTime.Now, IsRepaid = false };
        repo.Add(loan);
        loan.IsRepaid = true;
        loan.RepaidAt = DateTime.Now;
        repo.Update(loan);
        var loaded = repo.GetById(loan.Id);
        Assert.NotNull(loaded);
        Assert.True(loaded.IsRepaid);
        Assert.NotNull(loaded.RepaidAt);
    }
}
