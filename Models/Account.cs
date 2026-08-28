using System.Collections.Generic;

namespace PersonalFinanceBudgeting.Models
{
    public class Account
    {
        public int AccountID { get; set; }
        public int UserID { get; set; }
        public string? AccountType { get; set; }
        public decimal Balance { get; set; }

        public List<Transaction> Transactions { get; set; } = new();
    }
}