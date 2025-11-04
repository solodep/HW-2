using System.Globalization;
using Finance.Application.Facade;
using Finance.Domain.Entities;
using Finance.Infrastructure.DI;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Cli;

internal static class Program
{
    private static async Task Main()
    {
        var services = new ServiceCollection();
        services.AddFinance(serializer: "json");
        services.AddSingleton<FinanceFacade>();

        var provider = services.BuildServiceProvider();
        var facade = provider.GetRequiredService<FinanceFacade>();

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        await EnsureDemoAsync(facade);

        while (true)
        {
            Console.WriteLine(
                "\n1. Создать счет" +
                "\n2. Создать категорию" +
                "\n3. Добавить операцию" +
                "\n4. Показать срез данных" +
                "\n5. Пересчитать баланс" +
                "\n6. Импорт (папка + формат)" +
                "\n7. Экспорт (папка + формат)" +
                "\n8. Аналитика: доходы vs расходы" +
                "\n9. Аналитика: группировка по категориям" +
                "\n0. Выход");

            Console.Write("Выбор: ");
            var key = Console.ReadLine();

            try
            {
                switch (key)
                {
                    case "1":
                        await CreateAccount(facade);
                        break;

                    case "2":
                        await CreateCategory(facade);
                        break;

                    case "3":
                        await AddOperation(facade);
                        break;

                    case "4":
                        await Snapshot(facade);
                        break;

                    case "5":
                        await facade.RecalculateAsync(true);
                        Console.WriteLine("Пересчет выполнен.");
                        break;

                    case "6":
                        await Import(facade);
                        break;

                    case "7":
                        await Export(facade);
                        break;

                    case "8":
                        await IncomeVsExpense(facade);
                        break;

                    case "9":
                        await GroupByCategory(facade);
                        break;

                    case "0":
                        return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }

    private static async Task CreateAccount(FinanceFacade facade)
    {
        var name = Prompt("Название счета", "Основной");
        var balance = PromptDecimal("Начальный баланс", 0m);
        var id = await facade.CreateAccountAsync(name, balance);
        Console.WriteLine($"OK. Счет {id}");
    }

    private static async Task CreateCategory(FinanceFacade facade)
    {
        var t = Prompt("Тип (Income/Expense)", "Expense")
            .Trim()
            .StartsWith("i", StringComparison.OrdinalIgnoreCase)
            ? CategoryType.Income
            : CategoryType.Expense;

        var name = Prompt("Название категории", "Прочее");
        var id = await facade.CreateCategoryAsync(t, name);
        Console.WriteLine($"OK. Категория {id}");
    }

    private static async Task AddOperation(FinanceFacade facade)
    {
        var (accounts, categories, _) = await facade.SnapshotAsync();

        Console.WriteLine("=== Счета ===");
        foreach (var a in accounts)
            Console.WriteLine($"{a.Id} | {a.Name} | Баланс {a.Balance}");

        var type = Prompt("Тип операции (Income/Expense)", "Expense")
            .Trim().StartsWith("i", StringComparison.OrdinalIgnoreCase)
            ? OperationType.Income : OperationType.Expense;

        var accId = PromptGuid("ID счета");

        Console.WriteLine("=== Категории ===");
        foreach (var c in categories)
            Console.WriteLine($"{c.Id} | {c.Type} | {c.Name}");

        var catId = PromptGuidOptional("ID категории (пусто = нет)");
        var amount = PromptDecimal("Сумма");
        var date = PromptDateOptional("Дата (ISO8601, пусто = сейчас)") ?? DateTime.UtcNow;
        var desc = Prompt("Описание", "");

        var oid = await facade.AddOperationAsync(type, accId, catId, amount, date, desc);
        Console.WriteLine($"OK. Операция {oid}");
    }

    private static async Task Snapshot(FinanceFacade facade)
    {
        var (a, c, o) = await facade.SnapshotAsync();

        Console.WriteLine("--- Счета ---");
        foreach (var x in a) Console.WriteLine($"{x.Name}: {x.Balance} ({x.Id})");

        Console.WriteLine("--- Категории ---");
        foreach (var x in c) Console.WriteLine($"{x.Type} | {x.Name} ({x.Id})");

        Console.WriteLine("--- Операции ---");
        foreach (var x in o) Console.WriteLine($"{x.Date:yyyy-MM-dd} | {x.Type} | {x.Amount} | {x.Description} | acc={x.BankAccountId} | cat={x.CategoryId}");
    }

    private static async Task Import(FinanceFacade facade)
    {
        var folder = Prompt("Папка импорта", ".");
        var format = Prompt("Формат (csv|json|yaml)", "json");
        await facade.ImportAsync(folder, format);
        Console.WriteLine("Импорт завершен.");
    }

    private static async Task Export(FinanceFacade facade)
    {
        var folder = Prompt("Папка экспорта", ".");
        var format = Prompt("Формат (csv|json|yaml)", "json");
        await facade.ExportAsync(folder, format);
        Console.WriteLine("Экспорт завершен.");
    }

    private static async Task IncomeVsExpense(FinanceFacade facade)
    {
        var from = PromptDateDefault("Начало (ISO8601)", DateTime.UtcNow.AddMonths(-1));
        var to = PromptDateDefault("Конец (ISO8601)", DateTime.UtcNow);
        var s = await facade.IncomeVsExpenseAsync(from, to);
        Console.WriteLine($"Доход: {s.Income}, Расход: {s.Expense}, Δ={s.Delta}");
    }

    private static async Task GroupByCategory(FinanceFacade facade)
    {
        var from = PromptDateDefault("Начало (ISO8601)", DateTime.UtcNow.AddMonths(-1));
        var to = PromptDateDefault("Конец (ISO8601)", DateTime.UtcNow);
        var t = Prompt("Тип (Income/Expense)", "Expense")
            .Trim().StartsWith("i", StringComparison.OrdinalIgnoreCase)
            ? CategoryType.Income : CategoryType.Expense;

        var grp = await facade.GroupByCategoryAsync(from, to, t);
        foreach (var kv in grp) Console.WriteLine($"{kv.Key}: {kv.Value}");
    }

    private static string Prompt(string label, string @default)
    {
        Console.Write($"{label}: ");
        var v = Console.ReadLine();
        return string.IsNullOrWhiteSpace(v) ? @default : v.Trim();
    }

    private static decimal PromptDecimal(string label, decimal @default = 0m)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s) && @default != 0m) return @default;
            if (decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return d;
            Console.WriteLine("Введите число (десятичная точка).");
        }
    }

