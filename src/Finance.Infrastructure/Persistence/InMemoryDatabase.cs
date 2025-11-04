using Finance.Domain.Entities;
using Finance.Domain.Repositories;

namespace Finance.Infrastructure.Persistence;

public class InMemoryDatabase :
    IBankAccountRepository,
    ICategoryRepository,
    IOperationRepository,
    IUnitOfWork
{
    private readonly List<BankAccount> _accounts = new();
    private readonly List<Category> _categories = new();
    private readonly List<Operation> _operations = new();

    public Task<BankAccount?> GetAsync(Guid id)
        => Task.FromResult(_accounts.FirstOrDefault(x => x.Id == id));

    public Task<List<BankAccount>> GetAllAsync()
        => Task.FromResult(_accounts.ToList());

    public Task AddAsync(BankAccount entity)
    {
        _accounts.Add(entity);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(BankAccount entity)
        => Task.CompletedTask;

    Task<Category?> ICategoryRepository.GetAsync(Guid id)
        => Task.FromResult(_categories.FirstOrDefault(x => x.Id == id));

    Task<List<Category>> ICategoryRepository.GetAllAsync()
        => Task.FromResult(_categories.ToList());

    Task ICategoryRepository.AddAsync(Category entity)
    {
        _categories.Add(entity);
        return Task.CompletedTask;
    }

    Task ICategoryRepository.UpdateAsync(Category entity)
        => Task.CompletedTask;

    Task<Operation?> IOperationRepository.GetAsync(Guid id)
        => Task.FromResult(_operations.FirstOrDefault(x => x.Id == id));

    Task<List<Operation>> IOperationRepository.GetAllAsync()
        => Task.FromResult(_operations.ToList());

    Task IOperationRepository.AddAsync(Operation entity)
    {
        _operations.Add(entity);
        return Task.CompletedTask;
    }

    public Task CommitAsync() => Task.CompletedTask;

    public (IReadOnlyList<BankAccount>, IReadOnlyList<Category>, IReadOnlyList<Operation>) Snapshot()
        => (_accounts.AsReadOnly(), _categories.AsReadOnly(), _operations.AsReadOnly());
}
