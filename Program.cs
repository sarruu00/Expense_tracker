using ExpenseTracker.Models;
using ExpenseTracker.Services;

namespace ExpenseTracker;

public class Program
{
    private static readonly ExpenseService Service = new();

    public static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("       EXPENSE TRACKER");
            Console.WriteLine("================================");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View All Expenses");
            Console.WriteLine("3. Update Expense");
            Console.WriteLine("4. Delete Expense");
            Console.WriteLine("5. Category-wise Report");
            Console.WriteLine("6. Monthly Report");
            Console.WriteLine("7. Total Expenses");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect option: ");

            switch (Console.ReadLine())
            {
                case "1": AddExpense(); break;
                case "2": ViewExpenses(); break;
                case "3": UpdateExpense(); break;
                case "4": DeleteExpense(); break;
                case "5": CategoryReport(); break;
                case "6": MonthlyReport(); break;
                case "7":
                    Console.WriteLine($"Total: {Service.GetTotal():C}");
                    Pause();
                    break;
                case "0": return;
                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }
        }
    }

    private static void AddExpense()
    {
        Console.Write("Expense title: ");
        var title = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty.");
            Pause();
            return;
        }

        Console.Write("Amount: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Enter a valid positive amount.");
            Pause();
            return;
        }

        Console.Write("Category (Food/Travel/Bills/Shopping/Other): ");
        var category = Console.ReadLine()?.Trim() ?? "Other";
        if (string.IsNullOrWhiteSpace(category)) category = "Other";

        Service.Add(new Expense
        {
            Title = title,
            Amount = amount,
            Category = category,
            Date = DateTime.Now
        });

        Console.WriteLine("Expense added successfully!");
        Pause();
    }

    private static void ViewExpenses()
    {
        var expenses = Service.GetAll();
        PrintExpenses(expenses);
        Pause();
    }

    private static void PrintExpenses(IEnumerable<Expense> expenses)
    {
        Console.WriteLine("\nID | DATE       | TITLE              | CATEGORY       | AMOUNT");
        Console.WriteLine(new string('-', 75));

        foreach (var e in expenses)
            Console.WriteLine($"{e.Id,-3}| {e.Date:yyyy-MM-dd} | {e.Title,-18} | {e.Category,-14} | {e.Amount,10:C}");

        if (!expenses.Any())
            Console.WriteLine("No expenses found.");
    }

    private static void UpdateExpense()
    {
        Console.Write("Enter expense ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            Pause();
            return;
        }

        Console.Write("New title: ");
        var title = Console.ReadLine()?.Trim() ?? "";

        Console.Write("New amount: ");
        if (string.IsNullOrWhiteSpace(title) ||
            !decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Invalid input.");
            Pause();
            return;
        }

        Console.Write("New category: ");
        var category = Console.ReadLine()?.Trim() ?? "Other";
        if (string.IsNullOrWhiteSpace(category)) category = "Other";

        Console.WriteLine(Service.Update(id, title, amount, category)
            ? "Expense updated!" : "Expense ID not found.");
        Pause();
    }

    private static void DeleteExpense()
    {
        Console.Write("Enter expense ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
            Console.WriteLine(Service.Delete(id)
                ? "Expense deleted!" : "Expense not found.");
        else
            Console.WriteLine("Invalid ID.");

        Pause();
    }

    private static void CategoryReport()
    {
        Console.WriteLine("\nCATEGORY-WISE REPORT");
        foreach (var item in Service.GetCategorySummary())
            Console.WriteLine($"{item.Category,-20} {item.Total,12:C}");

        Pause();
    }

    private static void MonthlyReport()
    {
        Console.Write("Enter month (1-12): ");
        if (!int.TryParse(Console.ReadLine(), out int month) ||
            month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month.");
            Pause();
            return;
        }

        Console.Write("Enter year: ");
        if (!int.TryParse(Console.ReadLine(), out int year) ||
            year < 1 || year > 9999)
        {
            Console.WriteLine("Invalid year.");
            Pause();
            return;
        }

        var expenses = Service.GetMonthlyExpenses(month, year).ToList();
        PrintExpenses(expenses);
        Console.WriteLine($"\nMonthly total: {expenses.Sum(x => x.Amount):C}");
        Pause();
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}
