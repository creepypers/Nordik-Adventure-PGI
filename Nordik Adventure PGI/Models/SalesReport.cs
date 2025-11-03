using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle pour les rapports de ventes
    /// </summary>
    public class SalesReport : INotifyPropertyChanged
    {
        private DateTime _startDate;
        private DateTime _endDate;
        private decimal _totalSales;
        private int _totalTransactions;
        private decimal _averageTransactionValue;
        private List<Sale> _sales = new();
        private Dictionary<string, decimal> _salesByPaymentMethod = new();
        private Dictionary<string, decimal> _salesByCustomer = new();
        private Dictionary<string, int> _salesByProduct = new();

        public SalesReport()
        {
            _sales = new List<Sale>();
            _salesByPaymentMethod = new Dictionary<string, decimal>();
            _salesByCustomer = new Dictionary<string, decimal>();
            _salesByProduct = new Dictionary<string, int>();
        }

        /// <summary>
        /// Date de début de la période du rapport
        /// </summary>
        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        /// <summary>
        /// Date de fin de la période du rapport
        /// </summary>
        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        /// <summary>
        /// Montant total des ventes
        /// </summary>
        public decimal TotalSales
        {
            get => _totalSales;
            set => SetProperty(ref _totalSales, value);
        }

        /// <summary>
        /// Nombre total de transactions
        /// </summary>
        public int TotalTransactions
        {
            get => _totalTransactions;
            set => SetProperty(ref _totalTransactions, value);
        }

        /// <summary>
        /// Valeur moyenne par transaction
        /// </summary>
        public decimal AverageTransactionValue
        {
            get => _averageTransactionValue;
            set => SetProperty(ref _averageTransactionValue, value);
        }

        /// <summary>
        /// Liste des ventes de la période
        /// </summary>
        public List<Sale> Sales
        {
            get => _sales;
            set => SetProperty(ref _sales, value);
        }

        /// <summary>
        /// Répartition des ventes par méthode de paiement
        /// </summary>
        public Dictionary<string, decimal> SalesByPaymentMethod
        {
            get => _salesByPaymentMethod;
            set => SetProperty(ref _salesByPaymentMethod, value);
        }

        /// <summary>
        /// Répartition des ventes par client
        /// </summary>
        public Dictionary<string, decimal> SalesByCustomer
        {
            get => _salesByCustomer;
            set => SetProperty(ref _salesByCustomer, value);
        }

        /// <summary>
        /// Répartition des ventes par produit (quantités)
        /// </summary>
        public Dictionary<string, int> SalesByProduct
        {
            get => _salesByProduct;
            set => SetProperty(ref _salesByProduct, value);
        }

        /// <summary>
        /// Période du rapport formatée
        /// </summary>
        public string FormattedPeriod => $"Du {StartDate:dd/MM/yyyy} au {EndDate:dd/MM/yyyy}";

        /// <summary>
        /// Total des ventes formaté
        /// </summary>
        public string FormattedTotalSales => TotalSales.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Valeur moyenne formatée
        /// </summary>
        public string FormattedAverageValue => AverageTransactionValue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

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