using BankHSE.Domain.Entities;

namespace BankHSE.Domain.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с категориями.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>
    /// Добавляет новую категорию в репозиторий.
    /// </summary>
    /// <param name="category">Категория для добавления</param>
    void Add(Category category);

    /// <summary>
    /// Получает категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>Категория или null, если категория не найдена</returns>
    Category? GetById(string id);

    /// <summary>
    /// Получает все категории из репозитория.
    /// </summary>
    /// <returns>Коллекция всех категорий</returns>
    IEnumerable<Category> GetAll();

    /// <summary>
    /// Обновляет информацию о категории в репозитории.
    /// </summary>
    /// <param name="category">Категория для обновления</param>
    void Update(Category category);

    /// <summary>
    /// Удаляет категорию из репозитория по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    void Delete(string id);

    /// <summary>
    /// Получает все категории указанного типа.
    /// </summary>
    /// <param name="type">Тип категории (доход или расход)</param>
    /// <returns>Коллекция категорий указанного типа</returns>
    IEnumerable<Category> GetByType(OperationType type);
}
