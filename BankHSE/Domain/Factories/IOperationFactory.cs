using BankHSE.Domain.Entities;

namespace BankHSE.Domain.Factories;

/// <summary>
/// Интерфейс фабрики для создания финансовых операций (паттерн Фабрика).
/// </summary>
public interface IOperationFactory
{
    /// <summary>
    /// Создает новую финансовую операцию с валидацией.
    /// </summary>
    /// <param name="type">Тип операции (доход или расход)</param>
    /// <param name="bankAccountId">Идентификатор счета</param>
    /// <param name="amount">Сумма операции</param>
    /// <param name="date">Дата операции</param>
    /// <param name="categoryId">Идентификатор категории</param>
    /// <param name="description">Описание операции (необязательно)</param>
    /// <returns>Созданная операция</returns>
    /// <exception cref="ArgumentException">Выбрасывается при невалидных данных (например, отрицательная или нулевая сумма)</exception>
    Operation Create(OperationType type, string bankAccountId, decimal amount, DateTime date, string categoryId, string? description = null);
}
