using BankHSE.Domain.Entities;
using BankHSE.Domain.Helpers;

namespace BankHSE.Domain.Factories;

/// <summary>
/// Фабрика для создания счетов (паттерн Фабрика). Обеспечивает валидацию при создании.
/// </summary>
public class BankAccountFactory : IBankAccountFactory
{
    public BankAccount Create(string name, decimal initialBalance = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название счета не может быть пустым", nameof(name));
        }

        var id = IdGenerator.GenerateAccountId();
        return new BankAccount(id, name, initialBalance);
    }
}
