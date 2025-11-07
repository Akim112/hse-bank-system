using BankHSE.Domain.Entities;
using BankHSE.Domain.Helpers;

namespace BankHSE.Domain.Factories;

/// <summary>
/// Фабрика для создания операций (паттерн Фабрика). Обеспечивает валидацию при создании.
/// </summary>
public class OperationFactory : IOperationFactory
{
    public Operation Create(OperationType type, string bankAccountId, decimal amount, DateTime date, string categoryId, string? description = null)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Сумма операции не может быть отрицательной", nameof(amount));
        }

        if (amount == 0)
        {
            throw new ArgumentException("Сумма операции не может быть нулевой", nameof(amount));
        }

        var id = IdGenerator.GenerateOperationId();
        return new Operation(id, type, bankAccountId, amount, date, categoryId, description);
    }
}
