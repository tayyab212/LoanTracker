namespace LoanTracker.Models;

/// <summary>Represents a loan given to a colleague (e.g. lunch money).</summary>
public sealed class Loan
{
    public Guid Id { get; set; }
    public string ColleagueName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    /// <summary>Total repaid so far. When &gt;= Amount, loan is fully repaid.</summary>
    public decimal AmountRepaid { get; set; }
    public string Currency { get; set; } = "EUR";
    public DateTime CreatedAt { get; set; }
    public string? Description { get; set; }
    public bool IsRepaid { get; set; }
    public DateTime? RepaidAt { get; set; }
    /// <summary>Remaining amount owed (Amount - AmountRepaid).</summary>
    public decimal AmountOutstanding => Amount - AmountRepaid;
}
