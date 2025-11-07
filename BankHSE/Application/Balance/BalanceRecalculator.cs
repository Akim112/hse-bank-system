using BankHSE.Domain.Entities;
using BankHSE.Domain.Repositories;

namespace BankHSE.Application.Balance;

/// <summary>
/// Пересчитывает баланс счетов на основе начального баланса и всех операций.
/// </summary>
public class BalanceRecalculator : IBalanceRecalculator
{
    private readonly IBankAccountRepository _accountRepository;
    private readonly IOperationRepository _operationRepository;

    public BalanceRecalculator(IBankAccountRepository accountRepository, IOperationRepository operationRepository)
    {
        _accountRepository = accountRepository;
        _operationRepository = operationRepository;
    }

    /// <summary>
    /// Пересчитывает баланс счета на основе начального баланса и всех операций.
    /// </summary>
    /// <param name="account">Счет для пересчета баланса</param>
    public void RecalculateBalance(BankAccount account)
    {
        var operations = _operationRepository.GetByBankAccountId(account.Id);
        var balance = account.InitialBalance;
        
        foreach (var operation in operations)
        {
            if (operation.Type == OperationType.Income)
            {
                balance += operation.Amount;
            }
            else
            {
                balance -= operation.Amount;
            }
        }

        account.Balance = balance;
        _accountRepository.Update(account);
    }

    /// <summary>
    /// Пересчитывает балансы всех счетов.
    /// </summary>
    public void RecalculateAllBalances()
    {
        var accounts = _accountRepository.GetAll();
        foreach (var account in accounts)
        {
            RecalculateBalance(account);
        }
    }
}
