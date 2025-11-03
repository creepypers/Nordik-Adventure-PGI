using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle pour l'analyse de performance des produits
    /// </summary>
    public class ProductPerformance : INotifyPropertyChanged
    {
        private List<ProductSalesData> _topSellingProducts = new();
        private List<ProductSalesData> _lowPerformingProducts = new();
        private List<ProductSalesData> _productsByCategory = new();
        private decimal _totalRevenue;
        private int _totalUnitsSold;
        private decimal _averageMargin;

        public ProductPerformance()
        {
            _topSellingProducts = new List<ProductSalesData>();
            _lowPerformingProducts = new List<ProductSalesData>();
            _productsByCategory = new List<ProductSalesData>();
        }

        /// <summary>
        /// Produits les plus vendus
        /// </summary>
        public List<ProductSalesData> TopSellingProducts
        {
            get => _topSellingProducts;
            set => SetProperty(ref _topSellingProducts, value);
        }

        /// <summary>
        /// Produits peu performants
        /// </summary>
        public List<ProductSalesData> LowPerformingProducts
        {
            get => _lowPerformingProducts;
            set => SetProperty(ref _lowPerformingProducts, value);
        }

        /// <summary>
        /// Performance par catégorie de produits
        /// </summary>
        public List<ProductSalesData> ProductsByCategory
        {
            get => _productsByCategory;
            set => SetProperty(ref _productsByCategory, value);
        }

        /// <summary>
        /// Chiffre d'affaires total des produits
        /// </summary>
        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        /// <summary>
        /// Nombre total d'unités vendues
        /// </summary>
        public int TotalUnitsSold
        {
            get => _totalUnitsSold;
            set => SetProperty(ref _totalUnitsSold, value);
        }

        /// <summary>
        /// Marge moyenne (en pourcentage)
        /// </summary>
        public decimal AverageMargin
        {
            get => _averageMargin;
            set => SetProperty(ref _averageMargin, value);
        }

        /// <summary>
        /// Chiffre d'affaires formaté
        /// </summary>
        public string FormattedTotalRevenue => TotalRevenue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Marge moyenne formatée
        /// </summary>
        public string FormattedAverageMargin => $"{AverageMargin:F1}%";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }

    /// <summary>
    /// Données de vente pour un produit ou une catégorie
    /// </summary>
    public class ProductSalesData : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private string _sku = string.Empty;
        private string _category = string.Empty;
        private int _unitsSold;
        private decimal _revenue;
        private decimal _margin;
        private int _currentStock;

        /// <summary>
        /// Nom du produit ou de la catégorie
        /// </summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        /// <summary>
        /// SKU du produit (vide pour les catégories)
        /// </summary>
        public string SKU
        {
            get => _sku;
            set => SetProperty(ref _sku, value);
        }

        /// <summary>
        /// Catégorie du produit
        /// </summary>
        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        /// <summary>
        /// Nombre d'unités vendues
        /// </summary>
        public int UnitsSold
        {
            get => _unitsSold;
            set => SetProperty(ref _unitsSold, value);
        }

        /// <summary>
        /// Chiffre d'affaires généré
        /// </summary>
        public decimal Revenue
        {
            get => _revenue;
            set => SetProperty(ref _revenue, value);
        }

        /// <summary>
        /// Marge bénéficiaire (en pourcentage)
        /// </summary>
        public decimal Margin
        {
            get => _margin;
            set => SetProperty(ref _margin, value);
        }

        /// <summary>
        /// Stock actuel
        /// </summary>
        public int CurrentStock
        {
            get => _currentStock;
            set => SetProperty(ref _currentStock, value);
        }

        /// <summary>
        /// Chiffre d'affaires formaté
        /// </summary>
        public string FormattedRevenue => Revenue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Marge formatée
        /// </summary>
        public string FormattedMargin => $"{Margin:F1}%";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}