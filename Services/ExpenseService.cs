using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services;

public class ExpenseService
{
    private readonly string _filePath;
    private readonly List<Expense> _expenses;

    public ExpenseService()
    {
        var folder = Path.Combine(Directory.GetCurrentDirectory(), "Data");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "expenses.json");

        _expenses = File.Exists(_filePath)
            ? JsonSerializer.Deserialize<List<Expense>>(
                File.ReadAllText(_filePath)) ?? new()
            : new();
    }

    private void Save()
    {
        File.WriteAllText(_filePath,
            JsonSerializer.Serialize(_expenses,
                new JsonSerializerOptions { WriteIndented = true }));
    }

    public List<Expense> GetAll() =>
        _expenses.OrderByDescending(x => x.Date).ToList();

    public void Add(Expense expense)
    {
        expense.Id = _expenses.Count == 0
            ? 1 : _expenses.Max(x => x.Id) + 1;

        _expenses.Add(expense);
        Save();
    }

    public bool Delete(int id)
    {
        var item = _expenses.FirstOrDefault(x => x.Id == id);
        if (item == null) return false;

        _expenses.Remove(item);
        Save();
        return true;
    }

    public bool Update(int id, string title, decimal amount, string category)
    {
        var item = _expenses.FirstOrDefault(x => x.Id == id);
        if (item == null) return false;

        item.Title = title;
        item.Amount = amount;
        item.Category = category;
        Save();
        return true;
    }

    public decimal GetTotal() => _expenses.Sum(x => x.Amount);

    public IEnumerable<(string Category, decimal Total)> GetCategorySummary() =>
        _expenses.GroupBy(x => x.Category)
            .Select(g => (g.Key, g.Sum(x => x.Amount)))
            .OrderByDescending(x => x.Item2);

    public IEnumerable<Expense> GetMonthlyExpenses(int month, int year) =>
        _expenses.Where(x => x.Date.Month == month && x.Date.Year == year);
}
