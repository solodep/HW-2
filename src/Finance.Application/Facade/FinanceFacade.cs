using Finance.Domain.Entities;
using Finance.Domain.Factories;
using Finance.Domain.Repositories;
using Finance.Domain.Services;
using Finance.Application.Serialization;
using Finance.Application.Analytics;
using Finance.Application.Commands;
using Finance.Application.Commands.Decorators;

namespace Finance.Application.Facade;

public class FinanceFacade
{
    private readonly DomainFactory _factory;
    private readonly IBankAccountRepository _accounts;
    private readonly ICategoryRepository _categories;
    private readonly IOperationRepository _operations;
    private readonly IFileSerializer _serializer;
    private readonly BalanceService _balance;
    private readonly AnalyticsService _analytics;

    public FinanceFacade(
        DomainFactory factory,
        IBankAccountRepository accounts,
        ICategoryRepository categories,
        IOperationRepository operations,
        IFileSerializer serializer,
        BalanceService balance,
        AnalyticsService analytics)
    {
        _factory = factory;
        _accounts = accounts;
        _categories = categories;
        _operations = operations;
        _serializer = serializer;
        _balance = balance;
        _analytics = analytics;
    }

    private ICommand<T> Wrap<T>(ICommand<T> command)
        => new CommandMetricsDecorator<T>(command);

    public Task<(IReadOnlyList<BankAccount>, IReadOnlyList<Category>, IReadOnlyList<Operation>)> SnapshotAsync()
        => _serializer.SnapshotAsync();

    public async Task<Guid> CreateAccountAsync(string name, decimal balance = 0m)
        => await Wrap(new CreateAccountCommand(_factory, _accounts, name, balance)).ExecuteAsync();

    public async Task<Guid> CreateCategoryAsync(CategoryType type, string name)
        => await Wrap(new CreateCategoryCommand(_factory, _categories, type, name)).ExecuteAsync();

    public async Task<Guid> AddOperationAsync(OperationType type, Guid accountId, Guid? categoryId, decimal amount, DateTime date, string? description)
        => await Wrap(new AddOperationCommand(_factory, _accounts, _categories, _operations, type, accountId, categoryId, amount, date, description)).ExecuteAsync();

    public Task RecalculateAsync(bool fix = true)
        => _balance.RecalculateAsync(fix);

    public async Task ImportAsync(string folder, string format)
        => await Wrap(new ImportDataCommand(_serializer, folder, format)).ExecuteAsync();

    public async Task ExportAsync(string folder, string format)
        => await Wrap(new ExportDataCommand(_serializer, folder, format)).ExecuteAsync();

    public Task<IncomeExpenseSummary> IncomeVsExpenseAsync(DateTime from, DateTime to)
        => _analytics.IncomeVsExpenseAsync(from, to);

    public Task<Dictionary<string, decimal>> GroupByCategoryAsync(DateTime from, DateTime to, CategoryType type)
        => _analytics.GroupByCategoryAsync(from, to, type);
}
