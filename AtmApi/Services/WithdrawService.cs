using System;
using System.Threading.Tasks;

public class WithdrawService
{
    private readonly IAccountRepository _accountRepo;
    private readonly ITransactionRepository _transactionRepo;

    public WithdrawService(IAccountRepository accountRepo, ITransactionRepository transactionRepo)
    {
        _accountRepo = accountRepo;
        _transactionRepo = transactionRepo;
    }

    public async Task<(bool success, string message, decimal remainingBalance)> WithdrawAsync(string accountNumber, decimal amount)
    {
        if (amount <= 0)
            return (false, "Withdrawal amount must be greater than 0", 0);

        var account = await _accountRepo.GetByAccountNumberAsync(accountNumber);
        if (account == null)
            return (false, "Account not found", 0);

        if (account.Balance < amount)
            return (false, "Insufficient funds", account.Balance);

        account.Balance -= amount;
        await _accountRepo.UpdateAsync(account);

        var transaction = new Transaction
        {
            AccountId = account.AccountId,
            TransactionType = "Withdraw",
            Amount = amount,
            TransactionDate = DateTime.Now,
            Description = "Withdrawal"
        };

        await _transactionRepo.AddAsync(transaction);

        return (true, "Withdrawal successful", account.Balance);
    }
}
