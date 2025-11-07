using System.Text;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Export;

/// <summary>
/// Посетитель для экспорта данных в формат CSV (паттерн Посетитель).
/// </summary>
public class CsvExportVisitor : IExportVisitor
{
    private readonly StringBuilder _result = new();

    public void Visit(ExportData data)
    {
        _result.Clear();

        // Экспорт счетов
        _result.AppendLine("Accounts");
        _result.AppendLine("Id,Name,Balance");
        foreach (var account in data.Accounts)
        {
            _result.AppendLine($"{account.Id},{account.Name},{account.Balance}");
        }

        _result.AppendLine();

        // Экспорт категорий
        _result.AppendLine("Categories");
        _result.AppendLine("Id,Type,Name");
        foreach (var category in data.Categories)
        {
            _result.AppendLine($"{category.Id},{category.Type},{category.Name}");
        }

        _result.AppendLine();

        // Экспорт операций
        _result.AppendLine("Operations");
        _result.AppendLine("Id,Type,BankAccountId,Amount,Date,CategoryId,Description");
        foreach (var operation in data.Operations)
        {
            var description = operation.Description?.Replace(",", ";") ?? string.Empty;
            _result.AppendLine($"{operation.Id},{operation.Type},{operation.BankAccountId},{operation.Amount},{operation.Date:yyyy-MM-dd},{operation.CategoryId},{description}");
        }
    }

    public string GetExportResult() => _result.ToString();
}
