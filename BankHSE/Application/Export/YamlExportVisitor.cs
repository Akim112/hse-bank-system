using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using BankHSE.Domain.Entities;

namespace BankHSE.Application.Export;

/// <summary>
/// Посетитель для экспорта данных в формат YAML (паттерн Посетитель).
/// </summary>
public class YamlExportVisitor : IExportVisitor
{
    private string _result = string.Empty;

    public void Visit(ExportData data)
    {
        var exportObject = new
        {
            Accounts = data.Accounts,
            Categories = data.Categories,
            Operations = data.Operations
        };

        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        _result = serializer.Serialize(exportObject);
    }

    public string GetExportResult() => _result;
}
