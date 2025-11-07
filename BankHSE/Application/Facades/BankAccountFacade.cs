using BankHSE.Domain.Entities;
using BankHSE.Domain.Factories;
using BankHSE.Domain.Repositories;

namespace BankHSE.Application.Facades;

/// <summary>
/// Фасад для работы со счетами. Предоставляет высокоуровневый API для управления счетами.
/// </summary>
public class BankAccountFacade
{
    private readonly IBankAccountRepository _repository;
    private readonly IBankAccountFactory _factory;

    public BankAccountFacade(IBankAccountRepository repository, IBankAccountFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    /// <summary>
    /// Создает новый банковский счет.
    /// </summary>
    /// <param name="name">Название счета</param>
    /// <param name="initialBalance">Начальный баланс счета</param>
    /// <returns>Созданный счет</returns>
    public BankAccount CreateAccount(string name, decimal initialBalance = 0)
    {
        var account = _factory.Create(name, initialBalance);
        _repository.Add(account);
        return account;
    }

    /// <summary>
    /// Получает счет по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор счета</param>
    /// <returns>Счет или null, если счет не найден</returns>
    public BankAccount? GetAccount(string id)
    {
        return _repository.GetById(id);
    }

    /// <summary>
    /// Получает все банковские счета.
    /// </summary>
    /// <returns>Коллекция всех счетов</returns>
    public IEnumerable<BankAccount> GetAllAccounts()
    {
        return _repository.GetAll();
    }

    /// <summary>
    /// Обновляет информацию о счете.
    /// </summary>
    /// <param name="account">Счет для обновления</param>
    public void UpdateAccount(BankAccount account)
    {
        _repository.Update(account);
    }

    /// <summary>
    /// Удаляет счет по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор счета</param>
    public void DeleteAccount(string id)
    {
        _repository.Delete(id);
    }

    /// <summary>
    /// Восстанавливает счет с заданным ID. Используется для Undo/Redo и импорта данных.
    /// </summary>
    public BankAccount RestoreAccount(BankAccount account)
    {
        _repository.Add(account);
        return account;
    }
}
