using BankHSE.Application.Balance;
using BankHSE.Application.Facades;
using BankHSE.Application.Services;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Import;

/// <summary>
/// Базовый класс для импорта данных из различных форматов (паттерн Шаблонный метод).
/// Определяет общий алгоритм импорта, делегируя парсинг данных подклассам.
/// </summary>
public abstract class BaseImportTemplate : IImportTemplate
{
    protected readonly IFileService FileService;

    protected BaseImportTemplate(IFileService fileService)
    {
        FileService = fileService;
    }

    public void Import(string filePath, BankAccountFacade accountFacade, CategoryFacade categoryFacade, OperationFacade operationFacade, IBalanceRecalculator balanceRecalculator)
    {
        if (!FileService.FileExists(filePath))
        {
            throw new FileNotFoundException($"Файл не найден: {filePath}");
        }

        var fileContent = ReadFile(filePath);
        var data = ParseData(fileContent);
        ProcessData(data, accountFacade, categoryFacade, operationFacade, balanceRecalculator);
    }

    protected virtual string ReadFile(string filePath)
    {
        return FileService.ReadAllText(filePath);
    }

    protected abstract ImportData ParseData(string content);

    protected virtual void ProcessData(ImportData data, BankAccountFacade accountFacade, CategoryFacade categoryFacade, OperationFacade operationFacade, IBalanceRecalculator balanceRecalculator)
    {
        Console.WriteLine("⚠️  ВНИМАНИЕ: Импорт удалит все существующие данные!");
        Console.WriteLine("Удаление старых данных...");
        
        var existingOperations = operationFacade.GetAllOperations().ToList();
        foreach (var operation in existingOperations)
        {
            operationFacade.DeleteOperation(operation.Id);
        }
        Console.WriteLine($"✅ Удалено операций: {existingOperations.Count}");
        
        var existingAccounts = accountFacade.GetAllAccounts().ToList();
        foreach (var account in existingAccounts)
        {
            accountFacade.DeleteAccount(account.Id);
        }
        Console.WriteLine($"✅ Удалено счетов: {existingAccounts.Count}");
        
        var existingCategories = categoryFacade.GetAllCategories().ToList();
        foreach (var category in existingCategories)
        {
            categoryFacade.DeleteCategory(category.Id);
        }
        Console.WriteLine($"✅ Удалено категорий: {existingCategories.Count}");
        
        Console.WriteLine("\n📥 Импорт новых данных...");
        
        var accountIdMapping = new Dictionary<string, string>();
        var categoryIdMapping = new Dictionary<string, string>();

        foreach (var account in data.Accounts)
        {
            try
            {
                var accountToRestore = new BankAccount(account.Id, account.Name, account.InitialBalance)
                {
                    InitialBalance = account.InitialBalance,
                    Balance = account.InitialBalance
                };
                
                accountFacade.RestoreAccount(accountToRestore);
                accountIdMapping[account.Id] = account.Id;
                Console.WriteLine($"✅ Счет '{account.Name}' создан с ID: {account.Id} (InitialBalance: {account.InitialBalance:C})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка создания счета '{account.Name}': {ex.Message}");
            }
        }

        foreach (var category in data.Categories)
        {
            try
            {
                categoryFacade.RestoreCategory(category);
                categoryIdMapping[category.Id] = category.Id;
                Console.WriteLine($"✅ Категория '{category.Name}' создана с ID: {category.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка создания категории '{category.Name}': {ex.Message}");
            }
        }

        int operationsCreated = 0;
        int operationsSkipped = 0;
        
        foreach (var operation in data.Operations)
        {
            if (!accountIdMapping.TryGetValue(operation.BankAccountId, out var mappedAccountId))
            {
                Console.WriteLine($"⚠️  Счет с ID '{operation.BankAccountId}' не найден, операция пропущена.");
                operationsSkipped++;
                continue;
            }

            if (!categoryIdMapping.TryGetValue(operation.CategoryId, out var mappedCategoryId))
            {
                Console.WriteLine($"⚠️  Категория с ID '{operation.CategoryId}' не найдена, операция пропущена.");
                operationsSkipped++;
                continue;
            }

            try
            {
                var restoredOperation = new Operation(
                    operation.Id,
                    operation.Type,
                    mappedAccountId,
                    operation.Amount,
                    operation.Date,
                    mappedCategoryId,
                    operation.Description);
                
                operationFacade.AddOperationWithoutBalanceUpdate(restoredOperation);
                operationsCreated++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка создания операции: {ex.Message}");
                operationsSkipped++;
            }
        }

        Console.WriteLine("\n🔄 Пересчет балансов счетов на основе операций...");
        int balancesRecalculated = 0;
        foreach (var account in data.Accounts)
        {
            var importedAccount = accountFacade.GetAccount(account.Id);
            if (importedAccount != null)
            {
                var oldBalance = importedAccount.Balance;
                balanceRecalculator.RecalculateBalance(importedAccount);
                importedAccount = accountFacade.GetAccount(account.Id);
                balancesRecalculated++;
                
                if (importedAccount != null && oldBalance != importedAccount.Balance)
                {
                    Console.WriteLine($"   Счет '{account.Name}': {oldBalance:C} → {importedAccount.Balance:C}");
                }
            }
        }

        Console.WriteLine($"\n📊 Импорт завершен:");
        Console.WriteLine($"   Создано счетов: {data.Accounts.Count}");
        Console.WriteLine($"   Создано категорий: {data.Categories.Count}");
        Console.WriteLine($"   Создано операций: {operationsCreated}");
        if (operationsSkipped > 0)
        {
            Console.WriteLine($"   Пропущено операций: {operationsSkipped}");
        }
        Console.WriteLine($"   Пересчитано балансов: {balancesRecalculated}");
    }

    protected class ImportData
    {
        public List<BankAccount> Accounts { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Operation> Operations { get; set; } = new();
    }
}
