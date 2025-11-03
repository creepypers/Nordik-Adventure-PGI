using System;
using System.ComponentModel;

namespace Nordik_Adventure_PGI.Models
{
    public class Payment : INotifyPropertyChanged
    {
        private string _paymentId = string.Empty;
        private DateTime _paymentDate = DateTime.Now;
        private string _invoiceNumber = string.Empty;
        private string _customerName = string.Empty;
        private decimal _amount;
        private string _paymentMethod = "Comptant";
        private string _status = "Reçu";
        private string _reference = string.Empty;

        public string PaymentId
        {
            get => _paymentId;
            set { _paymentId = value; OnPropertyChanged(nameof(PaymentId)); }
        }

        public DateTime PaymentDate
        {
            get => _paymentDate;
            set { _paymentDate = value; OnPropertyChanged(nameof(PaymentDate)); }
        }

        public string InvoiceNumber
        {
            get => _invoiceNumber;
            set { _invoiceNumber = value; OnPropertyChanged(nameof(InvoiceNumber)); }
        }

        public string CustomerName
        {
            get => _customerName;
            set { _customerName = value; OnPropertyChanged(nameof(CustomerName)); }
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

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public string Reference
        {
            get => _reference;
            set { _reference = value; OnPropertyChanged(nameof(Reference)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
