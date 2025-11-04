using Finance.Domain.Entities;
using Finance.Domain.Repositories;

namespace Finance.Infrastructure.Persistence.Proxies;

public class CachedOperationRepositoryProxy : IOperationRepository
{
    private readonly Finance.Infrastructure.Persistence.InMemoryDatabase _db;
    private List<Operation>? _cache;

    public CachedOperationRepositoryProxy(Finance.Infrastructure.Persistence.InMemoryDatabase db) => _db = db;

    public Task AddAsync(Operation entity)
    {
        _cache = null;
        return ((IOperationRepository)_db).AddAsync(entity);
    }

    public Task<Operation?> GetAsync(Guid id)
        => Task.FromResult((_cache ??= _db.Snapshot().Item3.ToList()).FirstOrDefault(x => x.Id == id));

    public Task<List<Operation>> GetAllAsync()
        => Task.FromResult((_cache ??= _db.Snapshot().Item3.ToList()));
}

public class CachedBankAccountRepositoryProxy : IBankAccountRepository
{
    private readonly Finance.Infrastructure.Persistence.InMemoryDatabase _db;
    private List<BankAccount>? _cache;

    public CachedBankAccountRepositoryProxy(Finance.Infrastructure.Persistence.InMemoryDatabase db) => _db = db;

    public Task AddAsync(BankAccount entity)
    {
        _cache = null;
        return ((IBankAccountRepository)_db).AddAsync(entity);
    }

    public Task<BankAccount?> GetAsync(Guid id)
        => Task.FromResult((_cache ??= _db.Snapshot().Item1.ToList()).FirstOrDefault(x => x.Id == id));

    public Task<List<BankAccount>> GetAllAsync()
        => Task.FromResult((_cache ??= _db.Snapshot().Item1.ToList()));

    public Task UpdateAsync(BankAccount entity)
    {
        _cache = null;
        return ((IBankAccountRepository)_db).UpdateAsync(entity);
    }
}
