namespace BankHSE.Application.UI;

/// <summary>
/// Класс для отображения пользовательского интерфейса (меню, заголовки).
/// </summary>
public class MenuUI
{
    /// <summary>
    /// Отображает заголовок приложения.
    /// </summary>
    public void ShowHeader()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║        🏦 ВШЭ-Банк: Модуль учета финансов 🏦           ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.WriteLine();
    }

    /// <summary>
    /// Отображает главное меню приложения со всеми доступными командами.
    /// </summary>
    public void ShowMenu()
    {
        Console.WriteLine("📋 Главное меню:");
        Console.WriteLine(new string('═', 55));
        Console.WriteLine("  💰 Управление счетами:");
        Console.WriteLine("    1. Создать счет");
        Console.WriteLine("    2. Редактировать счет");
        Console.WriteLine("    3. Удалить счет");
        Console.WriteLine("    4. Просмотреть все счета");
        Console.WriteLine();
        Console.WriteLine("  📂 Управление категориями:");
        Console.WriteLine("    5. Создать категорию");
        Console.WriteLine("    6. Редактировать категорию");
        Console.WriteLine("    7. Удалить категорию");
        Console.WriteLine("    8. Просмотреть все категории");
        Console.WriteLine();
        Console.WriteLine("  💳 Управление операциями:");
        Console.WriteLine("    9. Создать операцию");
        Console.WriteLine("   10. Удалить операцию");
        Console.WriteLine("   11. Просмотреть все операции");
        Console.WriteLine("   12. Просмотреть операции по счету");
        Console.WriteLine();
        Console.WriteLine("  📊 Аналитика и данные:");
        Console.WriteLine("   13. Показать аналитику");
        Console.WriteLine("   14. Пересчитать баланс счета");
        Console.WriteLine("   15. Экспортировать данные");
        Console.WriteLine("   16. Импортировать данные");
        Console.WriteLine();
        Console.WriteLine("  🔄 История команд:");
        Console.WriteLine("   17. Отменить последнюю команду (Undo)");
        Console.WriteLine("   18. Повторить команду (Redo)");
        Console.WriteLine();
        Console.WriteLine(new string('═', 55));
        Console.WriteLine("   0. Выйти из программы");
    }

    /// <summary>
    /// Ожидает нажатия пользователем любой клавиши для продолжения.
    /// </summary>
    public void WaitForUser()
    {
        Console.WriteLine("\n⏸  Нажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }

    /// <summary>
    /// Очищает консоль.
    /// </summary>
    public void ClearScreen()
    {
        Console.Clear();
    }
}

