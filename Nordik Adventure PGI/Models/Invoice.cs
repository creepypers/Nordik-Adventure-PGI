using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Nordik_Adventure_PGI.Models
{
    public class Invoice : INotifyPropertyChanged
    {
        private string _invoiceNumber = string.Empty;
        private DateTime _invoiceDate = DateTime.Now;
        private DateTime _dueDate = DateTime.Now.AddDays(30);
        private string _customerName = string.Empty;
        private string _customerAddress = string.Empty;
        private string _customerEmail = string.Empty;
        private string _customerPhone = string.Empty;
        private Sale? _sale;
        private string _status = "Non payée";
        private string _notes = string.Empty;
        private decimal _subtotal;
        private decimal _tps;
        private decimal _tvq;
        private decimal _totalAmount;
        private decimal _amountPaid;
        private List<InvoiceLineItem> _lineItems = new();

        public string InvoiceNumber
        {
            get => _invoiceNumber;
            set { _invoiceNumber = value; OnPropertyChanged(nameof(InvoiceNumber)); }
        }

        public DateTime InvoiceDate
        {
            get => _invoiceDate;
            set { _invoiceDate = value; OnPropertyChanged(nameof(InvoiceDate)); }
        }

        public DateTime DueDate
        {
            get => _dueDate;
            set { _dueDate = value; OnPropertyChanged(nameof(DueDate)); }
        }

        public string CustomerName
        {
            get => _customerName;
            set { _customerName = value; OnPropertyChanged(nameof(CustomerName)); }
        }

        public string CustomerAddress
        {
            get => _customerAddress;
            set { _customerAddress = value; OnPropertyChanged(nameof(CustomerAddress)); }
        }

        public string CustomerEmail
        {
            get => _customerEmail;
            set { _customerEmail = value; OnPropertyChanged(nameof(CustomerEmail)); }
        }

        public string CustomerPhone
        {
            get => _customerPhone;
            set { _customerPhone = value; OnPropertyChanged(nameof(CustomerPhone)); }
        }

        public Sale? Sale
        {
            get => _sale;
            set { _sale = value; OnPropertyChanged(nameof(Sale)); }
        }

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(nameof(Notes)); }
        }

        /// <summary>
        /// Sous-total de la facture (avant taxes)
        /// </summary>
        public decimal Subtotal
        {
            get => _subtotal;
            set 
            { 
                _subtotal = value; 
                OnPropertyChanged(nameof(Subtotal));
                OnPropertyChanged(nameof(AmountDue));
            }
        }

        /// <summary>
        /// Montant de la TPS (5%)
        /// </summary>
        public decimal TPS
        {
            get => _tps;
            set 
            { 
                _tps = value; 
                OnPropertyChanged(nameof(TPS));
                OnPropertyChanged(nameof(AmountDue));
            }
        }

        /// <summary>
        /// Montant de la TVQ (9.975%)
        /// </summary>
        public decimal TVQ
        {
            get => _tvq;
            set 
            { 
                _tvq = value; 
                OnPropertyChanged(nameof(TVQ));
                OnPropertyChanged(nameof(AmountDue));
            }
        }

        /// <summary>
        /// Montant total de la facture (sous-total + taxes)
        /// </summary>
        public decimal TotalAmount
        {
            get => _totalAmount;
            set 
            { 
                _totalAmount = value; 
                OnPropertyChanged(nameof(TotalAmount));
                OnPropertyChanged(nameof(AmountDue));
            }
        }

        /// <summary>
        /// Montant déjà payé
        /// </summary>
        public decimal AmountPaid
        {
            get => _amountPaid;
            set 
            { 
                _amountPaid = value; 
                OnPropertyChanged(nameof(AmountPaid));
                OnPropertyChanged(nameof(AmountDue));
                OnPropertyChanged(nameof(IsFullyPaid));
            }
        }

        /// <summary>
        /// Liste des lignes de facture
        /// </summary>
        public List<InvoiceLineItem> LineItems
        {
            get => _lineItems;
            set 
            { 
                _lineItems = value; 
                OnPropertyChanged(nameof(LineItems));
            }
        }

        /// <summary>
        /// Montant restant à payer
        /// </summary>
        public decimal AmountDue => Math.Max(0, TotalAmount - AmountPaid);

        /// <summary>
        /// Indique si la facture est entièrement payée
        /// </summary>
        public bool IsFullyPaid => AmountDue <= 0.01m; // Tolérance pour les arrondis

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
