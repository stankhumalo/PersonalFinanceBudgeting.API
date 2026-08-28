using System;
using System.Text.Json.Serialization;

namespace PersonalFinanceBudgeting.Models
{
    public class Transaction
    {
        public int TransactionID { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Payee { get; set; }
        public string? Description { get; set; }

        public int AccountID { get; set; }

        [JsonIgnore]
        public Account Account { get; set; } = null!;
    }
}