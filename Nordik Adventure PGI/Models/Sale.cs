using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Nordik_Adventure_PGI.Models
{
    public class Sale : INotifyPropertyChanged
    {
        private string _saleId = string.Empty;
        private DateTime _date = DateTime.Now;
        private string _customerName = string.Empty;
        private List<SaleItem> _items = new();
        private decimal _subtotal;
        private decimal _tps;
        private decimal _tvq;
        private decimal _total;
        private string _paymentStatus = "En attente";
        private string _paymentMethod = string.Empty;

        public string SaleId
        {
            get => _saleId;
            set { _saleId = value; OnPropertyChanged(nameof(SaleId)); }
        }

        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(nameof(Date)); }
        }

        public string CustomerName
        {
            get => _customerName;
            set { _customerName = value; OnPropertyChanged(nameof(CustomerName)); }
        }

        public List<SaleItem> Items
        {
            get => _items;
            set 
            { 
                _items = value; 
                OnPropertyChanged(nameof(Items));
                CalculateTotals();
            }
        }

        public decimal Subtotal
        {
            get => _subtotal;
            set { _subtotal = value; OnPropertyChanged(nameof(Subtotal)); }
        }

        public decimal TPS
        {
            get => _tps;
            set { _tps = value; OnPropertyChanged(nameof(TPS)); }
        }

        public decimal TVQ
        {
            get => _tvq;
            set { _tvq = value; OnPropertyChanged(nameof(TVQ)); }
        }

        public decimal Total
        {
            get => _total;
            set { _total = value; OnPropertyChanged(nameof(Total)); }
        }

        public string PaymentStatus
        {
            get => _paymentStatus;
            set { _paymentStatus = value; OnPropertyChanged(nameof(PaymentStatus)); }
        }

        public string PaymentMethod
        {
            get => _paymentMethod;
            set { _paymentMethod = value; OnPropertyChanged(nameof(PaymentMethod)); }
        }

        public void CalculateTotals()
        {
            Subtotal = Items.Sum(i => i.Total);
            TPS = Math.Round(Subtotal * 0.05m, 2); // 5% TPS
            TVQ = Math.Round(Subtotal * 0.09975m, 2); // 9.975% TVQ
            Total = Subtotal + TPS + TVQ;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class SaleItem : INotifyPropertyChanged
    {
        private string _productSku = string.Empty;
        private string _productName = string.Empty;
        private int _quantity;
        private decimal _unitPrice;
        private decimal _total;

        public string ProductSku
        {
            get => _productSku;
            set { _productSku = value; OnPropertyChanged(nameof(ProductSku)); }
        }

        public string ProductName
        {
            get => _productName;
            set { _productName = value; OnPropertyChanged(nameof(ProductName)); }
        }

        public int Quantity
        {
            get => _quantity;
            set 
            { 
                _quantity = value; 
                OnPropertyChanged(nameof(Quantity));
                CalculateTotal();
            }
        }

        public decimal UnitPrice
        {
            get => _unitPrice;
            set 
            { 
                _unitPrice = value; 
                OnPropertyChanged(nameof(UnitPrice));
                CalculateTotal();
            }
        }

        public decimal Total
        {
            get => _total;
            set { _total = value; OnPropertyChanged(nameof(Total)); }
        }

        private void CalculateTotal()
        {
            Total = Quantity * UnitPrice;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
