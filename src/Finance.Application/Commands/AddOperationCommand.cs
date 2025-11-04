using Finance.Domain.Entities;
using Finance.Domain.Factories;
using Finance.Domain.Repositories;

namespace Finance.Application.Commands;

public class AddOperationCommand : ICommand<Guid>
{
    private readonly DomainFactory _factory;
    private readonly IBankAccountRepository _accounts;
    private readonly ICategoryRepository _categories;
    private readonly IOperationRepository _operations;

    private readonly OperationType _type;
    private readonly Guid _accountId;
    private readonly Guid? _categoryId;
    private readonly decimal _amount;
    private readonly DateTime _date;
    private readonly string? _description;

    public AddOperationCommand(
        DomainFactory factory,
        IBankAccountRepository accounts,
        ICategoryRepository categories,
        IOperationRepository operations,
        OperationType type,
        Guid accountId,
        Guid? categoryId,
        decimal amount,
        DateTime date,
        string? description)
    {
        _factory = factory;
        _accounts = accounts;
        _categories = categories;
        _operations = operations;
        _type = type;
        _accountId = accountId;
        _categoryId = categoryId;
        _amount = amount;
        _date = date;
        _description = description;
    }

    public async Task<Guid> ExecuteAsync()
    {
        var acc = await _accounts.GetAsync(_accountId) ?? throw new InvalidOperationException("Счет не найден.");

        if (_categoryId.HasValue)
        {
            var cat = await _categories.GetAsync(_categoryId.Value) ?? throw new InvalidOperationException("Категория не найдена.");
            if ((cat.Type == CategoryType.Income && _type != OperationType.Income) ||
                (cat.Type == CategoryType.Expense && _type != OperationType.Expense))
                throw new InvalidOperationException("Тип операции не согласован с типом категории.");
        }

        var res = _factory.CreateOperation(_type, _accountId, _categoryId, _amount, _date, _description);
        if (!res.IsSuccess) throw new InvalidOperationException(res.Error);

        await _operations.AddAsync(res.Value!);
        if (_type == OperationType.Income) acc.ApplyIncome(_amount);
        else acc.ApplyExpense(_amount);
        await _accounts.UpdateAsync(acc);

        return res.Value!.Id;
    }
}
