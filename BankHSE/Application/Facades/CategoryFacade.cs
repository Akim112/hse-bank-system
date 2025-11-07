using BankHSE.Domain.Entities;
using BankHSE.Domain.Factories;
using BankHSE.Domain.Repositories;

namespace BankHSE.Application.Facades;

/// <summary>
/// Фасад для работы с категориями. Предоставляет высокоуровневый API для управления категориями.
/// </summary>
public class CategoryFacade
{
    private readonly ICategoryRepository _repository;
    private readonly ICategoryFactory _factory;

    public CategoryFacade(ICategoryRepository repository, ICategoryFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    /// <summary>
    /// Создает новую категорию.
    /// </summary>
    /// <param name="type">Тип категории (доход или расход)</param>
    /// <param name="name">Название категории</param>
    /// <returns>Созданная категория</returns>
    public Category CreateCategory(OperationType type, string name)
    {
        var category = _factory.Create(type, name);
        _repository.Add(category);
        return category;
    }

    /// <summary>
    /// Получает категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>Категория или null, если категория не найдена</returns>
    public Category? GetCategory(string id)
    {
        return _repository.GetById(id);
    }

    /// <summary>
    /// Получает все категории.
    /// </summary>
    /// <returns>Коллекция всех категорий</returns>
    public IEnumerable<Category> GetAllCategories()
    {
        return _repository.GetAll();
    }

    /// <summary>
    /// Получает все категории указанного типа.
    /// </summary>
    /// <param name="type">Тип категории (доход или расход)</param>
    /// <returns>Коллекция категорий указанного типа</returns>
    public IEnumerable<Category> GetCategoriesByType(OperationType type)
    {
        return _repository.GetByType(type);
    }

    /// <summary>
    /// Обновляет информацию о категории.
    /// </summary>
    /// <param name="category">Категория для обновления</param>
    public void UpdateCategory(Category category)
    {
        _repository.Update(category);
    }

    /// <summary>
    /// Удаляет категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    public void DeleteCategory(string id)
    {
        _repository.Delete(id);
    }

    /// <summary>
    /// Восстанавливает категорию с заданным ID. Используется для Undo/Redo и импорта данных.
    /// </summary>
    public Category RestoreCategory(Category category)
    {
        _repository.Add(category);
        return category;
    }
}
