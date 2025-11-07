using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Commands;

/// <summary>
/// Команда для редактирования банковского счета (паттерн Команда).
/// </summary>
public class UpdateAccountCommand : IUndoableCommand
{
    private readonly BankAccountFacade _facade;
    private string? _accountId;
    private BankAccount? _originalAccount;
    private BankAccount? _updatedAccount;
    private string? _newName;
    private decimal? _newInitialBalance;

    public UpdateAccountCommand(BankAccountFacade facade)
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
                throw new OperationCanceledException("Нет счетов для редактирования");
            }

            Console.WriteLine("\n📋 Доступные счета:");
            foreach (var acc in accounts)
            {
                Console.WriteLine($"  {acc.Id} - {acc.Name} (баланс: {acc.Balance:C})");
            }

            BankAccount? account = null;
            while (account == null)
            {
                _accountId = InputHelper.ReadId("\nВведите ID счета для редактирования (или 'отмена'): ");
                account = _facade.GetAccount(_accountId);
                
                if (account == null)
                {
                    Console.WriteLine("❌ Счет не найден. Пожалуйста, введите корректный ID счета.");
                }
            }

            _originalAccount = new BankAccount(account.Id, account.Name, account.Balance)
            {
                InitialBalance = account.InitialBalance
            };

            Console.WriteLine($"\n📝 Редактирование счета: {account.Name}");
            Console.WriteLine($"Текущее название: {account.Name}");
            Console.WriteLine($"Текущий начальный баланс: {account.InitialBalance:C}");
            Console.WriteLine($"Текущий баланс: {account.Balance:C}");

            var newNameInput = InputHelper.ReadSimpleString(
                "\nВведите новое название счета (или Enter для сохранения текущего): "
            );

            if (string.IsNullOrWhiteSpace(newNameInput))
            {
                _newName = account.Name;
            }
            else
            {
                _newName = newNameInput;
            }

            var newInitialBalanceInput = InputHelper.ReadSimpleString(
                "Введите новый начальный баланс (или Enter для сохранения текущего): "
            );

            if (string.IsNullOrWhiteSpace(newInitialBalanceInput))
            {
                _newInitialBalance = account.InitialBalance;
            }
            else
            {
                if (decimal.TryParse(newInitialBalanceInput, out var parsedBalance))
                {
                    _newInitialBalance = parsedBalance;
                }
                else
                {
                    Console.WriteLine("❌ Неверный формат числа. Используется текущий баланс.");
                    _newInitialBalance = account.InitialBalance;
                }
            }

            account.Name = _newName;
            account.InitialBalance = _newInitialBalance.Value;
            // Баланс не меняем при редактировании, он пересчитывается на основе операций

            _facade.UpdateAccount(account);
            _updatedAccount = account;

            Console.WriteLine($"✅ Счет успешно обновлен!");
            Console.WriteLine($"   ID: {account.Id}");
            Console.WriteLine($"   Название: {account.Name}");
            Console.WriteLine($"   Начальный баланс: {account.InitialBalance:C}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда редактирования счета отменена.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка редактирования счета: {ex.Message}");
            throw;
        }
    }

    public string GetDescription()
    {
        return $"Редактирование счета: {_accountId}";
    }

    public void Undo()
    {
        if (_originalAccount != null && !string.IsNullOrEmpty(_accountId))
        {
            _facade.UpdateAccount(_originalAccount);
            Console.WriteLine($"✅ Изменения в счете [{_accountId}] отменены.");
        }
    }

    public void Redo()
    {
        if (_updatedAccount != null)
        {
            _facade.UpdateAccount(_updatedAccount);
            Console.WriteLine($"✅ Изменения в счете [{_accountId}] восстановлены.");
        }
    }
}

