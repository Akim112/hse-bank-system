using BankHSE.Domain.Entities;
using BankHSE.Domain.Helpers;

namespace BankHSE.Domain.Factories;

/// <summary>
/// Фабрика для создания категорий (паттерн Фабрика). Обеспечивает валидацию при создании.
/// </summary>
public class CategoryFactory : ICategoryFactory
{
    public Category Create(OperationType type, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название категории не может быть пустым", nameof(name));
        }

        var id = IdGenerator.GenerateCategoryId();
        return new Category(id, type, name);
    }
}
