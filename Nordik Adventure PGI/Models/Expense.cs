using System;
using System.ComponentModel;

namespace Nordik_Adventure_PGI.Models
{
    public class Expense : INotifyPropertyChanged
    {
        private string _expenseId = string.Empty;
        private DateTime _date = DateTime.Now;
        private string _category = string.Empty; // Salaires, Loyer, Fournitures, Services, Autre
        private string _description = string.Empty;
        private string _supplier = string.Empty;
        private decimal _amount;
        private string _paymentMethod = string.Empty;
        private string _reference = string.Empty;
        private string _status = "Payée";

        public string ExpenseId
        {
            get => _expenseId;
            set { _expenseId = value; OnPropertyChanged(nameof(ExpenseId)); }
        }

        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(nameof(Date)); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(nameof(Category)); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        public string Supplier
        {
            get => _supplier;
            set { _supplier = value; OnPropertyChanged(nameof(Supplier)); }
        }

        public decimal Amount
        {
            get => _amount;
            set { _amount = value; OnPropertyChanged(nameof(Amount)); }
        }

        public string PaymentMethod
        {
            get => _paymentMethod;
            set { _paymentMethod = value; OnPropertyChanged(nameof(PaymentMethod)); }
        }

        public string Reference
        {
            get => _reference;
            set { _reference = value; OnPropertyChanged(nameof(Reference)); }
        }

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
