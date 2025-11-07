namespace BankHSE.Domain.Entities;

/// <summary>
/// Представляет категорию для операций (доход или расход).
/// </summary>
public class Category
{
    public string Id { get; set; } = string.Empty;
    public OperationType Type { get; set; }
    public string Name { get; set; } = string.Empty;

    public Category(string id, OperationType type, string name)
    {
        Id = id;
        Type = type;
        Name = name;
    }
}
