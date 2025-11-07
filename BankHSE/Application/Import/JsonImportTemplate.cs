using System.Text.Json;
using System.Text.Json.Serialization;
using BankHSE.Application.Services;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Import;

/// <summary>
/// Шаблон импорта данных из формата JSON (паттерн Шаблонный метод).
/// </summary>
public class JsonImportTemplate : BaseImportTemplate
{
    public JsonImportTemplate(IFileService fileService) : base(fileService)
    {
    }
    protected override ImportData ParseData(string content)
    {
        var options = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() }
        };

        var jsonData = JsonSerializer.Deserialize<JsonImportData>(content, options);
        if (jsonData == null)
        {
            throw new InvalidDataException("Неверный формат JSON");
        }

        var data = new ImportData();

        if (jsonData.Accounts != null)
        {
            foreach (var acc in jsonData.Accounts)
            {
                var initialBalance = acc.InitialBalance != 0 ? acc.InitialBalance : acc.Balance;
                var account = new BankAccount(acc.Id, acc.Name, initialBalance);
                data.Accounts.Add(account);
            }
        }

        if (jsonData.Categories != null)
        {
            foreach (var cat in jsonData.Categories)
            {
                data.Categories.Add(new Category(cat.Id, cat.Type, cat.Name));
            }
        }

        if (jsonData.Operations != null)
        {
            foreach (var op in jsonData.Operations)
            {
                data.Operations.Add(new Operation(
                    op.Id,
                    op.Type,
                    op.BankAccountId,
                    op.Amount,
                    op.Date,
                    op.CategoryId,
                    op.Description));
            }
        }

        return data;
    }

    private class JsonImportData
    {
        public List<JsonAccount>? Accounts { get; set; }
        public List<JsonCategory>? Categories { get; set; }
        public List<JsonOperation>? Operations { get; set; }
    }

    private class JsonAccount
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public decimal InitialBalance { get; set; }
    }

    private class JsonCategory
    {
        public string Id { get; set; } = string.Empty;
        public OperationType Type { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    private class JsonOperation
    {
        public string Id { get; set; } = string.Empty;
        public OperationType Type { get; set; }
        public string BankAccountId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string CategoryId { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
