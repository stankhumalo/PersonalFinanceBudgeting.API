using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PersonalFinanceBudgeting.Models
{
    public class Transaction
    {
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Payee { get; set; }
        public string? Description { get; set; }

        public string? Account { get; set; }
    }
}