using BankHSE.Application.Analytics;
using BankHSE.Application.Balance;
using BankHSE.Application.Commands.Decorators;
using BankHSE.Application.Export;
using BankHSE.Application.Facades;
using BankHSE.Application.Helpers;
using BankHSE.Application.Import;
using BankHSE.Application.Services;
using BankHSE.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace BankHSE.Application.Commands;

/// <summary>
/// Обрабатывает команды пользователя и управляет историей выполнения команд (Undo/Redo).
/// </summary>
public class CommandProcessor
{
    private readonly BankAccountFacade _accountFacade;
    private readonly CategoryFacade _categoryFacade;
    private readonly OperationFacade _operationFacade;
    private readonly AnalyticsFacade _analyticsFacade;
    private readonly IBalanceRecalculator _balanceRecalculator;
    private readonly IServiceProvider _serviceProvider;
    private readonly IFileService _fileService;
    private readonly bool _enableTiming;

    private readonly Stack<IUndoableCommand> _undoStack = new();
    private readonly Stack<IUndoableCommand> _redoStack = new();

    public CommandProcessor(
        BankAccountFacade accountFacade,
        CategoryFacade categoryFacade,
        OperationFacade operationFacade,
        AnalyticsFacade analyticsFacade,
        IBalanceRecalculator balanceRecalculator,
        IServiceProvider serviceProvider,
        IFileService fileService,
        bool enableTiming = true)
    {
        _accountFacade = accountFacade;
        _categoryFacade = categoryFacade;
        _operationFacade = operationFacade;
        _analyticsFacade = analyticsFacade;
        _balanceRecalculator = balanceRecalculator;
        _serviceProvider = serviceProvider;
        _fileService = fileService;
        _enableTiming = enableTiming;
    }

    /// <summary>
    /// Обрабатывает команду по номеру из меню.
    /// </summary>
    /// <param name="commandNumber">Номер команды из меню</param>
    public void Process(string commandNumber)
    {
        try
        {
            IUndoableCommand? command = null;
            
            switch (commandNumber)
            {
                case "1":
                    command = new CreateAccountCommand(_accountFacade);
                    break;
                case "2":
                    command = new UpdateAccountCommand(_accountFacade);
                    break;
                case "3":
                    command = new DeleteAccountCommand(_accountFacade);
                    break;
                case "4":
                    ShowAllAccounts();
                    break;
                case "5":
                    command = new CreateCategoryCommand(_categoryFacade);
                    break;
                case "6":
                    command = new UpdateCategoryCommand(_categoryFacade);
                    break;
                case "7":
                    command = new DeleteCategoryCommand(_categoryFacade);
                    break;
                case "8":
                    ShowAllCategories();
                    break;
                case "9":
                    command = new CreateOperationCommand(_operationFacade, _accountFacade, _categoryFacade);
                    break;
                case "10":
                    command = new DeleteOperationCommand(_operationFacade, _accountFacade);
                    break;
                case "11":
                    ShowAllOperations();
                    break;
                case "12":
                    ShowOperationsByAccount();
                    break;
                case "13":
                    ShowAnalytics();
                    break;
                case "14":
                    RecalculateBalance();
                    break;
                case "15":
                    ExportData();
                    break;
                case "16":
                    ImportData();
                    break;
                case "17":
                    Undo();
                    break;
                case "18":
                    Redo();
                    break;
                default:
                    Console.WriteLine("❌ Неизвестная команда!");
                    break;
            }

            if (command != null)
            {
                try
                {
                    ICommand commandToExecute = _enableTiming 
                        ? new TimingCommandDecorator(command) 
                        : command;
                    
                    commandToExecute.Execute();
                    
                    if (_enableTiming && commandToExecute is TimingCommandDecorator timingDecorator)
                    {
                        var executionTime = timingDecorator.GetExecutionTime();
                        if (executionTime.HasValue)
                        {
                            Console.WriteLine($"\n⏱️  Время выполнения: {executionTime.Value.TotalMilliseconds:F2} мс");
                        }
                    }
                    
                    _undoStack.Push(command);
                    _redoStack.Clear();
                }
                catch (OperationCanceledException)
                {
                    // Команда отменена пользователем, не добавляем в стек
                }
            }
        }
        catch (OperationCanceledException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
        }
    }

