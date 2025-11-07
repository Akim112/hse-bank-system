using System.Text.Json;
using System.Text.Json.Serialization;

namespace BankHSE.Application.Export;

/// <summary>
/// Посетитель для экспорта данных в формат JSON (паттерн Посетитель).
/// </summary>
public class JsonExportVisitor : IExportVisitor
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

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() },
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        _result = JsonSerializer.Serialize(exportObject, options);
    }

    public string GetExportResult() => _result;
}
