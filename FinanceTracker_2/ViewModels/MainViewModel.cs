using FinanceTracker_2.Commands;
using FinanceTracker_2.models;   
using FinanceTracker_2.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace FinanceTracker_2.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IDatabaseService _db;

        public MainViewModel(IDatabaseService db)
        {
            _db = db;
            Transactions = new ObservableCollection<Transaction>(_db.GetAllTransactions());
            Categories = new ObservableCollection<Category>(_db.GetAllCategories());
            Accounts = new ObservableCollection<Account>(_db.GetAllAccounts());
            AddCommand = new RelayCommand(_ => Add());
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedTransaction != null);

            RefreshDerived();
        }

        public ObservableCollection<Category> Categories { get; set; }


        public ObservableCollection<Account> Accounts { get; set; }

        public ObservableCollection<Transaction> Transactions { get; }

        
        private string _newAmountText = string.Empty;
        public string NewAmountText
        {
            get => _newAmountText;
            set { _newAmountText = value; OnPropertyChanged(); }
        }

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); }
        }

        private Account _selectedAccount;
        public Account SelectedAccount
        {
            get => _selectedAccount;
            set { _selectedAccount = value; OnPropertyChanged(); }
        }
        
            
        

        private TransactionType _newType = TransactionType.Expense;
        public TransactionType NewType
        {
            get => _newType;
            set { _newType = value; OnPropertyChanged(); }
        }

        private string _newCategory = string.Empty;
        public string NewCategory
        {
            get => _newCategory;
            set { _newCategory = value; OnPropertyChanged(); }
        }

        private string _newDateText = DateTime.Today.ToString("dd.MM.yyyy");
        public string NewDateText
        {
            get => _newDateText;
            set { _newDateText = value; OnPropertyChanged(); }
        }

        private string _newComment = string.Empty;
        public string NewComment
        {
            get => _newComment;
            set { _newComment = value; OnPropertyChanged(); }
        }

        
        private Transaction? _selectedTransaction;
        public Transaction? SelectedTransaction
        {
            get => _selectedTransaction;
            set { _selectedTransaction = value; OnPropertyChanged(); }
        }

        
        public decimal TotalIncome => Transactions.Where(t => t.type == TransactionType.Income).Sum(t => t.Amount);
        public decimal TotalExpense => Transactions.Where(t => t.type == TransactionType.Expense).Sum(t => t.Amount);
        public decimal Balance => TotalIncome - TotalExpense;

       
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        
        private bool TryParseForm(out Transaction? tx, out string error)
        {
            tx = null;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(NewAmountText))
            {
                error = "Сумма не заполнена.";
                return false;
            }

            if (SelectedAccount == null)
            {
                error = "Выберите счёт.";
                return false;
            }


            if (!decimal.TryParse(NewAmountText, out var amount))
            {
                error = "Сумма должна быть числом.";
                return false;
            }
            if (amount <= 0)
            {
                error = "Сумма должна быть положительным числом.";
                return false;
            }
            if (SelectedCategory == null)
            {
                error = "Выберите категорию.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(NewDateText) ||
                !DateTime.TryParseExact(NewDateText, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                error = "Дата введена неверно. Ожидается формат 05.11.2026.";
                return false;
            }

            tx = new Transaction
            {
                Amount = amount,
                type = NewType,
                Category = SelectedCategory?.Name ?? string.Empty,
                Categoryid = SelectedCategory?.Id ?? 0,
                AccountId = SelectedAccount.Id,
                Date = date,
                Comment = NewComment,
                
            };
            return true;
        }

        private TypeFilterMode _typeFilter = TypeFilterMode.All;
        public TypeFilterMode TypeFilter
        {
            get => _typeFilter;
            set { _typeFilter = value; OnPropertyChanged(); OnPropertyChanged(nameof(FilteredTransactions)); }
        }

        private PeriodFilterMode _periodFilter = PeriodFilterMode.AllTime;
        public PeriodFilterMode PeriodFilter
        {
            get => _periodFilter;
            set
            {
                _periodFilter = value; OnPropertyChanged(); OnPropertyChanged(nameof(FilteredTransactions));
            }
        }



        private void Add()
        {
            if (!TryParseForm(out var tx, out var error))
            {
                MessageBox.Show(error, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _db.AddTransaction(tx!);
            tx.Account = SelectedAccount;
            Transactions.Add(tx!);
            OnPropertyChanged(nameof(FilteredTransactions));
            RefreshDerived();

            NewAmountText = string.Empty;
            NewCategory = string.Empty;
            NewComment = string.Empty;
            NewDateText = DateTime.Today.ToString("dd.MM.yyyy");
        }

        private void Delete()
        {
            if (SelectedTransaction == null) return;
            _db.DeleteTransaction(SelectedTransaction.Id); 
            Transactions.Remove(SelectedTransaction);
            SelectedTransaction = null;
            OnPropertyChanged(nameof(FilteredTransactions));
            RefreshDerived();
        }

        public IEnumerable<Transaction> FilteredTransactions
        {
            get
            {
               
                var query = Transactions.AsEnumerable();

                
                if (TypeFilter == TypeFilterMode.Income)
                    query = query.Where(t => t.type == TransactionType.Income);
                else if (TypeFilter == TypeFilterMode.Expense)
                    query = query.Where(t => t.type == TransactionType.Expense);

                if (PeriodFilter == PeriodFilterMode.CurrentMonth)
                {
                    var now = DateTime.Now;
                    query = query.Where(t => t.Date.Year == now.Year && t.Date.Month == now.Month);
                }

                return query.ToList(); 
            }
        }




        private void RefreshDerived()
        {
            OnPropertyChanged(nameof(TotalIncome));
            OnPropertyChanged(nameof(TotalExpense));
            OnPropertyChanged(nameof(Balance));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}