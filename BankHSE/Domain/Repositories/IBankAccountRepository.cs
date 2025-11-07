using BankHSE.Domain.Entities;

namespace BankHSE.Domain.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с банковскими счетами.
/// </summary>
public interface IBankAccountRepository
{
    /// <summary>
    /// Добавляет новый счет в репозиторий.
    /// </summary>
    /// <param name="account">Счет для добавления</param>
    void Add(BankAccount account);

    /// <summary>
    /// Получает счет по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор счета</param>
    /// <returns>Счет или null, если счет не найден</returns>
    BankAccount? GetById(string id);

    /// <summary>
    /// Получает все счета из репозитория.
    /// </summary>
    /// <returns>Коллекция всех счетов</returns>
    IEnumerable<BankAccount> GetAll();

    /// <summary>
    /// Обновляет информацию о счете в репозитории.
    /// </summary>
    /// <param name="account">Счет для обновления</param>
    void Update(BankAccount account);

    /// <summary>
    /// Удаляет счет из репозитория по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор счета</param>
    void Delete(string id);
}
