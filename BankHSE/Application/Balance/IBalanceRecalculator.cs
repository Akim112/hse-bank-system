using BankHSE.Domain.Entities;

namespace BankHSE.Application.Balance;

/// <summary>
/// Интерфейс для пересчета балансов счетов.
/// </summary>
public interface IBalanceRecalculator
{
    /// <summary>
    /// Пересчитывает баланс указанного счета.
    /// </summary>
    /// <param name="account">Счет для пересчета</param>
    void RecalculateBalance(BankAccount account);

    /// <summary>
    /// Пересчитывает балансы всех счетов.
    /// </summary>
    void RecalculateAllBalances();
}
