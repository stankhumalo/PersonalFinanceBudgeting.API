using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PersonalFinanceBudgeting.Models;

namespace PersonalFinanceBudgeting.Models.Account
{
    public class Account
    {
        public int UserID { get; set; }
        public string? AccountType { get; set; }
        public decimal Balance { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}