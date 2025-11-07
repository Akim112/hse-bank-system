using BankHSE.Domain.Entities;

namespace BankHSE.Domain.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с финансовыми операциями.
/// </summary>
public interface IOperationRepository
{
    /// <summary>
    /// Добавляет новую операцию в репозиторий.
    /// </summary>
    /// <param name="operation">Операция для добавления</param>
    void Add(Operation operation);

    /// <summary>
    /// Получает операцию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор операции</param>
    /// <returns>Операция или null, если операция не найдена</returns>
    Operation? GetById(string id);

    /// <summary>
    /// Получает все операции из репозитория.
    /// </summary>
    /// <returns>Коллекция всех операций</returns>
    IEnumerable<Operation> GetAll();

    /// <summary>
    /// Обновляет информацию об операции в репозитории.
    /// </summary>
    /// <param name="operation">Операция для обновления</param>
    void Update(Operation operation);

    /// <summary>
    /// Удаляет операцию из репозитория по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор операции</param>
    void Delete(string id);

    /// <summary>
    /// Получает все операции по указанному счету.
    /// </summary>
    /// <param name="bankAccountId">Идентификатор счета</param>
    /// <returns>Коллекция операций по счету</returns>
    IEnumerable<Operation> GetByBankAccountId(string bankAccountId);

    /// <summary>
    /// Получает все операции в указанном диапазоне дат.
    /// </summary>
    /// <param name="startDate">Начальная дата</param>
    /// <param name="endDate">Конечная дата</param>
    /// <returns>Коллекция операций в диапазоне дат</returns>
    IEnumerable<Operation> GetByDateRange(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Получает все операции по указанной категории.
    /// </summary>
    /// <param name="categoryId">Идентификатор категории</param>
    /// <returns>Коллекция операций по категории</returns>
    IEnumerable<Operation> GetByCategoryId(string categoryId);
}
