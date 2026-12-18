using System;
using FinanceTracker_2.models;
using System.Collections.Generic;
using System.Text;

namespace FinanceTracker_2.Services
{
    public interface IDatabaseService
    {
        List<Transaction> GetAllTransactions();

        List<Category> GetAllCategories();

        List<Account> GetAllAccounts();


        void AddTransaction(Transaction transaction);
        void DeleteTransaction(int id);

        

    }
}