    private void ShowAllAccounts()
    {
        var accounts = _accountFacade.GetAllAccounts().ToList();
        if (accounts.Count == 0)
        {
            Console.WriteLine("📭 Счета отсутствуют.");
            return;
        }

        Console.WriteLine("\n📋 Список счетов:");
        Console.WriteLine(new string('-', 60));
        foreach (var account in accounts)
        {
            Console.WriteLine($"ID: {account.Id}");
            Console.WriteLine($"Название: {account.Name}");
            Console.WriteLine($"Баланс: {account.Balance:C}");
            Console.WriteLine(new string('-', 60));
        }
    }

    private void ShowAllCategories()
    {
        var categories = _categoryFacade.GetAllCategories().ToList();
        if (categories.Count == 0)
        {
            Console.WriteLine("📭 Категории отсутствуют.");
            return;
        }

        Console.WriteLine("\n📋 Список категорий:");
        Console.WriteLine(new string('-', 60));
        foreach (var category in categories)
        {
            Console.WriteLine($"ID: {category.Id}");
            Console.WriteLine($"Название: {category.Name}");
            Console.WriteLine($"Тип: {category.Type}");
            Console.WriteLine(new string('-', 60));
        }
    }

    private void ShowAllOperations()
    {
        var operations = _operationFacade.GetAllOperations().ToList();
        if (operations.Count == 0)
        {
            Console.WriteLine("📭 Операции отсутствуют.");
            return;
        }

        Console.WriteLine("\n📋 Список операций:");
        Console.WriteLine(new string('-', 80));
        foreach (var operation in operations)
        {
            Console.WriteLine($"ID: {operation.Id}");
            Console.WriteLine($"Тип: {operation.Type}");
            Console.WriteLine($"Сумма: {operation.Amount:C}");
            Console.WriteLine($"Дата: {operation.Date:yyyy-MM-dd}");
            Console.WriteLine($"Счет ID: {operation.BankAccountId}");
            Console.WriteLine($"Категория ID: {operation.CategoryId}");
            if (!string.IsNullOrEmpty(operation.Description))
            {
                Console.WriteLine($"Описание: {operation.Description}");
            }
            Console.WriteLine(new string('-', 80));
        }
    }

