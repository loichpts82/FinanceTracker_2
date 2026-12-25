using FinanceTracker_2.models;
using FinanceTracker_2.Services;
using System.Security.Principal;


namespace FinanceTrackerTest
{
    public class FakeDatabaseService : IDatabaseService
    {
        private List <Transaction> _transactions = new();
        private List<Category> _categories = new();
        private List<Account> _accounts = new();

        public List<Transaction> GetAllTransactions() => _transactions;
        public void AddTransaction(Transaction t) => _transactions.Add(t);
        public void DeleteTransaction(int id) => _transactions.RemoveAll(t => t.Id == id);

        public List<Category> GetAllCategories() => _categories;
        public void AddCategory(Category c) => _categories.Add(c);

        public List<Account> GetAllAccounts() => _accounts;
        public void AddAccount(Account a) => _accounts.Add(a);
    }
}