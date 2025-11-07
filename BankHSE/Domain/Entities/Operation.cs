namespace BankHSE.Domain.Entities;

/// <summary>
/// Представляет финансовую операцию (доход или расход).
/// </summary>
public class Operation
{
    public string Id { get; set; } = string.Empty;
    public OperationType Type { get; set; }
    public string BankAccountId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public string CategoryId { get; set; } = string.Empty;

    public Operation(string id, OperationType type, string bankAccountId, decimal amount, DateTime date, string categoryId, string? description = null)
    {
        Id = id;
        Type = type;
        BankAccountId = bankAccountId;
        Amount = amount;
        Date = date;
        CategoryId = categoryId;
        Description = description;
    }
}
