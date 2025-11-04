using Finance.Domain.Entities;
using Finance.Domain.Factories;
using Finance.Domain.Repositories;

namespace Finance.Application.Commands;

public class CreateCategoryCommand : ICommand<Guid>
{
    private readonly DomainFactory _factory;
    private readonly ICategoryRepository _repo;
    private readonly CategoryType _type;
    private readonly string _name;

    public CreateCategoryCommand(DomainFactory factory, ICategoryRepository repo, CategoryType type, string name)
    {
        _factory = factory;
        _repo = repo;
        _type = type;
        _name = name;
    }

    public async Task<Guid> ExecuteAsync()
    {
        var res = _factory.CreateCategory(_type, _name);
        if (!res.IsSuccess) throw new InvalidOperationException(res.Error);

        await _repo.AddAsync(res.Value!);
        return res.Value!.Id;
    }
}
