namespace LoanTracker.Validation;

/// <summary>Input validation rules and limits for loans.</summary>
public static class LoanValidation
{
    public const int MinBorrowerNameLength = 2;
    public const int MaxColleagueNameLength = 200;
    public const int MaxDescriptionLength = 500;
    public const decimal MaxAmount = 999_999.99m;
    public const int MaxDecimalPlaces = 4;

    /// <summary>Supported ISO currency codes. Totals are calculated per currency.</summary>
    public static readonly IReadOnlySet<string> SupportedCurrencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "EUR", "USD", "GBP", "PKR" };

    /// <summary>Validates currency against supported list. Returns uppercase code. Empty defaults to EUR.</summary>
    public static string ValidateCurrency(string? currency)
    {
        var c = currency?.Trim();
        if (string.IsNullOrEmpty(c)) return "EUR";
        var upper = c.ToUpperInvariant();
        if (!SupportedCurrencies.Contains(upper))
            throw new ArgumentException("Please choose a supported currency: EUR, USD, GBP, or PKR.");
        return upper;
    }

    /// <summary>Validates borrower name: letters, spaces, hyphens, apostrophes only; 2–200 chars; at least one letter. Normalizes multiple spaces.</summary>
    public static string ValidateColleagueName(string? name)
    {
        var n = NormalizeBorrowerName(name);
        if (string.IsNullOrEmpty(n)) throw new ArgumentException("Borrower name is required.");
        if (n.Length < MinBorrowerNameLength) throw new ArgumentException($"Borrower name must be at least {MinBorrowerNameLength} characters.");
        if (n.Length > MaxColleagueNameLength) throw new ArgumentException($"Borrower name must be at most {MaxColleagueNameLength} characters.");
        if (!n.Any(char.IsLetter)) throw new ArgumentException("Borrower name must contain at least one letter.");
        foreach (var c in n)
        {
            if (char.IsLetter(c) || c == ' ' || c == '-' || c == '\'') continue;
            throw new ArgumentException("Borrower name can only contain letters, spaces, hyphens and apostrophes (e.g. O'Brien, Jean-Pierre).");
        }
        return n;
    }

    /// <summary>Trims and collapses multiple spaces to one.</summary>
    private static string NormalizeBorrowerName(string? value)
    {
        if (value == null) return string.Empty;
        var t = value.Trim();
        if (string.IsNullOrEmpty(t)) return t;
        var parts = t.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', parts);
    }

    /// <summary>Validates amount. Throws if out of range or too many decimal places.</summary>
    public static decimal ValidateAmount(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
        if (amount > MaxAmount) throw new ArgumentOutOfRangeException(nameof(amount), $"Amount must not exceed {MaxAmount:N2}.");
        var bits = decimal.GetBits(amount);
        var scale = (bits[3] >> 16) & 0xFF;
        if (scale > MaxDecimalPlaces) throw new ArgumentOutOfRangeException(nameof(amount), $"Amount may have at most {MaxDecimalPlaces} decimal places.");
        return amount;
    }

    /// <summary>Validates optional description. Returns null or trimmed value (max length).</summary>
    public static string? ValidateDescription(string? description)
    {
        var d = description?.Trim();
        if (string.IsNullOrEmpty(d)) return null;
        if (d.Length > MaxDescriptionLength) throw new ArgumentException($"Note must be at most {MaxDescriptionLength} characters.");
        return d;
    }
}
