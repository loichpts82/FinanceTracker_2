using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceTracker_2.models
{
    public class Transaction
    {
  
        public int Id { get; set; }

        
        public decimal Amount { get; set; }

        public int AccountId { get; set; }
        public Account? Account { get; set; }
        public string AccountName => Account?.Name ?? "Не указан";

        public TransactionType type { get; set; }

        public int Categoryid { get; set; }
        public string? Category { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        public string Comment { get; set; } = string.Empty;

        public string TypeDisplay => type == TransactionType.Income ? "Доход" : "Расход";


    }

}
