using FinanceTracker_2.models;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceTracker_2.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Account> Accounts { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
               
                string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "finance.db");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
                optionsBuilder.UseSqlite($"Data Source={dbPath};Pooling=False");
            }
        }






    }
}
