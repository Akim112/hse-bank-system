using BankHSE.Domain.Entities;

namespace BankHSE.Application.Export;

/// <summary>
/// Класс данных для экспорта. Реализует паттерн Посетитель через метод Accept.
/// </summary>
public class ExportData
{
    public IEnumerable<BankAccount> Accounts { get; set; } = new List<BankAccount>();
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    public IEnumerable<Operation> Operations { get; set; } = new List<Operation>();

    /// <summary>
    /// Принимает посетителя для экспорта данных в различных форматах.
    /// </summary>
    /// <param name="visitor">Посетитель для экспорта данных</param>
    public void Accept(IExportVisitor visitor)
    {
        visitor.Visit(this);
    }
}
