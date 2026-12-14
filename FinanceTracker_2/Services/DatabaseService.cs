using FinanceTracker_2.Data;
using FinanceTracker_2.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FinanceTracker_2.Services
{
    public class DatabaseService : IDatabaseService
    {
       
        public void AddTransaction(Transaction transaction)
        {
            using (var db = new AppDbContext())
            {
                db.Transactions.Add(transaction);
                db.SaveChanges();
            }
        }

        
        
            

        


        public List<Transaction> GetAllTransactions()
        {
            using (var db = new AppDbContext())
            {
                return db.Transactions
                        .Include(t => t.Account)
                        .OrderByDescending(t => t.Date)
                         .ToList();
            }
        }

       
        public void DeleteTransaction(int id)
        {
            using (var db = new AppDbContext())
            {
                var transaction = db.Transactions.FirstOrDefault(t => t.Id == id);
                if (transaction != null)
                {
                    db.Transactions.Remove(transaction);
                    db.SaveChanges();
                }
            }
        }

       

        
        public void AddCategory(Category category)
        {
            using (var db = new AppDbContext())
            {
                db.Categories.Add(category);
                db.SaveChanges();
            }
        }

      
        public List<Category> GetAllCategories()
        {
            using (var db = new AppDbContext())
            {
                return db.Categories.ToList();
            }
        }

       
        public void AddAccount(Account account)
        {
            using (var db = new AppDbContext())
            {
                db.Accounts.Add(account);
                db.SaveChanges();
            }
        }

        
        public List<Account> GetAllAccounts()
        {
            using (var db = new AppDbContext())
            {
                return db.Accounts.ToList();
            }
        }
    }
}