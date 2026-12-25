using FinanceTracker_2.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;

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



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>().HasData(
            new Account { Id = 1, Name = "Наличные" },
            new Account { Id = 2, Name = "Карта" },
            new Account { Id = 3, Name = "Вклад" }
);
        



            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Продукты", Type = TransactionType.Expense },
                new Category { Id = 2, Name = "Транспорт", Type = TransactionType.Expense },
                new Category { Id = 3, Name = "Развлечения", Type = TransactionType.Expense },
                new Category { Id = 4, Name = "Зарплата", Type = TransactionType.Income },
                new Category { Id = 5, Name = "Иное", Type = TransactionType.Expense }
            );

            
        }


    }
}
