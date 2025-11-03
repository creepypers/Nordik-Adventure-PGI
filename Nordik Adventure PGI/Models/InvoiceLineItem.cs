using System.ComponentModel;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Représente une ligne d'article dans une facture
    /// </summary>
    public class InvoiceLineItem : INotifyPropertyChanged
    {
        private string _productSKU = string.Empty;
        private string _productName = string.Empty;
        private int _quantity;
        private decimal _unitPrice;

        /// <summary>
        /// SKU du produit
        /// </summary>
        public string ProductSKU
        {
            get => _productSKU;
            set { _productSKU = value; OnPropertyChanged(nameof(ProductSKU)); }
        }

        /// <summary>
        /// Nom du produit
        /// </summary>
        public string ProductName
        {
            get => _productName;
            set { _productName = value; OnPropertyChanged(nameof(ProductName)); }
        }

        /// <summary>
        /// Quantité commandée
        /// </summary>
        public int Quantity
        {
            get => _quantity;
            set 
            { 
                _quantity = value; 
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        /// <summary>
        /// Prix unitaire
        /// </summary>
        public decimal UnitPrice
        {
            get => _unitPrice;
            set 
            { 
                _unitPrice = value; 
                OnPropertyChanged(nameof(UnitPrice));
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        /// <summary>
        /// Total de la ligne (quantité × prix unitaire)
        /// </summary>
        public decimal LineTotal => Quantity * UnitPrice;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}