namespace LoanTracker.Validation;

public static class LoanValidation
{
    public const int MinBorrowerNameLength = 2;
    public const int MaxColleagueNameLength = 200;
    public const int MaxDescriptionLength = 500;
    public const decimal MaxAmount = 999_999.99m;
    public const int MaxDecimalPlaces = 4;

    public static readonly IReadOnlySet<string> SupportedCurrencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "EUR", "USD", "GBP", "PKR" };

    public static string ValidateCurrency(string? currency)
    {
        var trimmed = (currency ?? "").Trim();
        if (trimmed.Length == 0) return "EUR";
        var upper = trimmed.ToUpperInvariant();
        if (!SupportedCurrencies.Contains(upper))
            throw new ArgumentException("Please choose a supported currency: EUR, USD, GBP, or PKR.");
        return upper;
    }

    public static string ValidateColleagueName(string? name)
    {
        var normalized = NormalizeBorrowerName(name);
        if (normalized.Length == 0) throw new ArgumentException("Borrower name is required.");
        if (normalized.Length < MinBorrowerNameLength) throw new ArgumentException($"Borrower name must be at least {MinBorrowerNameLength} characters.");
        if (normalized.Length > MaxColleagueNameLength) throw new ArgumentException($"Borrower name must be at most {MaxColleagueNameLength} characters.");
        if (!normalized.Any(char.IsLetter)) throw new ArgumentException("Borrower name must contain at least one letter.");
        foreach (var ch in normalized)
        {
            if (IsAllowedNameChar(ch)) continue;
            throw new ArgumentException("Borrower name can only contain letters, spaces, hyphens and apostrophes (e.g. O'Brien, Jean-Pierre).");
        }
        return normalized;
    }

    private static bool IsAllowedNameChar(char ch)
    {
        return char.IsLetter(ch) || ch == ' ' || ch == '-' || ch == '\'';
    }

    private static string NormalizeBorrowerName(string? value)
    {
        if (value == null) return string.Empty;
        var trimmed = value.Trim();
        if (trimmed.Length == 0) return trimmed;
        var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', parts);
    }

    public static decimal ValidateAmount(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
        if (amount > MaxAmount) throw new ArgumentOutOfRangeException(nameof(amount), $"Amount must not exceed {MaxAmount:N2}.");
        var decimalPlaces = GetDecimalPlaces(amount);
        if (decimalPlaces > MaxDecimalPlaces) throw new ArgumentOutOfRangeException(nameof(amount), $"Amount may have at most {MaxDecimalPlaces} decimal places.");
        return amount;
    }

    private static int GetDecimalPlaces(decimal value)
    {
        var bits = decimal.GetBits(value);
        var scale = (bits[3] >> 16) & 0xFF;
        return (int)scale;
    }

    public static string? ValidateDescription(string? description)
    {
        var trimmed = (description ?? "").Trim();
        if (trimmed.Length == 0) return null;
        if (trimmed.Length > MaxDescriptionLength) throw new ArgumentException($"Note must be at most {MaxDescriptionLength} characters.");
        return trimmed;
    }
}
