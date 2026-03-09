using System.Text.Json;
using LoanTracker.Models;

namespace LoanTracker.Repositories;

/// <summary>Stores loans in a single JSON file for simplicity and readability.</summary>
public sealed class JsonLoanRepository : ILoanRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _filePath;
    private readonly object _lock = new();

    public JsonLoanRepository(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    public IReadOnlyList<Loan> GetAll()
    {
        lock (_lock)
        {
            if (!File.Exists(_filePath)) return Array.Empty<Loan>();
            var json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return Array.Empty<Loan>();
            var list = JsonSerializer.Deserialize<List<Loan>>(json);
            return (IReadOnlyList<Loan>)(list ?? new List<Loan>());
        }
    }

    public Loan? GetById(Guid id)
    {
        return GetAll().FirstOrDefault(l => l.Id == id);
    }

    public void Add(Loan loan)
    {
        lock (_lock)
        {
            var list = GetAll().ToList();
            list.Add(loan);
            Save(list);
        }
    }

    public void Update(Loan loan)
    {
        lock (_lock)
        {
            var list = GetAll().ToList();
            var idx = list.FindIndex(l => l.Id == loan.Id);
            if (idx < 0) return;
            list[idx] = loan;
            Save(list);
        }
    }

    private void Save(List<Loan> list)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(list, JsonOptions));
    }
}
