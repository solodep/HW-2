using Finance.Application.Analytics;
using Finance.Application.Serialization;
using Finance.Domain.Factories;
using Finance.Domain.Repositories;
using Finance.Domain.Services;
using Finance.Infrastructure.Files.Serialization;
using Finance.Infrastructure.Persistence;
using Finance.Infrastructure.Persistence.Proxies;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.DI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFinance(this IServiceCollection services, string serializer = "json")
    {
        services.AddSingleton<InMemoryDatabase>();

        services.AddSingleton<IBankAccountRepository, CachedBankAccountRepositoryProxy>();
        services.AddSingleton<ICategoryRepository>(sp => sp.GetRequiredService<InMemoryDatabase>());
        services.AddSingleton<IOperationRepository, CachedOperationRepositoryProxy>();
        services.AddSingleton<IUnitOfWork>(sp => sp.GetRequiredService<InMemoryDatabase>());

        services.AddSingleton<DomainFactory>();
        services.AddSingleton<BalanceService>();
        services.AddSingleton<AnalyticsService>();

        services.AddSingleton<IFileSerializer>(sp =>
            serializer.ToLowerInvariant().StartsWith("c") ?
                new CsvSerializerImpl(
                    sp.GetRequiredService<IBankAccountRepository>(),
                    sp.GetRequiredService<ICategoryRepository>(),
                    sp.GetRequiredService<IOperationRepository>(),
                    sp.GetRequiredService<IUnitOfWork>()) :
            serializer.ToLowerInvariant().StartsWith("y") ?
                new YamlSerializerImpl(
                    sp.GetRequiredService<IBankAccountRepository>(),
                    sp.GetRequiredService<ICategoryRepository>(),
                    sp.GetRequiredService<IOperationRepository>(),
                    sp.GetRequiredService<IUnitOfWork>()) :
                new JsonSerializerImpl(
                    sp.GetRequiredService<IBankAccountRepository>(),
                    sp.GetRequiredService<ICategoryRepository>(),
                    sp.GetRequiredService<IOperationRepository>(),
                    sp.GetRequiredService<IUnitOfWork>()));

        return services;
    }
}
