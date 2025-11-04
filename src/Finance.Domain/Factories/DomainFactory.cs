using Finance.Domain.Common;
using Finance.Domain.Entities;

namespace Finance.Domain.Factories;

public class DomainFactory
{
    public Result<BankAccount> CreateAccount(string name, decimal balance = 0m)
    {
        if (string.IsNullOrWhiteSpace(name)) return Result<BankAccount>.Fail("Пустое имя счета.");
        return Result<BankAccount>.Ok(new BankAccount(Guid.NewGuid(), name.Trim(), balance));
    }

    public Result<Category> CreateCategory(CategoryType type, string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return Result<Category>.Fail("Пустое имя категории.");
        return Result<Category>.Ok(new Category(Guid.NewGuid(), type, name.Trim()));
    }

    public Result<Operation> CreateOperation(OperationType type, Guid accId, Guid? catId,
                                             decimal amount, DateTime date, string? desc)
    {
        if (amount <= 0) return Result<Operation>.Fail("Сумма должна быть > 0.");
        return Result<Operation>.Ok(new Operation(Guid.NewGuid(), type, accId, catId, amount, date, desc));
    }
}
