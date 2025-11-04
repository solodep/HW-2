using Finance.Application.Serialization;
using Finance.Domain.Entities;
using Finance.Domain.Repositories;
using Finance.Infrastructure.Files.Dto;
using System.Text.Json;

namespace Finance.Infrastructure.Files.Serialization;

public abstract class BaseSerializer : IFileSerializer
{
    protected readonly IBankAccountRepository Accounts;
    protected readonly ICategoryRepository Categories;
    protected readonly IOperationRepository Operations;
    protected readonly IUnitOfWork Uow;

    protected BaseSerializer(
        IBankAccountRepository accounts,
        ICategoryRepository categories,
        IOperationRepository operations,
        IUnitOfWork uow)
    {
        Accounts = accounts;
        Categories = categories;
        Operations = operations;
        Uow = uow;
    }

    public async Task ImportAsync(string folder, string format)
    {
        var data = await ReadAsync(folder, format);
        foreach (var a in data.Accounts) await Accounts.AddAsync(a);
        foreach (var c in data.Categories) await Categories.AddAsync(c);
        foreach (var o in data.Operations) await Operations.AddAsync(o);
        await Uow.CommitAsync();
    }

    public async Task ExportAsync(string folder, string format)
    {
        var acc = await Accounts.GetAllAsync();
        var cat = await Categories.GetAllAsync();
        var ops = await Operations.GetAllAsync();
        await WriteAsync(folder, format, new DataBundle(acc, cat, ops));
    }

    public async Task<(IReadOnlyList<BankAccount>, IReadOnlyList<Category>, IReadOnlyList<Operation>)> SnapshotAsync()
    {
        var acc = await Accounts.GetAllAsync();
        var cat = await Categories.GetAllAsync();
        var ops = await Operations.GetAllAsync();
        return (acc, cat, ops);
    }

    protected abstract Task<DataBundle> ReadAsync(string folder, string format);
    protected abstract Task WriteAsync(string folder, string format, DataBundle data);

    protected static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
}
