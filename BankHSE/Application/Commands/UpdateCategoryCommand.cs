using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Commands;

/// <summary>
/// Команда для редактирования категории (паттерн Команда).
/// </summary>
public class UpdateCategoryCommand : IUndoableCommand
{
    private readonly CategoryFacade _facade;
    private string? _categoryId;
    private Category? _originalCategory;
    private Category? _updatedCategory;
    private string? _newName;
    private OperationType? _newType;

    public UpdateCategoryCommand(CategoryFacade facade)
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
                throw new OperationCanceledException("Нет категорий для редактирования");
            }

            Console.WriteLine("\n📋 Доступные категории:");
            foreach (var cat in categories)
            {
                Console.WriteLine($"  {cat.Id} - {cat.Name} ({cat.Type})");
            }

            Category? category = null;
            while (category == null)
            {
                _categoryId = InputHelper.ReadId("\nВведите ID категории для редактирования (или 'отмена'): ");
                category = _facade.GetCategory(_categoryId);
                
                if (category == null)
                {
                    Console.WriteLine("❌ Категория не найдена. Пожалуйста, введите корректный ID категории.");
                }
            }

            _originalCategory = new Category(category.Id, category.Type, category.Name);

            Console.WriteLine($"\n📝 Редактирование категории: {category.Name}");
            Console.WriteLine($"Текущее название: {category.Name}");
            Console.WriteLine($"Текущий тип: {category.Type}");

            var newNameInput = InputHelper.ReadSimpleString(
                "\nВведите новое название категории (или Enter для сохранения текущего): "
            );

            if (string.IsNullOrWhiteSpace(newNameInput))
            {
                _newName = category.Name;
            }
            else
            {
                _newName = newNameInput;
            }

            Console.WriteLine("\nВыберите новый тип категории:");
            Console.WriteLine("1. Доход (Income)");
            Console.WriteLine("2. Расход (Expense)");
            Console.WriteLine("0. Оставить текущий тип");

            var typeChoice = InputHelper.ReadInt("Ваш выбор: ", x => x >= 0 && x <= 2, "❌ Введите число от 0 до 2.");

            if (typeChoice == 0)
            {
                _newType = category.Type;
            }
            else
            {
                _newType = typeChoice == 1 ? OperationType.Income : OperationType.Expense;
            }

            category.Name = _newName;
            category.Type = _newType.Value;

            _facade.UpdateCategory(category);
            _updatedCategory = category;

            Console.WriteLine($"✅ Категория успешно обновлена!");
            Console.WriteLine($"   ID: {category.Id}");
            Console.WriteLine($"   Название: {category.Name}");
            Console.WriteLine($"   Тип: {category.Type}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда редактирования категории отменена.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка редактирования категории: {ex.Message}");
            throw;
        }
    }

    public string GetDescription()
    {
        return $"Редактирование категории: {_categoryId}";
    }

    public void Undo()
    {
        if (_originalCategory != null && !string.IsNullOrEmpty(_categoryId))
        {
            _facade.UpdateCategory(_originalCategory);
            Console.WriteLine($"✅ Изменения в категории [{_categoryId}] отменены.");
        }
    }

    public void Redo()
    {
        if (_updatedCategory != null)
        {
            _facade.UpdateCategory(_updatedCategory);
            Console.WriteLine($"✅ Изменения в категории [{_categoryId}] восстановлены.");
        }
    }
}