    private void ShowOperationsByAccount()
    {
        var accounts = _accountFacade.GetAllAccounts().ToList();
        if (accounts.Count == 0)
        {
            Console.WriteLine("📭 Счета отсутствуют.");
            return;
        }

        Console.WriteLine("\n📋 Доступные счета:");
        foreach (var account in accounts)
        {
            Console.WriteLine($"  {account.Id} - {account.Name}");
        }

        try
        {
            string accountId = string.Empty;
            BankAccount? account = null;
            while (account == null)
            {
                accountId = InputHelper.ReadId("\nВведите ID счета (или 'отмена'): ");
                account = _accountFacade.GetAccount(accountId);
                
                if (account == null)
                {
                    Console.WriteLine("❌ Счет не найден. Пожалуйста, введите корректный ID счета.");
                }
            }
            
            var operations = _operationFacade.GetOperationsByAccount(accountId).ToList();
            
            if (operations.Count == 0)
            {
                Console.WriteLine("📭 Операции для данного счета отсутствуют.");
                return;
            }

            Console.WriteLine($"\n📋 Операции счета {accountId} ({account.Name}):");
            Console.WriteLine(new string('-', 80));
            foreach (var operation in operations)
            {
                Console.WriteLine($"ID: {operation.Id}");
                Console.WriteLine($"Тип: {operation.Type}");
                Console.WriteLine($"Сумма: {operation.Amount:C}");
                Console.WriteLine($"Дата: {operation.Date:yyyy-MM-dd}");
                if (!string.IsNullOrEmpty(operation.Description))
                {
                    Console.WriteLine($"Описание: {operation.Description}");
                }
                Console.WriteLine(new string('-', 80));
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда отменена.");
        }
    }

    private void ShowAnalytics()
    {
        Console.WriteLine("\n📊 АНАЛИТИКА");
        Console.WriteLine(new string('═', 60));
        Console.WriteLine();
        Console.WriteLine("Выберите период для анализа:");
        Console.WriteLine("  1. 📅 За все время");
        Console.WriteLine("  2. 📆 За указанный период");
        Console.WriteLine("  0. ❌ Отмена");
        Console.WriteLine();

        try
        {
            var periodChoice = InputHelper.ReadInt("Ваш выбор: ", x => x >= 0 && x <= 2, "❌ Введите число от 0 до 2.");
            
            if (periodChoice == 0)
            {
                Console.WriteLine("❌ Аналитика отменена.");
                return;
            }

            DateTime? startDate = null;
            DateTime? endDate = null;
            string periodDescription;
            decimal difference;
            Dictionary<string, decimal> incomes;
            Dictionary<string, decimal> expenses;

            if (periodChoice == 1)
            {
                // За все время
                var dateRange = _analyticsFacade.GetDateRange();
                if (!dateRange.earliestDate.HasValue || !dateRange.latestDate.HasValue)
                {
                    Console.WriteLine("\n❌ Нет операций для анализа.");
                    return;
                }
                startDate = dateRange.earliestDate.Value;
                endDate = dateRange.latestDate.Value;
                periodDescription = "ЗА ВСЕ ВРЕМЯ";
                
                difference = _analyticsFacade.CalculateIncomeExpenseDifferenceAll();
                incomes = _analyticsFacade.GroupIncomesByCategoriesAll();
                expenses = _analyticsFacade.GroupExpensesByCategoriesAll();
            }
            else
            {
                // За указанный период
                startDate = InputHelper.ReadDate("\nВведите начальную дату (ГГГГ-ММ-ДД, или 'отмена'): ");
                endDate = InputHelper.ReadDate("Введите конечную дату (ГГГГ-ММ-ДД, или 'отмена'): ");

                if (endDate < startDate)
                {
                    Console.WriteLine("\n❌ Конечная дата не может быть раньше начальной.");
                    return;
                }

                periodDescription = $"{startDate.Value:yyyy-MM-dd} - {endDate.Value:yyyy-MM-dd}";
                
                difference = _analyticsFacade.CalculateIncomeExpenseDifference(startDate.Value, endDate.Value);
                incomes = _analyticsFacade.GroupIncomesByCategories(startDate.Value, endDate.Value);
                expenses = _analyticsFacade.GroupExpensesByCategories(startDate.Value, endDate.Value);
            }

            Console.Clear();
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine($"📊 АНАЛИТИКА ЗА ПЕРИОД: {periodDescription}");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine();

            var totalIncome = incomes.Values.Sum();
            var totalExpense = expenses.Values.Sum();
            var isPositive = difference >= 0;
            
            // Подсчет операций для выбранного периода
            var allOperations = periodChoice == 1 
                ? _operationFacade.GetAllOperations().ToList()
                : _operationFacade.GetOperationsByDateRange(startDate!.Value, endDate!.Value).ToList();
            
            var incomeCount = allOperations.Count(o => o.Type == OperationType.Income);
            var expenseCount = allOperations.Count(o => o.Type == OperationType.Expense);

            // Общая статистика
            Console.WriteLine("📈 ОБЩАЯ СТАТИСТИКА");
            Console.WriteLine(new string('─', 60));
            Console.WriteLine($"  Общая сумма доходов:     {totalIncome,20:C}");
            Console.WriteLine($"  Общая сумма расходов:   {totalExpense,20:C}");
            Console.WriteLine(new string('─', 60));
            Console.WriteLine($"  {(!isPositive ? "⚠️  " : "✅ ")}Разница (доходы - расходы): {difference,20:C}");
            Console.WriteLine();
            Console.WriteLine($"📊 Количество операций:");
            Console.WriteLine($"  Доходы: {incomeCount} | Расходы: {expenseCount} | Всего: {incomeCount + expenseCount}");
            Console.WriteLine();

            // Доходы по категориям
            if (incomes.Count > 0)
            {
                Console.WriteLine("💰 ДОХОДЫ ПО КАТЕГОРИЯМ");
                Console.WriteLine(new string('─', 60));
                var sortedIncomes = incomes.OrderByDescending(i => i.Value).ToList();
                foreach (var income in sortedIncomes)
                {
                    var percentage = totalIncome > 0 ? (income.Value / totalIncome * 100) : 0;
                    var barLength = (int)(percentage / 2);
                    var bar = new string('█', barLength);
                    Console.WriteLine($"  {income.Key,-30} {income.Value,15:C} ({percentage,5:F1}%)");
                    if (barLength > 0)
                    {
                        Console.WriteLine($"  {bar}");
                    }
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("💰 ДОХОДЫ ПО КАТЕГОРИЯМ");
                Console.WriteLine(new string('─', 60));
                Console.WriteLine("  (Нет доходов за выбранный период)");
                Console.WriteLine();
            }

            // Расходы по категориям
            if (expenses.Count > 0)
            {
                Console.WriteLine("💸 РАСХОДЫ ПО КАТЕГОРИЯМ");
                Console.WriteLine(new string('─', 60));
                var sortedExpenses = expenses.OrderByDescending(e => e.Value).ToList();
                foreach (var expense in sortedExpenses)
                {
                    var percentage = totalExpense > 0 ? (expense.Value / totalExpense * 100) : 0;
                    var barLength = (int)(percentage / 2);
                    var bar = new string('█', barLength);
                    Console.WriteLine($"  {expense.Key,-30} {expense.Value,15:C} ({percentage,5:F1}%)");
                    if (barLength > 0)
                    {
                        Console.WriteLine($"  {bar}");
                    }
                }
            }
            else
            {
                Console.WriteLine("💸 РАСХОДЫ ПО КАТЕГОРИЯМ");
                Console.WriteLine(new string('─', 60));
                Console.WriteLine("  (Нет расходов за выбранный период)");
            }

            if (periodChoice == 1 && startDate.HasValue && endDate.HasValue)
            {
                Console.WriteLine();
                Console.WriteLine("📅 Период данных:");
                Console.WriteLine($"  Первая операция: {startDate.Value:yyyy-MM-dd}");
                Console.WriteLine($"  Последняя операция: {endDate.Value:yyyy-MM-dd}");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\n❌ Команда отменена.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Ошибка при расчете аналитики: {ex.Message}");
        }
    }

    private void RecalculateBalance()
    {
        var accounts = _accountFacade.GetAllAccounts().ToList();
        if (accounts.Count == 0)
        {
            Console.WriteLine("📭 Счета отсутствуют.");
            return;
        }

        Console.WriteLine("\n📋 Доступные счета:");
        foreach (var account in accounts)
        {
            var operationsCount = _operationFacade.GetOperationsByAccount(account.Id).Count();
            Console.WriteLine($"  {account.Id} - {account.Name} (баланс: {account.Balance:C}, операций: {operationsCount})");
        }

        try
        {
            string accountId = string.Empty;
            BankAccount? account = null;
            while (account == null)
            {
                accountId = InputHelper.ReadId("\nВведите ID счета для пересчета (или 'отмена'): ");
                account = _accountFacade.GetAccount(accountId);
                
                if (account == null)
                {
                    Console.WriteLine("❌ Счет не найден. Пожалуйста, введите корректный ID счета.");
                }
            }

            var oldBalance = account.Balance;
            var operations = _operationFacade.GetOperationsByAccount(accountId).ToList();
            
            Console.WriteLine($"\n📊 Информация о счете:");
            Console.WriteLine($"   Начальный баланс: {account.InitialBalance:C}");
            Console.WriteLine($"   Текущий баланс: {oldBalance:C}");
            Console.WriteLine($"   Количество операций: {operations.Count}");
            
            if (operations.Count > 0)
            {
                var totalIncome = operations.Where(o => o.Type == OperationType.Income).Sum(o => o.Amount);
                var totalExpense = operations.Where(o => o.Type == OperationType.Expense).Sum(o => o.Amount);
                Console.WriteLine($"   Сумма доходов: {totalIncome:C}");
                Console.WriteLine($"   Сумма расходов: {totalExpense:C}");
            }
            
            Console.WriteLine($"\n🔄 Пересчет баланса...");
            _balanceRecalculator.RecalculateBalance(account);
            account = _accountFacade.GetAccount(accountId);
            var newBalance = account!.Balance;
            
            Console.WriteLine($"\n✅ Результат пересчета:");
            Console.WriteLine($"   Баланс до пересчета: {oldBalance:C}");
            Console.WriteLine($"   Баланс после пересчета: {newBalance:C}");
            
            if (oldBalance != newBalance)
            {
                var difference = newBalance - oldBalance;
                Console.WriteLine($"   ⚠️  Разница: {difference:C} (баланс был исправлен)");
            }
            else
            {
                Console.WriteLine($"   ✓ Баланс был корректным, изменений не требуется");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда отменена.");
        }
    }

    private void ExportData()
    {
        var exportData = new ExportData
        {
            Accounts = _accountFacade.GetAllAccounts(),
            Categories = _categoryFacade.GetAllCategories(),
            Operations = _operationFacade.GetAllOperations()
        };

        Console.WriteLine("\n📤 Экспорт данных");
        Console.WriteLine("Выберите формат:");
        Console.WriteLine("1. JSON");
        Console.WriteLine("2. YAML");
        Console.WriteLine("3. CSV");
        Console.WriteLine("0. Отмена");

        try
        {
            var choice = InputHelper.ReadInt("\nВаш выбор: ", x => x >= 0 && x <= 3, "❌ Введите число от 0 до 3.");
            
            if (choice == 0)
            {
                Console.WriteLine("❌ Экспорт отменен.");
                return;
            }

            string extension = choice switch
            {
                1 => "json",
                2 => "yaml",
                3 => "csv",
                _ => "txt"
            };

            Console.WriteLine($"\nВведите имя файла (без расширения, или Enter для 'export'):");
            var fileNameBase = InputHelper.ReadSimpleString("Имя файла: ").Trim();
            
            if (string.IsNullOrWhiteSpace(fileNameBase))
            {
                fileNameBase = "export";
            }

            var fileName = fileNameBase;
            if (!fileNameBase.EndsWith($".{extension}", StringComparison.OrdinalIgnoreCase))
            {
                fileName = $"{fileNameBase}.{extension}";
            }

            IExportVisitor visitor = choice switch
            {
                1 => _serviceProvider.GetRequiredService<JsonExportVisitor>(),
                2 => _serviceProvider.GetRequiredService<YamlExportVisitor>(),
                3 => _serviceProvider.GetRequiredService<CsvExportVisitor>(),
                _ => throw new ArgumentException("Неверный выбор")
            };

            exportData.Accept(visitor);
            var result = visitor.GetExportResult();

            // Получаем полный путь к файлу
            var fullPath = _fileService.GetFullPath(fileName);
            _fileService.WriteAllText(fullPath, result);
            
            Console.WriteLine($"✅ Данные экспортированы в файл:");
            Console.WriteLine($"   Путь: {fullPath}");
            Console.WriteLine($"   Формат: {extension.ToUpper()}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда отменена.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка экспорта: {ex.Message}");
        }
    }

    private void ImportData()
    {
        Console.WriteLine("\n📥 Импорт данных");
        Console.WriteLine("⚠️  ВНИМАНИЕ: Импорт полностью заменит все существующие данные!");
        Console.WriteLine("Поддерживаемые форматы: JSON (.json), YAML (.yaml, .yml), CSV (.csv)");
        Console.WriteLine($"\n📂 Текущая директория: {_fileService.GetCurrentDirectory()}");
        Console.WriteLine("💡 Можно указать:");
        Console.WriteLine("   - Имя файла (будет искаться в текущей директории)");
        Console.WriteLine("   - Полный путь к файлу (например: /Users/name/Documents/data.json)");
        Console.WriteLine("   - Относительный путь (например: ../data.json или ./folder/data.json)");

        try
        {
            var fileName = InputHelper.ReadString("Введите имя файла или полный путь (или 'отмена'): ");

            // Проверяем, является ли путь абсолютным
            string fullPath;
            if (_fileService.IsPathRooted(fileName))
            {
                // Это абсолютный путь
                fullPath = fileName;
            }
            else
            {
                // Это относительный путь, ищем в текущей директории
                fullPath = _fileService.Combine(_fileService.GetCurrentDirectory(), fileName);
            }

            // Нормализуем путь (убираем ../, ./ и т.д.)
            fullPath = _fileService.GetFullPath(fullPath);

            if (!_fileService.FileExists(fullPath))
            {
                Console.WriteLine("❌ Файл не найден.");
                Console.WriteLine($"Искали по пути: {fullPath}");
                return;
            }

            Console.WriteLine($"📂 Полный путь к файлу: {fullPath}");

            // Определяем формат по расширению файла
            var extension = _fileService.GetExtension(fileName).ToLowerInvariant();
            IImportTemplate? importer = extension switch
            {
                ".json" => _serviceProvider.GetRequiredService<JsonImportTemplate>(),
                ".yaml" or ".yml" => _serviceProvider.GetRequiredService<YamlImportTemplate>(),
                ".csv" => _serviceProvider.GetRequiredService<CsvImportTemplate>(),
                _ => null
            };

            if (importer == null)
            {
                Console.WriteLine($"❌ Неподдерживаемый формат файла: {extension}");
                Console.WriteLine("Поддерживаемые расширения: .json, .yaml, .yml, .csv");
                return;
            }

            Console.WriteLine($"📂 Формат файла определен: {extension}");
            
            // Подтверждение замены данных
            Console.WriteLine("\n⚠️  Вы уверены, что хотите заменить все данные? (да/нет)");
            var confirmation = InputHelper.ReadSimpleString("Подтверждение: ").Trim().ToLower();
            
            if (confirmation != "да" && confirmation != "yes" && confirmation != "y" && confirmation != "д")
            {
                Console.WriteLine("❌ Импорт отменен.");
                return;
            }

            importer.Import(fullPath, _accountFacade, _categoryFacade, _operationFacade, _balanceRecalculator);
            Console.WriteLine($"\n✅ Импорт из {fileName} завершен успешно!");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Команда отменена.");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("❌ Файл не найден.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка импорта: {ex.Message}");
        }
    }

    private void Undo()
    {
        if (_undoStack.Count > 0)
        {
            var command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);
            Console.WriteLine("✅ Команда отменена!");
        }
        else
        {
            Console.WriteLine("❌ Нет команд для отмены!");
        }
    }

    private void Redo()
    {
        if (_redoStack.Count > 0)
        {
            var command = _redoStack.Pop();
            command.Redo();
            _undoStack.Push(command);
            Console.WriteLine("✅ Команда возвращена!");
        }
        else
        {
            Console.WriteLine("❌ Нет команд для повтора!");
        }
    }
}