    private static Guid PromptGuid(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (Guid.TryParse(s, out var g)) return g;
            Console.WriteLine("Введите корректный GUID.");
        }
    }

    private static Guid? PromptGuidOptional(string label)
    {
        Console.Write($"{label}: ");
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s)) return null;
        return Guid.TryParse(s, out var g) ? g : null;
    }

    private static DateTime? PromptDateOptional(string label)
    {
        Console.Write($"{label}: ");
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s)) return null;
        return DateTime.TryParse(s, null, DateTimeStyles.RoundtripKind, out var d) ? d : DateTime.Parse(s!);
    }

    private static DateTime PromptDateDefault(string label, DateTime @default)
    {
        Console.Write($"{label} (по умолчанию {@default:O}): ");
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s)) return @default;
        return DateTime.TryParse(s, null, DateTimeStyles.RoundtripKind, out var d) ? d : DateTime.Parse(s!);
    }

    private static async Task EnsureDemoAsync(FinanceFacade facade)
    {
        var (a, _, o) = await facade.SnapshotAsync();
        if (a.Count == 0 && o.Count == 0)
        {
            var acc1 = await facade.CreateAccountAsync("Основной", 0m);
            _ = await facade.CreateAccountAsync("НЗ", 0m);
            var catIncome = await facade.CreateCategoryAsync(CategoryType.Income, "Зарплата");
            var catExpense = await facade.CreateCategoryAsync(CategoryType.Expense, "Еда");

            await facade.AddOperationAsync(OperationType.Income, acc1, catIncome, 5000m, DateTime.UtcNow.AddDays(-3), "Начисление");
            await facade.AddOperationAsync(OperationType.Expense, acc1, catExpense, 650.50m, DateTime.UtcNow.AddDays(-2), "Обед");

            await facade.RecalculateAsync(true);
        }
    }
}
