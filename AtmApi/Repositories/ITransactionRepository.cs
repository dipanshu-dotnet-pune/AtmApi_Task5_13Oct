using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);
    Task<List<Transaction>> GetRecentTransactionsAsync(int accountId, int count);
}
