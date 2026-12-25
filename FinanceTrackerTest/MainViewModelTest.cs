using Microsoft.VisualStudio.TestTools.UnitTesting;
using FinanceTracker_2.ViewModels;
using FinanceTracker_2.models;
using FinanceTracker_2.Services;

namespace FinanceTrackerTest
{
    [TestClass]
    public class MainViewModelTests
    {
        [TestMethod]
        public void AddCommand_WithValidData_AddsTransaction()
        {
            
            var fakeDb = new FakeDatabaseService();
            var vm = new MainViewModel(fakeDb);

            vm.NewAmountText = "100";
            vm.NewType = TransactionType.Expense;
            vm.SelectedCategory = new Category { Id = 1, Name = "Продукты", Type = TransactionType.Expense };
            vm.SelectedAccount = new Account { Id = 1, Name = "Наличные" };
            vm.NewDateText = "20.12.2026";
            vm.NewComment = "Тест";

            
            vm.AddCommand.Execute(null);

          
            Assert.AreEqual(1, vm.Transactions.Count);
            Assert.AreEqual(1, fakeDb.GetAllTransactions().Count);
        }

        [TestMethod]
        public void DeleteCommand_WithSelectedTransaction_RemovesTransaction()
        {
            
            var fakeDb = new FakeDatabaseService();
            var vm = new MainViewModel(fakeDb);

            vm.NewAmountText = "100";
            vm.NewType = TransactionType.Expense;
            vm.SelectedCategory = new Category { Id = 1, Name = "Продукты", Type = TransactionType.Expense };
            vm.SelectedAccount = new Account { Id = 1, Name = "Наличные" };
            vm.NewDateText = "20.12.2026";
            vm.NewComment = "Тест";
            vm.AddCommand.Execute(null);

            vm.SelectedTransaction = vm.Transactions[0];

            
            vm.DeleteCommand.Execute(null);

           
            Assert.AreEqual(0, vm.Transactions.Count);
            Assert.AreEqual(0, fakeDb.GetAllTransactions().Count);
        }
    }
}