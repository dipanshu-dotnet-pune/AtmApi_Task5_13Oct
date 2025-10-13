using System.Threading.Tasks;

public class BalanceService
{
    private readonly IAccountRepository _accountRepo;

    public BalanceService(IAccountRepository accountRepo)
    {
        _accountRepo = accountRepo;
    }

    public async Task<(bool success, string message, decimal balance)> GetBalanceAsync(string accountNumber)
    {
        var account = await _accountRepo.GetByAccountNumberAsync(accountNumber);
        if (account == null)
            return (false, "Account not found", 0);

        return (true, "Success", account.Balance);
    }
}
