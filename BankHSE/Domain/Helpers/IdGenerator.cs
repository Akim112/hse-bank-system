namespace BankHSE.Domain.Helpers;

/// <summary>
/// Генератор уникальных числовых идентификаторов для доменных сущностей.
/// </summary>
public static class IdGenerator
{
    private static readonly Random _random = new();
    private static int _counter = 1000;

    /// <summary>
    /// Генерирует уникальный идентификатор для банковского счета (5 цифр).
    /// </summary>
    /// <returns>Уникальный идентификатор счета</returns>
    public static string GenerateAccountId()
    {
        return GenerateNumericId(5);
    }

    /// <summary>
    /// Генерирует уникальный идентификатор для категории (4 цифры).
    /// </summary>
    /// <returns>Уникальный идентификатор категории</returns>
    public static string GenerateCategoryId()
    {
        return GenerateNumericId(4);
    }

    /// <summary>
    /// Генерирует уникальный идентификатор для финансовой операции (5 цифр).
    /// </summary>
    /// <returns>Уникальный идентификатор операции</returns>
    public static string GenerateOperationId()
    {
        return GenerateNumericId(5);
    }

    private static string GenerateNumericId(int length)
    {
        // Используем счетчик для уникальности + случайные цифры
        var counterPart = Interlocked.Increment(ref _counter);
        var randomPart = _random.Next(100, 999);
        
        // Комбинируем: часть счетчика + случайная часть
        var fullNumber = counterPart * 1000 + randomPart;
        var idString = fullNumber.ToString();
        
        // Если ID слишком длинный, берем последние N символов
        if (idString.Length > length)
        {
            idString = idString.Substring(idString.Length - length);
        }
        
        // Если ID слишком короткий, дополняем нулями
        return idString.PadLeft(length, '0');
    }
}
