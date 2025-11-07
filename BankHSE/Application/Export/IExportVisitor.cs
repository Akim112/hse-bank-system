namespace BankHSE.Application.Export;

/// <summary>
/// Интерфейс посетителя для экспорта данных (паттерн Посетитель).
/// </summary>
public interface IExportVisitor
{
    /// <summary>
    /// Обрабатывает данные для экспорта.
    /// </summary>
    /// <param name="data">Данные для экспорта</param>
    void Visit(ExportData data);

    /// <summary>
    /// Возвращает результат экспорта в виде строки.
    /// </summary>
    /// <returns>Результат экспорта</returns>
    string GetExportResult();
}
