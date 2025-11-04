using Finance.Domain.Entities;
using Finance.Domain.Repositories;

namespace Finance.Domain.Services;

public class BalanceService
{
    private readonly IBankAccountRepository _accounts;
    private readonly IOperationRepository _operations;

    public BalanceService(IBankAccountRepository accounts, IOperationRepository operations)
    {
        _accounts = accounts;
        _operations = operations;
    }

    public async Task RecalculateAsync(bool applyFix = true)
    {
        var accounts = await _accounts.GetAllAsync();
        var ops = await _operations.GetAllAsync();

        foreach (var group in ops.GroupBy(o => o.BankAccountId))
        {
            var acc = accounts.FirstOrDefault(a => a.Id == group.Key);
            if (acc == null) continue;

            decimal computed = 0m;
            foreach (var o in group)
                computed += (o.Type == OperationType.Income ? o.Amount : -o.Amount);

            if (applyFix && acc.Balance != computed)
            {
                acc.SetBalance(computed);
                await _accounts.UpdateAsync(acc);
            }
        }
    }
}
