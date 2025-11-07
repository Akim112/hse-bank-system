using BankHSE.Domain.Entities;
using BankHSE.Domain.Repositories;

namespace BankHSE.Infrastructure.Proxy;

/// <summary>
/// Прокси для репозитория счетов (паттерн Прокси). Добавляет in-memory кэширование.
/// </summary>
public class BankAccountRepositoryProxy : IBankAccountRepository
{
    private readonly IBankAccountRepository _realRepository;
    private Dictionary<string, BankAccount>? _cache;
    private bool _isCacheInitialized = false;

    public BankAccountRepositoryProxy(IBankAccountRepository realRepository)
    {
        _realRepository = realRepository;
    }

    private void InitializeCache()
    {
        if (!_isCacheInitialized)
        {
            _cache = _realRepository.GetAll().ToDictionary(a => a.Id);
            _isCacheInitialized = true;
        }
    }

    public void Add(BankAccount account)
    {
        InitializeCache();
        _realRepository.Add(account);
        _cache![account.Id] = account;
    }

    public BankAccount? GetById(string id)
    {
        InitializeCache();
        return _cache!.TryGetValue(id, out var account) ? account : null;
    }

    public IEnumerable<BankAccount> GetAll()
    {
        InitializeCache();
        return _cache!.Values;
    }

    public void Update(BankAccount account)
    {
        InitializeCache();
        _realRepository.Update(account);
        _cache![account.Id] = account;
    }

    public void Delete(string id)
    {
        InitializeCache();
        _realRepository.Delete(id);
        _cache!.Remove(id);
    }
}
