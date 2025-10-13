using System;
using System.Threading.Tasks;

public class DepositService
{
    private readonly IAccountRepository _accountRepo;
    private readonly ITransactionRepository _transactionRepo;

    public DepositService(IAccountRepository accountRepo, ITransactionRepository transactionRepo)
    {
        _accountRepo = accountRepo;
        _transactionRepo = transactionRepo;
    }

    public async Task<(bool success, string message, decimal newBalance)> DepositAsync(string accountNumber, decimal amount)
    {
        if (amount <= 0)
            return (false, "Deposit amount must be greater than 0", 0);

        var account = await _accountRepo.GetByAccountNumberAsync(accountNumber);
        if (account == null)
            return (false, "Account not found", 0);

        account.Balance += amount;
        await _accountRepo.UpdateAsync(account);

        var transaction = new Transaction
        {
            AccountId = account.AccountId,
            TransactionType = "Deposit",
            Amount = amount,
            TransactionDate = DateTime.Now,
            Description = "Deposit"
        };

        await _transactionRepo.AddAsync(transaction);

        return (true, "Deposit successful", account.Balance);
    }
}
