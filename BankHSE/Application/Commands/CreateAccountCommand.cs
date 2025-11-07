using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Commands;

/// <summary>
/// Команда для создания нового банковского счета (паттерн Команда).
/// </summary>
public class CreateAccountCommand : IUndoableCommand
{
    private readonly BankAccountFacade _facade;
    private string? _name;
    private decimal _initialBalance;
    private BankAccount? _createdAccount;
    private string? _accountId;

    public CreateAccountCommand(BankAccountFacade facade)
    {
        _facade = facade;
    }

    public void Execute()
    {
        try
        {
            _name = InputHelper.ReadString(
                "Введите название счета (или 'отмена' для отмены команды): ",
                input => !string.IsNullOrWhiteSpace(input),
                "❌ Ошибка: Название счета не может быть пустым."
            );

            _initialBalance = InputHelper.ReadDecimal(
                "Введите начальный баланс (или 'отмена' для отмены команды): "
            );

            _createdAccount = _facade.CreateAccount(_name, _initialBalance);
            _accountId = _createdAccount.Id;
            Console.WriteLine($"✅ Счет '{_name}' успешно создан! ID: {_accountId}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда создания счета отменена.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка создания счета: {ex.Message}");
            throw;
        }
    }

    public string GetDescription()
    {
        return $"Создание счета: {_name} с начальным балансом {_initialBalance}";
    }

    public void Undo()
    {
        if (!string.IsNullOrEmpty(_accountId) && _createdAccount != null)
        {
            _facade.DeleteAccount(_accountId);
            Console.WriteLine($"✅ Счет [{_accountId}] {_name} удален.");
        }
    }

    public void Redo()
    {
        if (!string.IsNullOrEmpty(_name))
        {
            _createdAccount = _facade.CreateAccount(_name, _initialBalance);
            _accountId = _createdAccount.Id;
            Console.WriteLine($"✅ Счет '{_name}' успешно восстановлен! ID: {_accountId}");
        }
    }
}
