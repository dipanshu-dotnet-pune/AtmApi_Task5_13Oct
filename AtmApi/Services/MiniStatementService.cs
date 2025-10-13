using System.Collections.Generic;
using System.Threading.Tasks;

public class MiniStatementService
{
    private readonly IAccountRepository _accountRepo;
    private readonly ITransactionRepository _transactionRepo;

    public MiniStatementService(IAccountRepository accountRepo, ITransactionRepository transactionRepo)
    {
        _accountRepo = accountRepo;
        _transactionRepo = transactionRepo;
    }

    public async Task<(bool success, string message, List<Transaction> transactions)> GetMiniStatementAsync(string accountNumber, int count = 5)
    {
        var account = await _accountRepo.GetByAccountNumberAsync(accountNumber);
        if (account == null)
            return (false, "Account not found", null);

        var transactions = await _transactionRepo.GetRecentTransactionsAsync(account.AccountId, count);

        return (true, "Success", transactions);
    }
}
