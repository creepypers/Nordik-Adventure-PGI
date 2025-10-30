using System;
using System.ComponentModel;

namespace Nordik_Adventure_PGI.Models
{
    public class AccountingEntry : INotifyPropertyChanged
    {
        private string _entryId = string.Empty;
        private DateTime _date = DateTime.Now;
        private string _type = string.Empty; // Vente, Achat, Salaire, Autre
        private string _description = string.Empty;
        private string _reference = string.Empty; // N° facture, commande, etc.
        private decimal _debit;
        private decimal _credit;
        private decimal _balance;
        private string _category = string.Empty;

        public string EntryId
        {
            get => _entryId;
            set { _entryId = value; OnPropertyChanged(nameof(EntryId)); }
        }

        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(nameof(Date)); }
        }

        public string Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(nameof(Type)); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        public string Reference
        {
            get => _reference;
            set { _reference = value; OnPropertyChanged(nameof(Reference)); }
        }

        public decimal Debit
        {
            get => _debit;
            set { _debit = value; OnPropertyChanged(nameof(Debit)); }
        }

        public decimal Credit
        {
            get => _credit;
            set { _credit = value; OnPropertyChanged(nameof(Credit)); }
        }

        public decimal Balance
        {
            get => _balance;
            set { _balance = value; OnPropertyChanged(nameof(Balance)); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(nameof(Category)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
