using BankHSE.Application.Services;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Import;

/// <summary>
/// Шаблон импорта данных из формата CSV (паттерн Шаблонный метод).
/// </summary>
public class CsvImportTemplate : BaseImportTemplate
{
    public CsvImportTemplate(IFileService fileService) : base(fileService)
    {
    }
    protected override ImportData ParseData(string content)
    {
        var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var data = new ImportData();
        
        var currentSection = "";
        int i = 0;

        while (i < lines.Length)
        {
            var line = lines[i].Trim();
            
            if (string.IsNullOrEmpty(line))
            {
                i++;
                continue;
            }

            if (line == "Accounts" || line == "Categories" || line == "Operations")
            {
                currentSection = line;
                i++; // Пропускаем заголовок
                i++; // Пропускаем строку заголовков
                continue;
            }

            switch (currentSection)
            {
                case "Accounts":
                    ParseAccount(line, data);
                    break;
                case "Categories":
                    ParseCategory(line, data);
                    break;
                case "Operations":
                    ParseOperation(line, data);
                    break;
            }

            i++;
        }

        return data;
    }

    private void ParseAccount(string line, ImportData data)
    {
        var parts = line.Split(',');
        if (parts.Length >= 3)
        {
            var id = parts[0].Trim();
            if (!string.IsNullOrEmpty(id) && decimal.TryParse(parts[2], out var balance))
            {
                data.Accounts.Add(new BankAccount(id, parts[1], balance));
            }
        }
    }

    private void ParseCategory(string line, ImportData data)
    {
        var parts = line.Split(',');
        if (parts.Length >= 3)
        {
            var id = parts[0].Trim();
            if (!string.IsNullOrEmpty(id) && Enum.TryParse<OperationType>(parts[1], out var type))
            {
                data.Categories.Add(new Category(id, type, parts[2]));
            }
        }
    }

    private void ParseOperation(string line, ImportData data)
    {
        var parts = line.Split(',');
        if (parts.Length >= 7)
        {
            var id = parts[0].Trim();
            var accountId = parts[2].Trim();
            var categoryId = parts[5].Trim();
            
            if (!string.IsNullOrEmpty(id) &&
                Enum.TryParse<OperationType>(parts[1], out var type) &&
                !string.IsNullOrEmpty(accountId) &&
                decimal.TryParse(parts[3], out var amount) &&
                DateTime.TryParse(parts[4], out var date) &&
                !string.IsNullOrEmpty(categoryId))
            {
                var description = parts.Length > 6 ? parts[6].Replace(";", ",") : null;
                data.Operations.Add(new Operation(id, type, accountId, amount, date, categoryId, description));
            }
        }
    }
}
