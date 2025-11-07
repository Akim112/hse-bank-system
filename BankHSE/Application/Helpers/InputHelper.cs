using BankHSE.Domain.Entities;

namespace BankHSE.Application.Helpers;

/// <summary>
/// Вспомогательный класс для ввода данных пользователем с валидацией.
/// </summary>
public static class InputHelper
{
    /// <summary>
    /// Читает целое число с консоли с валидацией.
    /// </summary>
    /// <param name="prompt">Приглашение для ввода</param>
    /// <param name="validation">Функция валидации (необязательно)</param>
    /// <param name="errorMessage">Сообщение об ошибке</param>
    /// <returns>Введенное целое число</returns>
    /// <exception cref="OperationCanceledException">Выбрасывается, если пользователь ввел "отмена"</exception>
    public static int ReadInt(string prompt, Func<int, bool>? validation = null, string errorMessage = "❌ Ошибка: Некорректный ввод.")
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("❌ Ошибка: Ввод не может быть пустым.");
                continue;
            }

            if (input.ToLower() == "отмена")
            {
                throw new OperationCanceledException("❌ Команда отменена пользователем.");
            }

            if (!int.TryParse(input, out int result))
            {
                Console.WriteLine(errorMessage);
                continue;
            }

            if (validation != null && !validation(result))
            {
                Console.WriteLine(errorMessage);
                continue;
            }

            return result;
        }
    }

    /// <summary>
    /// Читает десятичное число с консоли с валидацией.
    /// </summary>
    /// <param name="prompt">Приглашение для ввода</param>
    /// <param name="validation">Функция валидации (необязательно)</param>
    /// <param name="errorMessage">Сообщение об ошибке</param>
    /// <returns>Введенное десятичное число</returns>
    /// <exception cref="OperationCanceledException">Выбрасывается, если пользователь ввел "отмена"</exception>
    public static decimal ReadDecimal(string prompt, Func<decimal, bool>? validation = null, string errorMessage = "❌ Ошибка: Некорректный ввод.")
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("❌ Ошибка: Ввод не может быть пустым.");
                continue;
            }

            if (input.ToLower() == "отмена")
            {
                throw new OperationCanceledException("❌ Команда отменена пользователем.");
            }

            if (!decimal.TryParse(input, out decimal result))
            {
                Console.WriteLine(errorMessage);
                continue;
            }

            if (validation != null && !validation(result))
            {
                Console.WriteLine(errorMessage);
                continue;
            }

            return result;
        }
    }

    /// <summary>
    /// Читает строку с консоли с валидацией.
    /// </summary>
    /// <param name="prompt">Приглашение для ввода</param>
    /// <param name="validation">Функция валидации (необязательно)</param>
    /// <param name="errorMessage">Сообщение об ошибке</param>
    /// <returns>Введенная строка</returns>
    /// <exception cref="OperationCanceledException">Выбрасывается, если пользователь ввел "отмена"</exception>
    public static string ReadString(string prompt, Func<string, bool>? validation = null, string errorMessage = "❌ Ошибка: Некорректный ввод.")
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("❌ Ошибка: Ввод не может быть пустым.");
                continue;
            }

            if (input.ToLower() == "отмена")
            {
                throw new OperationCanceledException("❌ Команда отменена пользователем.");
            }

            if (validation != null && !validation(input))
            {
                Console.WriteLine(errorMessage);
                continue;
            }

            return input;
        }
    }

    /// <summary>
    /// Читает строку с консоли без валидации (может быть пустой).
    /// </summary>
    /// <param name="prompt">Приглашение для ввода</param>
    /// <returns>Введенная строка или пустая строка, если ввод был пустым</returns>
    public static string ReadSimpleString(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        return input ?? string.Empty;
    }

    /// <summary>
    /// Читает тип операции с консоли (доход или расход).
    /// </summary>
    /// <returns>Тип операции</returns>
    /// <exception cref="OperationCanceledException">Выбрасывается, если пользователь выбрал отмену</exception>
    public static OperationType ReadOperationType()
    {
        while (true)
        {
            Console.WriteLine("Выберите тип операции:");
            Console.WriteLine("1. Доход");
            Console.WriteLine("2. Расход");
            Console.WriteLine("0. Отмена");
            Console.Write("\nВаш выбор: ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("❌ Ошибка: Введите число (1, 2 или 0).");
                continue;
            }

            if (input.ToLower() == "отмена")
            {
                throw new OperationCanceledException("Команда отменена пользователем.");
            }

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("❌ Ошибка: Введите число (1, 2 или 0).");
                continue;
            }

            switch (choice)
            {
                case 0:
                    throw new OperationCanceledException("Команда отменена пользователем.");
                case 1:
                    return OperationType.Income;
                case 2:
                    return OperationType.Expense;
                default:
                    Console.WriteLine("❌ Ошибка: Введите 1, 2 или 0.");
                    break;
            }
        }
    }

    /// <summary>
    /// Читает дату с консоли.
    /// </summary>
    /// <param name="prompt">Приглашение для ввода</param>
    /// <returns>Введенная дата</returns>
    /// <exception cref="OperationCanceledException">Выбрасывается, если пользователь ввел "отмена"</exception>
    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("❌ Ошибка: Ввод не может быть пустым.");
                continue;
            }

            if (input.ToLower() == "отмена")
            {
                throw new OperationCanceledException("❌ Команда отменена пользователем.");
            }

            if (DateTime.TryParse(input, out DateTime result))
            {
                return result;
            }

            Console.WriteLine("❌ Ошибка: Неверный формат даты. Используйте формат: ГГГГ-ММ-ДД");
        }
    }

    /// <summary>
    /// Читает идентификатор с консоли (число из 4-6 цифр).
    /// </summary>
    /// <param name="prompt">Приглашение для ввода</param>
    /// <returns>Введенный идентификатор</returns>
    /// <exception cref="OperationCanceledException">Выбрасывается, если пользователь ввел "отмена"</exception>
    public static string ReadId(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("❌ Ошибка: Ввод не может быть пустым.");
                continue;
            }

            if (input.ToLower() == "отмена")
            {
                throw new OperationCanceledException("❌ Команда отменена пользователем.");
            }

            // ID должен быть строкой из цифр
            if (input.All(char.IsDigit) && input.Length >= 4 && input.Length <= 6)
            {
                return input;
            }

            Console.WriteLine("❌ Ошибка: ID должен быть числом из 4-6 цифр.");
        }
    }
}
