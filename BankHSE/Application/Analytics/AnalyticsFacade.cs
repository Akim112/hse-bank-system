using BankHSE.Domain.Entities;
using BankHSE.Domain.Repositories;

namespace BankHSE.Application.Analytics;

/// <summary>
/// Фасад для аналитики финансовых данных. Предоставляет методы для расчета статистики по операциям.
/// </summary>
public class AnalyticsFacade
{
    private readonly IOperationRepository _operationRepository;
    private readonly ICategoryRepository _categoryRepository;

    public AnalyticsFacade(IOperationRepository operationRepository, ICategoryRepository categoryRepository)
    {
        _operationRepository = operationRepository;
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// Вычисляет разницу между доходами и расходами за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <returns>Разница между доходами и расходами</returns>
    public decimal CalculateIncomeExpenseDifference(DateTime startDate, DateTime endDate)
    {
        var operations = _operationRepository.GetByDateRange(startDate, endDate);
        
        var totalIncome = operations
            .Where(o => o.Type == OperationType.Income)
            .Sum(o => o.Amount);
        
        var totalExpense = operations
            .Where(o => o.Type == OperationType.Expense)
            .Sum(o => o.Amount);

        return totalIncome - totalExpense;
    }

    /// <summary>
    /// Группирует операции указанного типа по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <param name="type">Тип операций (доход или расход)</param>
    /// <returns>Словарь с суммами по категориям</returns>
    public Dictionary<string, decimal> GroupByCategories(DateTime startDate, DateTime endDate, OperationType type)
    {
        var operations = _operationRepository.GetByDateRange(startDate, endDate)
            .Where(o => o.Type == type);

        var result = new Dictionary<string, decimal>();

        foreach (var operation in operations)
        {
            var category = _categoryRepository.GetById(operation.CategoryId);
            var categoryName = category?.Name ?? "Неизвестная категория";

            if (result.ContainsKey(categoryName))
            {
                result[categoryName] += operation.Amount;
            }
            else
            {
                result[categoryName] = operation.Amount;
            }
        }

        return result;
    }

    /// <summary>
    /// Группирует доходы по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <returns>Словарь с суммами доходов по категориям</returns>
    public Dictionary<string, decimal> GroupIncomesByCategories(DateTime startDate, DateTime endDate)
    {
        return GroupByCategories(startDate, endDate, OperationType.Income);
    }

    /// <summary>
    /// Группирует расходы по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <returns>Словарь с суммами расходов по категориям</returns>
    public Dictionary<string, decimal> GroupExpensesByCategories(DateTime startDate, DateTime endDate)
    {
        return GroupByCategories(startDate, endDate, OperationType.Expense);
    }

    /// <summary>
    /// Возвращает диапазон дат всех операций (самая ранняя и самая поздняя даты).
    /// </summary>
    /// <returns>Кортеж с самой ранней и самой поздней датами операций</returns>
    public (DateTime? earliestDate, DateTime? latestDate) GetDateRange()
    {
        var allOperations = _operationRepository.GetAll().ToList();
        if (!allOperations.Any())
        {
            return (null, null);
        }

        var earliestDate = allOperations.Min(o => o.Date);
        var latestDate = allOperations.Max(o => o.Date);
        return (earliestDate, latestDate);
    }

    /// <summary>
    /// Вычисляет разницу между доходами и расходами за все время.
    /// </summary>
    /// <returns>Разница между доходами и расходами</returns>
    public decimal CalculateIncomeExpenseDifferenceAll()
    {
        var allOperations = _operationRepository.GetAll();
        
        var totalIncome = allOperations
            .Where(o => o.Type == OperationType.Income)
            .Sum(o => o.Amount);
        
        var totalExpense = allOperations
            .Where(o => o.Type == OperationType.Expense)
            .Sum(o => o.Amount);

        return totalIncome - totalExpense;
    }

    /// <summary>
    /// Группирует доходы по категориям за все время.
    /// </summary>
    /// <returns>Словарь с суммами доходов по категориям</returns>
    public Dictionary<string, decimal> GroupIncomesByCategoriesAll()
    {
        var allOperations = _operationRepository.GetAll()
            .Where(o => o.Type == OperationType.Income);

        var result = new Dictionary<string, decimal>();

        foreach (var operation in allOperations)
        {
            var category = _categoryRepository.GetById(operation.CategoryId);
            var categoryName = category?.Name ?? "Неизвестная категория";

            if (result.ContainsKey(categoryName))
            {
                result[categoryName] += operation.Amount;
            }
            else
            {
                result[categoryName] = operation.Amount;
            }
        }

        return result;
    }

    /// <summary>
    /// Группирует расходы по категориям за все время.
    /// </summary>
    /// <returns>Словарь с суммами расходов по категориям</returns>
    public Dictionary<string, decimal> GroupExpensesByCategoriesAll()
    {
        var allOperations = _operationRepository.GetAll()
            .Where(o => o.Type == OperationType.Expense);

        var result = new Dictionary<string, decimal>();

        foreach (var operation in allOperations)
        {
            var category = _categoryRepository.GetById(operation.CategoryId);
            var categoryName = category?.Name ?? "Неизвестная категория";

            if (result.ContainsKey(categoryName))
            {
                result[categoryName] += operation.Amount;
            }
            else
            {
                result[categoryName] = operation.Amount;
            }
        }

        return result;
    }
}
