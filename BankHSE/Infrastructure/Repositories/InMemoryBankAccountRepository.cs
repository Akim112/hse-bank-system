using BankHSE.Domain.Entities;
using BankHSE.Domain.Repositories;

namespace BankHSE.Infrastructure.Repositories;

/// <summary>
/// In-memory реализация репозитория для банковских счетов.
/// </summary>
public class InMemoryBankAccountRepository : IBankAccountRepository
{
    private readonly Dictionary<string, BankAccount> _accounts = new();

    public void Add(BankAccount account)
    {
        _accounts[account.Id] = account;
    }

    public BankAccount? GetById(string id)
    {
        return _accounts.TryGetValue(id, out var account) ? account : null;
    }

    public IEnumerable<BankAccount> GetAll()
    {
        return _accounts.Values;
    }

    public void Update(BankAccount account)
    {
        if (_accounts.ContainsKey(account.Id))
        {
            _accounts[account.Id] = account;
        }
    }

    public void Delete(string id)
    {
        _accounts.Remove(id);
    }
}
