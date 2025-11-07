using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Commands;

/// <summary>
/// Команда для создания новой категории (паттерн Команда).
/// </summary>
public class CreateCategoryCommand : IUndoableCommand
{
    private readonly CategoryFacade _facade;
    private OperationType? _type;
    private string? _name;
    private Category? _createdCategory;
    private string? _categoryId;

    public CreateCategoryCommand(CategoryFacade facade)
    {
        _facade = facade;
    }

    public void Execute()
    {
        try
        {
            _type = InputHelper.ReadOperationType();

            _name = InputHelper.ReadString(
                "Введите название категории (или 'отмена' для отмены команды): ",
                input => !string.IsNullOrWhiteSpace(input),
                "❌ Ошибка: Название категории не может быть пустым."
            );

            _createdCategory = _facade.CreateCategory(_type.Value, _name);
            _categoryId = _createdCategory.Id;
            Console.WriteLine($"✅ Категория '{_name}' успешно создана! ID: {_categoryId}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда создания категории отменена.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка создания категории: {ex.Message}");
            throw;
        }
    }

    public string GetDescription()
    {
        return $"Создание категории: {_name} (тип: {_type})";
    }

    public void Undo()
    {
        if (!string.IsNullOrEmpty(_categoryId) && _createdCategory != null)
        {
            _facade.DeleteCategory(_categoryId);
            Console.WriteLine($"✅ Категория [{_categoryId}] {_name} удалена.");
        }
    }

    public void Redo()
    {
        if (_type.HasValue && !string.IsNullOrEmpty(_name))
        {
            _createdCategory = _facade.CreateCategory(_type.Value, _name);
            _categoryId = _createdCategory.Id;
            Console.WriteLine($"✅ Категория '{_name}' успешно восстановлена! ID: {_categoryId}");
        }
    }
}
