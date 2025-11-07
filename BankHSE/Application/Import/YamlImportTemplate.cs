using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using BankHSE.Application.Services;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Import;

/// <summary>
/// Шаблон импорта данных из формата YAML (паттерн Шаблонный метод).
/// </summary>
public class YamlImportTemplate : BaseImportTemplate
{
    public YamlImportTemplate(IFileService fileService) : base(fileService)
    {
    }
    protected override ImportData ParseData(string content)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        var yamlData = deserializer.Deserialize<YamlImportData>(content);
        if (yamlData == null)
        {
            throw new InvalidDataException("Неверный формат YAML");
        }

        var data = new ImportData();

        if (yamlData.Accounts != null)
        {
            foreach (var acc in yamlData.Accounts)
            {
                var initialBalance = acc.InitialBalance != 0 ? acc.InitialBalance : acc.Balance;
                var account = new BankAccount(acc.Id, acc.Name, initialBalance);
                data.Accounts.Add(account);
            }
        }

        if (yamlData.Categories != null)
        {
            foreach (var cat in yamlData.Categories)
            {
                data.Categories.Add(new Category(cat.Id, cat.Type, cat.Name));
            }
        }

        if (yamlData.Operations != null)
        {
            foreach (var op in yamlData.Operations)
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

    private class YamlImportData
    {
        public List<YamlAccount>? Accounts { get; set; }
        public List<YamlCategory>? Categories { get; set; }
        public List<YamlOperation>? Operations { get; set; }
    }

    private class YamlAccount
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public decimal InitialBalance { get; set; }
    }

    private class YamlCategory
    {
        public string Id { get; set; } = string.Empty;
        public OperationType Type { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    private class YamlOperation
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
