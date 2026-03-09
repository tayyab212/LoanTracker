namespace LoanTracker.Models;

public sealed class Loan
{
    public Guid Id { get; set; }
    public string ColleagueName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal AmountRepaid { get; set; }
    public string Currency { get; set; } = "EUR";
    public DateTime CreatedAt { get; set; }
    public string? Description { get; set; }
    public bool IsRepaid { get; set; }
    public DateTime? RepaidAt { get; set; }
    public decimal AmountOutstanding => Amount - AmountRepaid;
}
