using Finance.Domain.Entities;
using Finance.Domain.Repositories;

namespace Finance.Application.Analytics;

public class AnalyticsService
{
    private readonly IOperationRepository _operations;
    private readonly ICategoryRepository _categories;

    public AnalyticsService(IOperationRepository operations, ICategoryRepository categories)
    {
        _operations = operations;
        _categories = categories;
    }

    public async Task<IncomeExpenseSummary> IncomeVsExpenseAsync(DateTime from, DateTime to)
    {
        var ops = await _operations.GetAllAsync();
        var v = new IncomeExpenseVisitor();

        foreach (var o in ops.Where(o => o.Date >= from && o.Date <= to))
            v.Visit(o);

        return new IncomeExpenseSummary(v.Income, v.Expense);
    }

    public async Task<Dictionary<string, decimal>> GroupByCategoryAsync(DateTime from, DateTime to, CategoryType type)
    {
        var ops = await _operations.GetAllAsync();
        var cats = await _categories.GetAllAsync();
        var map = cats.ToDictionary(c => c.Id, c => c);

        var grouped = ops
            .Where(o => o.Date >= from && o.Date <= to && o.CategoryId.HasValue)
            .Where(o => (type == CategoryType.Expense && o.Type == OperationType.Expense) ||
                        (type == CategoryType.Income && o.Type == OperationType.Income))
            .GroupBy(o => o.CategoryId!.Value);

        var result = new Dictionary<string, decimal>();
        foreach (var g in grouped)
        {
            var name = map.TryGetValue(g.Key, out var c) ? c.Name : g.Key.ToString();
            result[name] = g.Sum(o => o.Amount);
        }

        return result;
    }
}
