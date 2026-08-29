using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PersonalFinanceBudgeting.API.Models
{
    public class TransactionResponse
    {
        public int TransactionID { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Payee { get; set; }
        public string? Description { get; set; }
        public int AccountID { get; set; }
        public string? AccountType { get; set; }
    }
}