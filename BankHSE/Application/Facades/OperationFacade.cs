using BankHSE.Domain.Entities;
using BankHSE.Domain.Factories;
using BankHSE.Domain.Repositories;

namespace BankHSE.Application.Facades;

/// <summary>
/// Фасад для работы с операциями. Предоставляет высокоуровневый API для управления операциями.
/// </summary>
public class OperationFacade
{
    private readonly IOperationRepository _operationRepository;
    private readonly IBankAccountRepository _accountRepository;
    private readonly IOperationFactory _factory;

    public OperationFacade(
        IOperationRepository operationRepository,
        IBankAccountRepository accountRepository,
        IOperationFactory factory)
    {
        _operationRepository = operationRepository;
        _accountRepository = accountRepository;
        _factory = factory;
    }

    /// <summary>
    /// Создает новую финансовую операцию и обновляет баланс счета.
    /// </summary>
    /// <param name="type">Тип операции (доход или расход)</param>
    /// <param name="bankAccountId">Идентификатор счета</param>
    /// <param name="amount">Сумма операции</param>
    /// <param name="date">Дата операции</param>
    /// <param name="categoryId">Идентификатор категории</param>
    /// <param name="description">Описание операции (необязательно)</param>
    /// <returns>Созданная операция</returns>
    public Operation CreateOperation(
        OperationType type,
        string bankAccountId,
        decimal amount,
        DateTime date,
        string categoryId,
        string? description = null)
    {
        var account = _accountRepository.GetById(bankAccountId);
        if (account == null)
        {
            throw new ArgumentException("Счет не найден", nameof(bankAccountId));
        }

        var operation = _factory.Create(type, bankAccountId, amount, date, categoryId, description);
        
        if (type == OperationType.Income)
        {
            account.Balance += amount;
        }
        else
        {
            account.Balance -= amount;
        }

        _operationRepository.Add(operation);
        _accountRepository.Update(account);

        return operation;
    }

    /// <summary>
    /// Получает операцию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор операции</param>
    /// <returns>Операция или null, если операция не найдена</returns>
    public Operation? GetOperation(string id)
    {
        return _operationRepository.GetById(id);
    }

    /// <summary>
    /// Получает все финансовые операции.
    /// </summary>
    /// <returns>Коллекция всех операций</returns>
    public IEnumerable<Operation> GetAllOperations()
    {
        return _operationRepository.GetAll();
    }

    /// <summary>
    /// Получает все операции по указанному счету.
    /// </summary>
    /// <param name="bankAccountId">Идентификатор счета</param>
    /// <returns>Коллекция операций по счету</returns>
    public IEnumerable<Operation> GetOperationsByAccount(string bankAccountId)
    {
        return _operationRepository.GetByBankAccountId(bankAccountId);
    }

    /// <summary>
    /// Получает все операции в указанном диапазоне дат.
    /// </summary>
    /// <param name="startDate">Начальная дата</param>
    /// <param name="endDate">Конечная дата</param>
    /// <returns>Коллекция операций в диапазоне дат</returns>
    public IEnumerable<Operation> GetOperationsByDateRange(DateTime startDate, DateTime endDate)
    {
        return _operationRepository.GetByDateRange(startDate, endDate);
    }

    /// <summary>
    /// Удаляет операцию по идентификатору и обновляет баланс счета.
    /// </summary>
    /// <param name="id">Идентификатор операции</param>
    public void DeleteOperation(string id)
    {
        var operation = _operationRepository.GetById(id);
        if (operation == null)
        {
            return;
        }

        var account = _accountRepository.GetById(operation.BankAccountId);
        if (account != null)
        {
            if (operation.Type == OperationType.Income)
            {
                account.Balance -= operation.Amount;
            }
            else
            {
                account.Balance += operation.Amount;
            }
            _accountRepository.Update(account);
        }

        _operationRepository.Delete(id);
    }

    /// <summary>
    /// Восстанавливает операцию с заданным ID. Используется для Undo/Redo и импорта данных.
    /// </summary>
    public Operation RestoreOperation(Operation operation)
    {
        var account = _accountRepository.GetById(operation.BankAccountId);
        if (account == null)
        {
            throw new ArgumentException("Счет не найден", nameof(operation));
        }

        if (operation.Type == OperationType.Income)
        {
            account.Balance += operation.Amount;
        }
        else
        {
            account.Balance -= operation.Amount;
        }

        _operationRepository.Add(operation);
        _accountRepository.Update(account);

        return operation;
    }

    /// <summary>
    /// Добавляет операцию без обновления баланса счета. Используется при импорте данных,
    /// когда балансы пересчитываются после импорта всех операций.
    /// </summary>
    public Operation AddOperationWithoutBalanceUpdate(Operation operation)
    {
        var account = _accountRepository.GetById(operation.BankAccountId);
        if (account == null)
        {
            throw new ArgumentException("Счет не найден", nameof(operation));
        }

        _operationRepository.Add(operation);

        return operation;
    }
}
