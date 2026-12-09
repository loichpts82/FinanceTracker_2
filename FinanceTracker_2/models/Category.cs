using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceTracker_2.models
{
     public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; 
        public TransactionType Type { get; set; }


    }
}
