using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Commands;

/// <summary>
/// Команда для создания новой финансовой операции (паттерн Команда).
/// </summary>
public class CreateOperationCommand : IUndoableCommand
{
    private readonly OperationFacade _operationFacade;
    private readonly BankAccountFacade _accountFacade;
    private readonly CategoryFacade _categoryFacade;
    
    private OperationType? _type;
    private string? _bankAccountId;
    private decimal _amount;
    private DateTime _date;
    private string? _categoryId;
    private string? _description;
    private Operation? _createdOperation;
    private string? _operationId;

    public CreateOperationCommand(
        OperationFacade operationFacade,
        BankAccountFacade accountFacade,
        CategoryFacade categoryFacade)
    {
        _operationFacade = operationFacade;
        _accountFacade = accountFacade;
        _categoryFacade = categoryFacade;
    }

    public void Execute()
    {
        try
        {
            _type = InputHelper.ReadOperationType();

            var accounts = _accountFacade.GetAllAccounts().ToList();
            if (accounts.Count == 0)
            {
                Console.WriteLine("❌ Нет доступных счетов. Сначала создайте счет.");
                return;
            }

            Console.WriteLine("\n📋 Доступные счета:");
            foreach (var account in accounts)
            {
                Console.WriteLine($"  {account.Id} - {account.Name} (баланс: {account.Balance:C})");
            }
            
            BankAccount? selectedAccount = null;
            while (selectedAccount == null)
            {
                _bankAccountId = InputHelper.ReadId("\nВведите ID счета (или 'отмена'): ");
                selectedAccount = _accountFacade.GetAccount(_bankAccountId);
                
                if (selectedAccount == null)
                {
                    Console.WriteLine("❌ Счет не найден. Пожалуйста, введите корректный ID счета.");
                }
            }

            var categoryType = _type.Value;
            var categories = _categoryFacade.GetCategoriesByType(categoryType).ToList();
            if (categories.Count == 0)
            {
                Console.WriteLine($"❌ Нет категорий типа {categoryType}. Сначала создайте категорию.");
                return;
            }

            Console.WriteLine($"\n📋 Доступные категории ({categoryType}):");
            foreach (var category in categories)
            {
                Console.WriteLine($"  {category.Id} - {category.Name}");
            }
            
            Category? selectedCategory = null;
            while (selectedCategory == null)
            {
                _categoryId = InputHelper.ReadId("\nВведите ID категории (или 'отмена'): ");
                selectedCategory = _categoryFacade.GetCategory(_categoryId);
                
                if (selectedCategory == null)
                {
                    Console.WriteLine("❌ Категория не найдена. Пожалуйста, введите корректный ID категории.");
                }
                else if (selectedCategory.Type != categoryType)
                {
                    Console.WriteLine($"❌ Категория имеет тип {selectedCategory.Type}, а требуется {categoryType}.");
                    selectedCategory = null; // Сбрасываем, чтобы продолжить цикл
                }
            }

            // Ввод суммы
            _amount = InputHelper.ReadDecimal(
                "Введите сумму операции (или 'отмена'): ",
                amount => amount > 0,
                "❌ Ошибка: Сумма должна быть положительной."
            );

            // Ввод даты
            _date = InputHelper.ReadDate("Введите дату операции (ГГГГ-ММ-ДД, или 'отмена'): ");

            // Ввод описания (необязательно)
            _description = InputHelper.ReadSimpleString("Введите описание операции (необязательно, Enter для пропуска): ").Trim();
            if (string.IsNullOrWhiteSpace(_description))
            {
                _description = null;
            }

            _createdOperation = _operationFacade.CreateOperation(
                _type.Value,
                _bankAccountId!,
                _amount,
                _date,
                _categoryId!,
                _description);
            
            _operationId = _createdOperation.Id;
            Console.WriteLine($"✅ Операция успешно создана! ID: {_operationId}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда создания операции отменена.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка создания операции: {ex.Message}");
            throw;
        }
    }

    public string GetDescription()
    {
        return $"Создание операции: {_type} на сумму {_amount} от {_date:yyyy-MM-dd}";
    }

    public void Undo()
    {
        if (!string.IsNullOrEmpty(_operationId) && _createdOperation != null)
        {
            _operationFacade.DeleteOperation(_operationId);
            Console.WriteLine($"✅ Операция [{_operationId}] удалена.");
        }
    }

    public void Redo()
    {
        if (_type.HasValue && !string.IsNullOrEmpty(_bankAccountId) && !string.IsNullOrEmpty(_categoryId))
        {
            _createdOperation = _operationFacade.CreateOperation(
                _type.Value,
                _bankAccountId,
                _amount,
                _date,
                _categoryId,
                _description);
            
            _operationId = _createdOperation.Id;
            Console.WriteLine($"✅ Операция успешно восстановлена! ID: {_operationId}");
        }
    }
}

