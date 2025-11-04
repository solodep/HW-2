using Finance.Domain.Factories;
using Finance.Domain.Repositories;

namespace Finance.Application.Commands;

public class CreateAccountCommand : ICommand<Guid>
{
    private readonly DomainFactory _factory;
    private readonly IBankAccountRepository _repo;
    private readonly string _name;
    private readonly decimal _balance;

    public CreateAccountCommand(DomainFactory factory, IBankAccountRepository repo, string name, decimal balance)
    {
        _factory = factory;
        _repo = repo;
        _name = name;
        _balance = balance;
    }

    public async Task<Guid> ExecuteAsync()
    {
        var res = _factory.CreateAccount(_name, _balance);
        if (!res.IsSuccess) throw new InvalidOperationException(res.Error);

        await _repo.AddAsync(res.Value!);
        return res.Value!.Id;
    }
}
