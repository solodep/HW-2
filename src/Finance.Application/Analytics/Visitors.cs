using Finance.Domain.Entities;

namespace Finance.Application.Analytics;

public interface IOperationVisitor
{
    void Visit(Operation op);
}

public sealed class IncomeExpenseVisitor : IOperationVisitor
{
    public decimal Income { get; private set; }
    public decimal Expense { get; private set; }

    public void Visit(Operation op)
    {
        if (op.Type == OperationType.Income) Income += op.Amount;
        else Expense += op.Amount;
    }
}

public sealed class CategorySumVisitor : IOperationVisitor
{
    private readonly Dictionary<Guid, decimal> _sums = new();

    public void Visit(Operation op)
    {
        if (!op.CategoryId.HasValue) return;
        var id = op.CategoryId.Value;
        _sums[id] = _sums.GetValueOrDefault(id) + op.Amount;
    }

    public IReadOnlyDictionary<Guid, decimal> Result => _sums;
}

public sealed record IncomeExpenseSummary(decimal Income, decimal Expense)
{
    public decimal Delta => Income - Expense;
}
