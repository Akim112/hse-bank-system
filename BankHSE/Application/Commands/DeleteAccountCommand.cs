using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Commands;

/// <summary>
/// Команда для удаления банковского счета (паттерн Команда).
/// </summary>
public class DeleteAccountCommand : IUndoableCommand
{
    private readonly BankAccountFacade _facade;
    private string? _accountId;
    private BankAccount? _deletedAccount;
    private bool _accountExists;

    public DeleteAccountCommand(BankAccountFacade facade)
    {
        _facade = facade;
    }

    public void Execute()
    {
        try
        {
            var accounts = _facade.GetAllAccounts().ToList();
            if (accounts.Count == 0)
            {
                Console.WriteLine("📭 Счета отсутствуют.");
                return;
            }

            Console.WriteLine("\n📋 Доступные счета:");
            foreach (var acc in accounts)
            {
                Console.WriteLine($"  {acc.Id} - {acc.Name} (баланс: {acc.Balance:C})");
            }

            _accountId = InputHelper.ReadId("\nВведите ID счета для удаления (или 'отмена'): ");
            var account = _facade.GetAccount(_accountId);
            
            if (account == null)
            {
                Console.WriteLine("❌ Счет не найден.");
                _accountExists = false;
                return;
            }

            _deletedAccount = new BankAccount(account.Id, account.Name, account.Balance)
            {
                InitialBalance = account.InitialBalance
            };
            _accountExists = true;

            _facade.DeleteAccount(_accountId);
            Console.WriteLine($"✅ Счет '{_deletedAccount.Name}' успешно удален!");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда удаления счета отменена.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка удаления счета: {ex.Message}");
            throw;
        }
    }

    public string GetDescription()
    {
        return $"Удаление счета: {_deletedAccount?.Name}";
    }

    public void Undo()
    {
        if (_accountExists && _deletedAccount != null)
        {
            _facade.RestoreAccount(_deletedAccount);
            Console.WriteLine($"✅ Счет '{_deletedAccount.Name}' успешно восстановлен с исходным ID: {_deletedAccount.Id}");
        }
    }

    public void Redo()
    {
        if (_accountExists && _deletedAccount != null)
        {
            _facade.DeleteAccount(_deletedAccount.Id);
            Console.WriteLine($"✅ Счет '{_deletedAccount.Name}' снова удален!");
        }
    }
}
