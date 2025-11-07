using BankHSE.Domain.Entities;
using BankHSE.Domain.Repositories;

namespace BankHSE.Infrastructure.Repositories;

/// <summary>
/// In-memory реализация репозитория для финансовых операций.
/// </summary>
public class InMemoryOperationRepository : IOperationRepository
{
    private readonly Dictionary<string, Operation> _operations = new();

    public void Add(Operation operation)
    {
        _operations[operation.Id] = operation;
    }

    public Operation? GetById(string id)
    {
        return _operations.TryGetValue(id, out var operation) ? operation : null;
    }

    public IEnumerable<Operation> GetAll()
    {
        return _operations.Values;
    }

    public void Update(Operation operation)
    {
        if (_operations.ContainsKey(operation.Id))
        {
            _operations[operation.Id] = operation;
        }
    }

    public void Delete(string id)
    {
        _operations.Remove(id);
    }

    public IEnumerable<Operation> GetByBankAccountId(string bankAccountId)
    {
        return _operations.Values.Where(o => o.BankAccountId == bankAccountId);
    }

    public IEnumerable<Operation> GetByDateRange(DateTime startDate, DateTime endDate)
    {
        return _operations.Values.Where(o => o.Date >= startDate && o.Date <= endDate);
    }

    public IEnumerable<Operation> GetByCategoryId(string categoryId)
    {
        return _operations.Values.Where(o => o.CategoryId == categoryId);
    }
}
