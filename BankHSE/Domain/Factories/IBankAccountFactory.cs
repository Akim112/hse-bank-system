using BankHSE.Domain.Entities;

namespace BankHSE.Domain.Factories;

/// <summary>
/// Интерфейс фабрики для создания банковских счетов (паттерн Фабрика).
/// </summary>
public interface IBankAccountFactory
{
    /// <summary>
    /// Создает новый банковский счет с валидацией.
    /// </summary>
    /// <param name="name">Название счета</param>
    /// <param name="initialBalance">Начальный баланс счета</param>
    /// <returns>Созданный счет</returns>
    /// <exception cref="ArgumentException">Выбрасывается при невалидных данных</exception>
    BankAccount Create(string name, decimal initialBalance = 0);
}
