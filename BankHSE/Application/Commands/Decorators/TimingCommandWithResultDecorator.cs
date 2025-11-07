namespace BankHSE.Application.Commands.Decorators;

/// <summary>
/// Декоратор для измерения времени выполнения команды с возвращаемым значением (паттерн Декоратор).
/// </summary>
/// <typeparam name="TResult">Тип возвращаемого значения команды</typeparam>
public class TimingCommandWithResultDecorator<TResult> : ICommandWithResult<TResult>
{
    private readonly ICommandWithResult<TResult> _command;
    private TimeSpan? _executionTime;

    public TimingCommandWithResultDecorator(ICommandWithResult<TResult> command)
    {
        _command = command;
    }

    public TResult Execute()
    {
        var startTime = DateTime.UtcNow;
        var result = _command.Execute();
        var endTime = DateTime.UtcNow;
        _executionTime = endTime - startTime;
        return result;
    }

    public string GetDescription()
    {
        return _command.GetDescription();
    }

    /// <summary>
    /// Возвращает время выполнения команды.
    /// </summary>
    /// <returns>Время выполнения или null, если команда еще не была выполнена</returns>
    public TimeSpan? GetExecutionTime() => _executionTime;

    /// <summary>
    /// Возвращает информацию о выполнении команды с временем выполнения.
    /// </summary>
    /// <returns>Строка с описанием и временем выполнения команды</returns>
    public string GetExecutionInfo()
    {
        if (_executionTime.HasValue)
        {
            return $"{GetDescription()} - Выполнено за {_executionTime.Value.TotalMilliseconds:F2} мс";
        }
        return GetDescription();
    }
}
