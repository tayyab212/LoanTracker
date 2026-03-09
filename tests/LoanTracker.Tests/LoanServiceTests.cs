using LoanTracker.Models;
using LoanTracker.Repositories;
using LoanTracker.Services;

namespace LoanTracker.Tests;

public class LoanServiceTests
{
    [Fact]
    public void AddLoan_StoresLoan_AndReturnsIt()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 10.50m, "EUR", "Lunch");
        Assert.NotEqual(Guid.Empty, loan.Id);
        Assert.Equal("Daniel", loan.ColleagueName);
        Assert.Equal(10.50m, loan.Amount);
        Assert.Equal("EUR", loan.Currency);
        Assert.Equal("Lunch", loan.Description);
        Assert.False(loan.IsRepaid);
        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void AddLoan_Throws_WhenNameEmpty()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<ArgumentException>(() => service.AddLoan("", 5m));
        Assert.Throws<ArgumentException>(() => service.AddLoan("  ", 5m));
    }

    [Fact]
    public void AddLoan_Throws_WhenNameIsOnlyNumbers()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<ArgumentException>(() => service.AddLoan("123", 5m));
    }

    [Fact]
    public void AddLoan_Throws_WhenNameContainsDigitsOrInvalidSymbols()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<ArgumentException>(() => service.AddLoan("Daniel2", 5m));
        Assert.Throws<ArgumentException>(() => service.AddLoan("Room 101", 5m));
        Assert.Throws<ArgumentException>(() => service.AddLoan("John@Doe", 5m));
    }

    [Fact]
    public void AddLoan_Throws_WhenNameTooShort()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<ArgumentException>(() => service.AddLoan("A", 5m));
    }

    [Fact]
    public void AddLoan_Accepts_RealisticNames()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 5m);
        Assert.Equal("Daniel", loan.ColleagueName);
        var loan2 = service.AddLoan("Jean-Pierre", 5m);
        Assert.Equal("Jean-Pierre", loan2.ColleagueName);
        var loan3 = service.AddLoan("O'Brien", 5m);
        Assert.Equal("O'Brien", loan3.ColleagueName);
        var loan4 = service.AddLoan("Mary Jane", 5m);
        Assert.Equal("Mary Jane", loan4.ColleagueName);
        var loan5 = service.AddLoan("  Anna   Schmidt  ", 5m);
        Assert.Equal("Anna Schmidt", loan5.ColleagueName);
    }

    [Fact]
    public void AddLoan_Throws_WhenAmountNotPositive()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<ArgumentOutOfRangeException>(() => service.AddLoan("Daniel", 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.AddLoan("Daniel", -1m));
    }

    [Fact]
    public void GetOutstandingLoans_ReturnsOnlyUnrepaid()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        service.AddLoan("Daniel", 10m);
        service.AddLoan("Anna", 5m);
        service.MarkAsRepaid(repo.GetAll().First(l => l.ColleagueName == "Daniel").Id);
        var outstanding = service.GetOutstandingLoans();
        Assert.Single(outstanding);
        Assert.Equal("Anna", outstanding[0].ColleagueName);
    }

    [Fact]
    public void MarkAsRepaid_SetsRepaidAndRepaidAt()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 10m);
        service.MarkAsRepaid(loan.Id);
        var updated = repo.GetById(loan.Id);
        Assert.NotNull(updated);
        Assert.True(updated.IsRepaid);
        Assert.NotNull(updated.RepaidAt);
    }

    [Fact]
    public void MarkAsRepaid_Throws_WhenNotFound()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<InvalidOperationException>(() => service.MarkAsRepaid(Guid.NewGuid()));
    }

    [Fact]
    public void GetTotalOutstanding_SumsOnlyUnrepaid()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        service.AddLoan("Daniel", 10m);
        service.AddLoan("Anna", 5m);
        service.MarkAsRepaid(repo.GetAll().First(l => l.ColleagueName == "Daniel").Id);
        Assert.Equal(5m, service.GetTotalOutstanding());
    }

    [Fact]
    public void AddLoan_NormalisesCurrency_ToUppercase()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 5m, "usd");
        Assert.Equal("USD", loan.Currency);
    }

    [Fact]
    public void AddLoan_Throws_WhenCurrencyNotSupported()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<ArgumentException>(() => service.AddLoan("Daniel", 5m, "EU"));
        Assert.Throws<ArgumentException>(() => service.AddLoan("Daniel", 5m, "EURO"));
        Assert.Throws<ArgumentException>(() => service.AddLoan("Daniel", 5m, "XYZ"));
        Assert.Throws<ArgumentException>(() => service.AddLoan("Daniel", 5m, "ds"));
    }

    [Fact]
    public void AddLoan_Throws_WhenColleagueNameTooLong()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        var longName = new string('a', 201);
        Assert.Throws<ArgumentException>(() => service.AddLoan(longName, 5m));
    }

    [Fact]
    public void AddLoan_Throws_WhenAmountExceedsMax()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<ArgumentOutOfRangeException>(() => service.AddLoan("Daniel", 1_000_000m));
    }

    [Fact]
    public void AddLoan_Throws_WhenDescriptionTooLong()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        var longDesc = new string('x', 501);
        Assert.Throws<ArgumentException>(() => service.AddLoan("Daniel", 5m, "EUR", longDesc));
    }

    [Fact]
    public void AddLoan_EmptyCurrency_DefaultsToEur()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 5m, "  ");
        Assert.Equal("EUR", loan.Currency);
    }

    [Fact]
    public void AddLoan_Throws_WhenAmountHasTooManyDecimalPlaces()
    {
        var service = new LoanService(new InMemoryLoanRepository());
        Assert.Throws<ArgumentOutOfRangeException>(() => service.AddLoan("Daniel", 10.12345m));
    }

    [Fact]
    public void GetTotalOutstandingByCurrency_ReturnsTotalsPerCurrency()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        service.AddLoan("Daniel", 10m, "EUR");
        service.AddLoan("Anna", 5m, "EUR");
        service.AddLoan("Bob", 20m, "USD");
        var byCurrency = service.GetTotalOutstandingByCurrency();
        Assert.Equal(15m, byCurrency["EUR"]);
        Assert.Equal(20m, byCurrency["USD"]);
        Assert.Equal(2, byCurrency.Count);
    }

    [Fact]
    public void GetOutstandingLoansForBorrower_ReturnsOnlyOutstandingForThatName()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        service.AddLoan("Daniel", 10m, "EUR");
        service.AddLoan("daniel", 5m, "EUR");
        service.AddLoan("Anna", 3m, "EUR");
        service.MarkAsRepaid(repo.GetAll().First(l => l.Amount == 5m).Id);
        var danielLoans = service.GetOutstandingLoansForBorrower("Daniel");
        Assert.Single(danielLoans);
        Assert.Equal(10m, danielLoans[0].Amount);
        Assert.Empty(service.GetOutstandingLoansForBorrower("  "));
    }

    [Fact]
    public void RecordPartialRepayment_ReducesOutstanding()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 10m, "EUR");
        service.RecordPartialRepayment(loan.Id, 3m);
        var updated = repo.GetById(loan.Id);
        Assert.NotNull(updated);
        Assert.Equal(3m, updated.AmountRepaid);
        Assert.Equal(7m, updated.AmountOutstanding);
        Assert.False(updated.IsRepaid);
    }

    [Fact]
    public void RecordPartialRepayment_WhenTotalReachesAmount_MarksFullyRepaid()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 10m, "EUR");
        service.RecordPartialRepayment(loan.Id, 4m);
        service.RecordPartialRepayment(loan.Id, 6m);
        var updated = repo.GetById(loan.Id);
        Assert.NotNull(updated);
        Assert.True(updated.IsRepaid);
        Assert.Equal(10m, updated.AmountRepaid);
    }

    [Fact]
    public void RecordPartialRepayment_Throws_WhenAmountExceedsRemaining()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 10m, "EUR");
        Assert.Throws<ArgumentOutOfRangeException>(() => service.RecordPartialRepayment(loan.Id, 11m));
    }

    [Fact]
    public void GetTotalOutstandingByCurrency_WithPartialRepayment_SumsRemainingOnly()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 10m, "EUR");
        service.RecordPartialRepayment(loan.Id, 4m);
        var byCurrency = service.GetTotalOutstandingByCurrency();
        Assert.Equal(6m, byCurrency["EUR"]);
    }

    [Fact]
    public void GetTotalPaidByCurrency_IncludesPartialRepayments()
    {
        var repo = new InMemoryLoanRepository();
        var service = new LoanService(repo);
        var loan = service.AddLoan("Daniel", 10m, "EUR");
        service.RecordPartialRepayment(loan.Id, 3m);
        var byCurrency = service.GetTotalPaidByCurrency();
        Assert.Equal(3m, byCurrency["EUR"]);
    }
}
