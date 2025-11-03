using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant les métriques et statistiques des clients
    /// </summary>
    public class CustomerMetrics : INotifyPropertyChanged
    {
        private string _customerId = string.Empty;
        private decimal _retentionRate;
        private decimal _conversionRate;
        private decimal _averageBasket;
        private decimal _customerLifetimeValue;
        private decimal _customerScore;
        private int _totalActiveCustomers;
        private int _totalProspects;
        private int _totalLoyalCustomers;
        private int _totalInactiveCustomers;
        private int _newCustomersThisMonth;
        private int _convertedProspectsThisMonth;
        private decimal _totalSalesThisMonth;
        private decimal _averageOrderFrequency;
        private DateTime _calculationDate = DateTime.Now;
        private DateTime _periodStart;
        private DateTime _periodEnd;

        /// <summary>
        /// Identifiant du client (vide pour métriques globales)
        /// </summary>
        public string CustomerId
        {
            get => _customerId;
            set => SetProperty(ref _customerId, value);
        }

        /// <summary>
        /// Taux de fidélisation (Clients récurrents ÷ Total clients actifs) × 100
        /// </summary>
        public decimal RetentionRate
        {
            get => _retentionRate;
            set => SetProperty(ref _retentionRate, value);
        }

        /// <summary>
        /// Taux de conversion (Prospects convertis ÷ Total prospects) × 100
        /// </summary>
        public decimal ConversionRate
        {
            get => _conversionRate;
            set => SetProperty(ref _conversionRate, value);
        }

        /// <summary>
        /// Panier moyen (Total ventes ÷ Nombre commandes)
        /// </summary>
        public decimal AverageBasket
        {
            get => _averageBasket;
            set => SetProperty(ref _averageBasket, value);
        }

        /// <summary>
        /// Valeur vie client (Customer Lifetime Value)
        /// </summary>
        public decimal CustomerLifetimeValue
        {
            get => _customerLifetimeValue;
            set => SetProperty(ref _customerLifetimeValue, value);
        }

        /// <summary>
        /// Score client calculé selon la formule spécifiée
        /// </summary>
        public decimal CustomerScore
        {
            get => _customerScore;
            set => SetProperty(ref _customerScore, value);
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
        /// Nombre total de prospects
        /// </summary>
        public int TotalProspects
        {
            get => _totalProspects;
            set => SetProperty(ref _totalProspects, value);
        }

        /// <summary>
        /// Nombre total de clients fidèles
        /// </summary>
        public int TotalLoyalCustomers
        {
            get => _totalLoyalCustomers;
            set => SetProperty(ref _totalLoyalCustomers, value);
        }

        /// <summary>
        /// Nombre total de clients inactifs
        /// </summary>
        public int TotalInactiveCustomers
        {
            get => _totalInactiveCustomers;
            set => SetProperty(ref _totalInactiveCustomers, value);
        }

        /// <summary>
        /// Nouveaux clients ce mois
        /// </summary>
        public int NewCustomersThisMonth
        {
            get => _newCustomersThisMonth;
            set => SetProperty(ref _newCustomersThisMonth, value);
        }

        /// <summary>
        /// Prospects convertis ce mois
        /// </summary>
        public int ConvertedProspectsThisMonth
        {
            get => _convertedProspectsThisMonth;
            set => SetProperty(ref _convertedProspectsThisMonth, value);
        }

        /// <summary>
        /// Total des ventes ce mois
        /// </summary>
        public decimal TotalSalesThisMonth
        {
            get => _totalSalesThisMonth;
            set => SetProperty(ref _totalSalesThisMonth, value);
        }

        /// <summary>
        /// Fréquence moyenne des commandes (commandes par mois)
        /// </summary>
        public decimal AverageOrderFrequency
        {
            get => _averageOrderFrequency;
            set => SetProperty(ref _averageOrderFrequency, value);
        }

        /// <summary>
        /// Date de calcul des métriques
        /// </summary>
        public DateTime CalculationDate
        {
            get => _calculationDate;
            set => SetProperty(ref _calculationDate, value);
        }

        /// <summary>
        /// Début de la période d'analyse
        /// </summary>
        public DateTime PeriodStart
        {
            get => _periodStart;
            set => SetProperty(ref _periodStart, value);
        }

        /// <summary>
        /// Fin de la période d'analyse
        /// </summary>
        public DateTime PeriodEnd
        {
            get => _periodEnd;
            set => SetProperty(ref _periodEnd, value);
        }

        /// <summary>
        /// Nombre total de clients (tous statuts confondus)
        /// </summary>
        public int TotalCustomers => TotalActiveCustomers + TotalProspects + TotalLoyalCustomers + TotalInactiveCustomers;

        /// <summary>
        /// Pourcentage de clients fidèles
        /// </summary>
        public decimal LoyalCustomerPercentage => TotalCustomers > 0 ? Math.Round((decimal)TotalLoyalCustomers / TotalCustomers * 100, 2) : 0;

        /// <summary>
        /// Pourcentage de prospects
        /// </summary>
        public decimal ProspectPercentage => TotalCustomers > 0 ? Math.Round((decimal)TotalProspects / TotalCustomers * 100, 2) : 0;

        /// <summary>
        /// Indique si les métriques sont pour un client spécifique
        /// </summary>
        public bool IsCustomerSpecific => !string.IsNullOrEmpty(CustomerId);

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