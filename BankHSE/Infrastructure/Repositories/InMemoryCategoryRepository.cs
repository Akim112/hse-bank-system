using BankHSE.Domain.Entities;
using BankHSE.Domain.Repositories;

namespace BankHSE.Infrastructure.Repositories;

/// <summary>
/// In-memory реализация репозитория для категорий.
/// </summary>
public class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly Dictionary<string, Category> _categories = new();

    public void Add(Category category)
    {
        _categories[category.Id] = category;
    }

    public Category? GetById(string id)
    {
        return _categories.TryGetValue(id, out var category) ? category : null;
    }

    public IEnumerable<Category> GetAll()
    {
        return _categories.Values;
    }

    public void Update(Category category)
    {
        if (_categories.ContainsKey(category.Id))
        {
            _categories[category.Id] = category;
        }
    }

    public void Delete(string id)
    {
        _categories.Remove(id);
    }

    public IEnumerable<Category> GetByType(OperationType type)
    {
        return _categories.Values.Where(c => c.Type == type);
    }
}
