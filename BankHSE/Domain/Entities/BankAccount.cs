namespace BankHSE.Domain.Entities;

/// <summary>
/// Представляет банковский счет.
/// </summary>
public class BankAccount
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal InitialBalance { get; set; }

    public BankAccount(string id, string name, decimal balance)
    {
        Id = id;
        Name = name;
        Balance = balance;
        InitialBalance = balance;
    }
}
