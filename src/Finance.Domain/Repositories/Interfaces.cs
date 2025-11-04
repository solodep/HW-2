using Finance.Domain.Entities;

namespace Finance.Domain.Repositories;

public interface IBankAccountRepository
{
    Task<BankAccount?> GetAsync(Guid id);
    Task<List<BankAccount>> GetAllAsync();
    Task AddAsync(BankAccount entity);
    Task UpdateAsync(BankAccount entity);
}

public interface ICategoryRepository
{
    Task<Category?> GetAsync(Guid id);
    Task<List<Category>> GetAllAsync();
    Task AddAsync(Category entity);
    Task UpdateAsync(Category entity);
}

public interface IOperationRepository
{
    Task<Operation?> GetAsync(Guid id);
    Task<List<Operation>> GetAllAsync();
    Task AddAsync(Operation entity);
}

public interface IUnitOfWork
{
    Task CommitAsync();
}
