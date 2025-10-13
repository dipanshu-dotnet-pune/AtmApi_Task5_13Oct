using System.Threading.Tasks;

public interface IAccountRepository
{
    Task<Account> GetByAccountNumberAsync(string accountNumber);
    Task UpdateAsync(Account account);
}
