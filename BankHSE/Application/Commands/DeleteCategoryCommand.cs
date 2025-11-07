using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Commands;

/// <summary>
/// Команда для удаления категории (паттерн Команда).
/// </summary>
public class DeleteCategoryCommand : IUndoableCommand
{
    private readonly CategoryFacade _facade;
    private string? _categoryId;
    private Category? _deletedCategory;
    private bool _categoryExists;

    public DeleteCategoryCommand(CategoryFacade facade)
    {
        _facade = facade;
    }

    public void Execute()
    {
        try
        {
            var categories = _facade.GetAllCategories().ToList();
            if (categories.Count == 0)
            {
                Console.WriteLine("📭 Категории отсутствуют.");
                return;
            }

            Console.WriteLine("\n📋 Доступные категории:");
            foreach (var cat in categories)
            {
                Console.WriteLine($"  {cat.Id} - {cat.Name} (тип: {cat.Type})");
            }

            _categoryId = InputHelper.ReadId("\nВведите ID категории для удаления (или 'отмена'): ");
            var category = _facade.GetCategory(_categoryId);
            
            if (category == null)
            {
                Console.WriteLine("❌ Категория не найдена.");
                _categoryExists = false;
                return;
            }

            _deletedCategory = new Category(category.Id, category.Type, category.Name);
            _categoryExists = true;

            _facade.DeleteCategory(_categoryId);
            Console.WriteLine($"✅ Категория '{_deletedCategory.Name}' успешно удалена!");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда удаления категории отменена.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка удаления категории: {ex.Message}");
            throw;
        }
    }

    public string GetDescription()
    {
        return $"Удаление категории: {_deletedCategory?.Name}";
    }

    public void Undo()
    {
        if (_categoryExists && _deletedCategory != null)
        {
            _facade.RestoreCategory(_deletedCategory);
            Console.WriteLine($"✅ Категория '{_deletedCategory.Name}' успешно восстановлена с исходным ID: {_deletedCategory.Id}");
        }
    }

    public void Redo()
    {
        if (_categoryExists && _deletedCategory != null)
        {
            _facade.DeleteCategory(_deletedCategory.Id);
            Console.WriteLine($"✅ Категория '{_deletedCategory.Name}' снова удалена!");
        }
    }
}
