using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed accounts with fixed account numbers
        modelBuilder.Entity<Account>().HasData(
            new Account
            {
                AccountId = 1,
                AccountNumber = "1234567890",
                AccountHolderName = "Dipanshu",
                Balance = 5000m,
                CreatedDate = new DateTime(2025, 10, 13, 10, 0, 0)
            },
            new Account
            {
                AccountId = 2,
                AccountNumber = "0987654321",
                AccountHolderName = "Yashraj",
                Balance = 7000m,
                CreatedDate = new DateTime(2025, 10, 13, 10, 0, 0)
            }
        );
    }
}
