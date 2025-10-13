using System;
using System.Collections.Generic;

public class Account
{
    public int AccountId { get; set; }
    public string AccountNumber { get; set; }
    public string AccountHolderName { get; set; }
    public decimal Balance { get; set; }
    public DateTime CreatedDate { get; set; }

    public ICollection<Transaction> Transactions { get; set; }
}
