namespace BankHSE.Application.Commands;

/// <summary>
/// Интерфейс команды с поддержкой отмены и повтора (Undo/Redo).
/// </summary>
public interface IUndoableCommand : ICommand
{
    /// <summary>
    /// Отменяет выполнение команды.
    /// </summary>
    void Undo();

    /// <summary>
    /// Повторяет выполнение команды.
    /// </summary>
    void Redo();
}
