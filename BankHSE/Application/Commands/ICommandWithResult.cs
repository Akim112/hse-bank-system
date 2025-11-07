namespace BankHSE.Application.Commands;

/// <summary>
/// Интерфейс команды с возвращаемым значением (паттерн Команда).
/// </summary>
/// <typeparam name="TResult">Тип возвращаемого значения</typeparam>
public interface ICommandWithResult<TResult>
{
    /// <summary>
    /// Выполняет команду и возвращает результат.
    /// </summary>
    /// <returns>Результат выполнения команды</returns>
    TResult Execute();

    /// <summary>
    /// Возвращает описание команды.
    /// </summary>
    /// <returns>Описание команды</returns>
    string GetDescription();
}
