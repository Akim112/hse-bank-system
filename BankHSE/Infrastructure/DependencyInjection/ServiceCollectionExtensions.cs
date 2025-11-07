using BankHSE.Application.Analytics;
using BankHSE.Application.Balance;
using BankHSE.Application.Commands;
using BankHSE.Application.Export;
using BankHSE.Application.Facades;
using BankHSE.Application.Import;
using BankHSE.Application.Services;
using BankHSE.Domain.Factories;
using BankHSE.Domain.Repositories;
using BankHSE.Infrastructure.Proxy;
using BankHSE.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BankHSE.Infrastructure.DependencyInjection;

/// <summary>
/// Расширения для регистрации сервисов приложения в контейнере зависимостей.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует все сервисы приложения BankHSE в контейнере зависимостей.
    /// </summary>
    /// <param name="services">Коллекция сервисов</param>
    /// <returns>Коллекция сервисов для цепочки вызовов</returns>
    public static IServiceCollection AddBankHSE(this IServiceCollection services)
    {
        // Services
        services.AddSingleton<IFileService, FileService>();

        // Repositories
        services.AddSingleton<IBankAccountRepository, InMemoryBankAccountRepository>();
        services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>();
        services.AddSingleton<IOperationRepository, InMemoryOperationRepository>();

        // Proxy для кэширования
        services.Decorate<IBankAccountRepository, BankAccountRepositoryProxy>();

        // Factories
        services.AddSingleton<IBankAccountFactory, BankAccountFactory>();
        services.AddSingleton<ICategoryFactory, CategoryFactory>();
        services.AddSingleton<IOperationFactory, OperationFactory>();

        // Facades
        services.AddSingleton<BankAccountFacade>();
        services.AddSingleton<CategoryFacade>();
        services.AddSingleton<OperationFacade>();
        services.AddSingleton<AnalyticsFacade>();

        // Balance
        services.AddSingleton<IBalanceRecalculator, BalanceRecalculator>();

        // Export Visitors
        services.AddSingleton<JsonExportVisitor>();
        services.AddSingleton<YamlExportVisitor>();
        services.AddSingleton<CsvExportVisitor>();

        // Import Templates
        services.AddSingleton<JsonImportTemplate>();
        services.AddSingleton<YamlImportTemplate>();
        services.AddSingleton<CsvImportTemplate>();

        // Command Processor
        services.AddSingleton<CommandProcessor>();

        return services;
    }

    private static void Decorate<TInterface, TDecorator>(this IServiceCollection services)
        where TInterface : class
        where TDecorator : class, TInterface
    {
        var descriptor = services.FirstOrDefault(s => s.ServiceType == typeof(TInterface));
        if (descriptor == null)
        {
            throw new InvalidOperationException($"Service {typeof(TInterface)} not registered");
        }

        services.Remove(descriptor);

        services.AddSingleton<TInterface>(serviceProvider =>
        {
            TInterface originalService;
            
            if (descriptor.ImplementationInstance != null)
            {
                originalService = (TInterface)descriptor.ImplementationInstance;
            }
            else if (descriptor.ImplementationFactory != null)
            {
                originalService = (TInterface)descriptor.ImplementationFactory(serviceProvider);
            }
            else if (descriptor.ImplementationType != null)
            {
                originalService = (TInterface)ActivatorUtilities.GetServiceOrCreateInstance(serviceProvider, descriptor.ImplementationType);
            }
            else
            {
                throw new InvalidOperationException("Invalid service descriptor");
            }

            return ActivatorUtilities.CreateInstance<TDecorator>(serviceProvider, originalService);
        });
    }
}
