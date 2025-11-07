using BankHSE.Application.Balance;
using BankHSE.Application.Facades;

namespace BankHSE.Application.Import;

/// <summary>
/// Интерфейс шаблона импорта данных (паттерн Шаблонный метод).
/// </summary>
public interface IImportTemplate
{
    /// <summary>
    /// Импортирует данные из файла.
    /// </summary>
    /// <param name="filePath">Путь к файлу</param>
    /// <param name="accountFacade">Фасад для работы со счетами</param>
    /// <param name="categoryFacade">Фасад для работы с категориями</param>
    /// <param name="operationFacade">Фасад для работы с операциями</param>
    /// <param name="balanceRecalculator">Сервис для пересчета балансов</param>
    void Import(string filePath, BankAccountFacade accountFacade, CategoryFacade categoryFacade, OperationFacade operationFacade, IBalanceRecalculator balanceRecalculator);
}
