using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Nordik_Adventure_PGI.Models
{
    public class PurchaseOrder : INotifyPropertyChanged
    {
        private string _orderId = string.Empty;
        private DateTime _orderDate = DateTime.Now;
        private DateTime _expectedDeliveryDate = DateTime.Now.AddDays(7);
        private string _supplierName = string.Empty;
        private string _supplierContact = string.Empty;
        private List<PurchaseOrderItem> _items = new();
        private decimal _subtotal;
        private decimal _tps;
        private decimal _tvq;
        private decimal _total;
        private string _status = "En attente";
        private string _notes = string.Empty;

        public string OrderId
        {
            get => _orderId;
            set { _orderId = value; OnPropertyChanged(nameof(OrderId)); }
        }

        public DateTime OrderDate
        {
            get => _orderDate;
            set { _orderDate = value; OnPropertyChanged(nameof(OrderDate)); }
        }

        public DateTime ExpectedDeliveryDate
        {
            get => _expectedDeliveryDate;
            set { _expectedDeliveryDate = value; OnPropertyChanged(nameof(ExpectedDeliveryDate)); }
        }

        public string SupplierName
        {
            get => _supplierName;
            set { _supplierName = value; OnPropertyChanged(nameof(SupplierName)); }
        }

        public string SupplierContact
        {
            get => _supplierContact;
            set { _supplierContact = value; OnPropertyChanged(nameof(SupplierContact)); }
        }

        public List<PurchaseOrderItem> Items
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

    public class PurchaseOrderItem : INotifyPropertyChanged
    {
        private string _productSku = string.Empty;
        private string _productName = string.Empty;
        private int _quantity;
        private decimal _unitCost;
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

        public decimal UnitCost
        {
            get => _unitCost;
            set 
            { 
                _unitCost = value; 
                OnPropertyChanged(nameof(UnitCost));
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
            Total = Quantity * UnitCost;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
