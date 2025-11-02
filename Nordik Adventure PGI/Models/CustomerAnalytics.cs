using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle pour les analyses client
    /// </summary>
    public class CustomerAnalytics : INotifyPropertyChanged
    {
        private List<CustomerPerformance> _topCustomers = new();
        private List<CustomerPerformance> _newCustomers = new();
        private decimal _averageOrderValue;
        private int _totalActiveCustomers;
        private decimal _customerRetentionRate;
        private Dictionary<string, int> _customersByRegion = new();

        public CustomerAnalytics()
        {
            _topCustomers = new List<CustomerPerformance>();
            _newCustomers = new List<CustomerPerformance>();
            _customersByRegion = new Dictionary<string, int>();
        }

        /// <summary>
        /// Top clients par volume d'achat
        /// </summary>
        public List<CustomerPerformance> TopCustomers
        {
            get => _topCustomers;
            set => SetProperty(ref _topCustomers, value);
        }

        /// <summary>
        /// Nouveaux clients de la période
        /// </summary>
        public List<CustomerPerformance> NewCustomers
        {
            get => _newCustomers;
            set => SetProperty(ref _newCustomers, value);
        }

        /// <summary>
        /// Valeur moyenne des commandes
        /// </summary>
        public decimal AverageOrderValue
        {
            get => _averageOrderValue;
            set => SetProperty(ref _averageOrderValue, value);
        }

        /// <summary>
        /// Nombre total de clients actifs
        /// </summary>
        public int TotalActiveCustomers
        {
            get => _totalActiveCustomers;
            set => SetProperty(ref _totalActiveCustomers, value);
        }

        /// <summary>
        /// Taux de rétention client (en pourcentage)
        /// </summary>
        public decimal CustomerRetentionRate
        {
            get => _customerRetentionRate;
            set => SetProperty(ref _customerRetentionRate, value);
        }

        /// <summary>
        /// Répartition des clients par région
        /// </summary>
        public Dictionary<string, int> CustomersByRegion
        {
            get => _customersByRegion;
            set => SetProperty(ref _customersByRegion, value);
        }

        /// <summary>
        /// Valeur moyenne formatée
        /// </summary>
        public string FormattedAverageOrderValue => AverageOrderValue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Taux de rétention formaté
        /// </summary>
        public string FormattedRetentionRate => $"{CustomerRetentionRate:F1}%";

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
    /// Modèle pour la performance d'un client
    /// </summary>
    public class CustomerPerformance : INotifyPropertyChanged
    {
        private string _customerName = string.Empty;
        private decimal _totalPurchases;
        private int _totalOrders;
        private decimal _averageOrderValue;
        private string _lastOrderDate = string.Empty;

        /// <summary>
        /// Nom du client
        /// </summary>
        public string CustomerName
        {
            get => _customerName;
            set => SetProperty(ref _customerName, value);
        }

        /// <summary>
        /// Total des achats
        /// </summary>
        public decimal TotalPurchases
        {
            get => _totalPurchases;
            set => SetProperty(ref _totalPurchases, value);
        }

        /// <summary>
        /// Nombre total de commandes
        /// </summary>
        public int TotalOrders
        {
            get => _totalOrders;
            set => SetProperty(ref _totalOrders, value);
        }

        /// <summary>
        /// Valeur moyenne par commande
        /// </summary>
        public decimal AverageOrderValue
        {
            get => _averageOrderValue;
            set => SetProperty(ref _averageOrderValue, value);
        }

        /// <summary>
        /// Date de la dernière commande
        /// </summary>
        public string LastOrderDate
        {
            get => _lastOrderDate;
            set => SetProperty(ref _lastOrderDate, value);
        }

        /// <summary>
        /// Total des achats formaté
        /// </summary>
        public string FormattedTotalPurchases => TotalPurchases.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Valeur moyenne formatée
        /// </summary>
        public string FormattedAverageOrderValue => AverageOrderValue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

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