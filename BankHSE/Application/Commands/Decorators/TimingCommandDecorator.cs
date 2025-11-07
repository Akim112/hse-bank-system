namespace BankHSE.Application.Commands.Decorators;

/// <summary>
/// Декоратор для измерения времени выполнения команды (паттерн Декоратор).
/// </summary>
public class TimingCommandDecorator : ICommand
{
    private readonly ICommand _command;
    private TimeSpan? _executionTime;

    public TimingCommandDecorator(ICommand command)
    {
        _command = command;
    }

    public void Execute()
    {
        var startTime = DateTime.UtcNow;
        _command.Execute();
        var endTime = DateTime.UtcNow;
        _executionTime = endTime - startTime;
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
