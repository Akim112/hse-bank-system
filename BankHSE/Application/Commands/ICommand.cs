namespace BankHSE.Application.Commands;

/// <summary>
/// Интерфейс команды (паттерн Команда). Инкапсулирует запрос как объект.
/// </summary>
public interface ICommand
{
    /// <summary>
    /// Выполняет команду.
    /// </summary>
    void Execute();

    /// <summary>
    /// Возвращает описание команды.
    /// </summary>
    /// <returns>Описание команды</returns>
    string GetDescription();
}
