using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Commands;

/// <summary>
/// Команда для удаления финансовой операции (паттерн Команда).
/// </summary>
public class DeleteOperationCommand : IUndoableCommand
{
    private readonly OperationFacade _operationFacade;
    private readonly BankAccountFacade _accountFacade;
    
    private string? _operationId;
    private Operation? _deletedOperation;
    private bool _operationExists;

    public DeleteOperationCommand(OperationFacade operationFacade, BankAccountFacade accountFacade)
    {
        _operationFacade = operationFacade;
        _accountFacade = accountFacade;
    }

    public void Execute()
    {
        try
        {
            var operations = _operationFacade.GetAllOperations().ToList();
            if (operations.Count == 0)
            {
                Console.WriteLine("📭 Операции отсутствуют.");
                return;
            }

            Console.WriteLine("\n📋 Доступные операции:");
            foreach (var op in operations)
            {
                var account = _accountFacade.GetAccount(op.BankAccountId);
                Console.WriteLine($"  {op.Id} - {op.Type} {op.Amount:C} ({op.Date:yyyy-MM-dd}) - Счет: {account?.Name ?? "Неизвестен"}");
            }

            _operationId = InputHelper.ReadId("\nВведите ID операции для удаления (или 'отмена'): ");
            var operation = _operationFacade.GetOperation(_operationId);
            
            if (operation == null)
            {
                Console.WriteLine("❌ Операция не найдена.");
                _operationExists = false;
                return;
            }

            _deletedOperation = operation;
            _operationExists = true;

            _operationFacade.DeleteOperation(_operationId);
            Console.WriteLine($"✅ Операция успешно удалена! Возвращено на счет: {operation.Amount:C}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда удаления операции отменена.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка удаления операции: {ex.Message}");
            throw;
        }
    }

    public string GetDescription()
    {
        return $"Удаление операции: {_operationId}";
    }

    public void Undo()
    {
        if (_operationExists && _deletedOperation != null)
        {
            _operationFacade.RestoreOperation(_deletedOperation);
            Console.WriteLine($"✅ Операция успешно восстановлена с исходным ID: {_deletedOperation.Id}");
        }
    }

    public void Redo()
    {
        if (_operationExists && !string.IsNullOrEmpty(_operationId))
        {
            _operationFacade.DeleteOperation(_operationId);
            Console.WriteLine($"✅ Операция снова удалена!");
        }
    }
}
