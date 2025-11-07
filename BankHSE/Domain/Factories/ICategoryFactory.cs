using BankHSE.Domain.Entities;

namespace BankHSE.Domain.Factories;

/// <summary>
/// Интерфейс фабрики для создания категорий (паттерн Фабрика).
/// </summary>
public interface ICategoryFactory
{
    /// <summary>
    /// Создает новую категорию с валидацией.
    /// </summary>
    /// <param name="type">Тип категории (доход или расход)</param>
    /// <param name="name">Название категории</param>
    /// <returns>Созданная категория</returns>
    /// <exception cref="ArgumentException">Выбрасывается при невалидных данных</exception>
    Category Create(OperationType type, string name);
}
