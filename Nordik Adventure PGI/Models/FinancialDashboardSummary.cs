using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle contenant les données de synthèse pour le tableau de bord financier
    /// </summary>
    public class FinancialDashboardSummary : INotifyPropertyChanged
    {
        private decimal _totalSales;
        private decimal _totalPayments;
        private decimal _outstandingInvoices;
        private int _totalCustomers;
        private int _activeProducts;
        private int _lowStockProducts;
        private List<Sale> _recentSales = new();
        private List<Payment> _recentPayments = new();

        public FinancialDashboardSummary()
        {
            _recentSales = new List<Sale>();
            _recentPayments = new List<Payment>();
        }

        /// <summary>
        /// Total des ventes
        /// </summary>
        public decimal TotalSales
        {
            get => _totalSales;
            set => SetProperty(ref _totalSales, value);
        }

        /// <summary>
        /// Total des paiements reçus
        /// </summary>
        public decimal TotalPayments
        {
            get => _totalPayments;
            set => SetProperty(ref _totalPayments, value);
        }

        /// <summary>
        /// Montant des factures impayées
        /// </summary>
        public decimal OutstandingInvoices
        {
            get => _outstandingInvoices;
            set => SetProperty(ref _outstandingInvoices, value);
        }

        /// <summary>
        /// Nombre total de clients
        /// </summary>
        public int TotalCustomers
        {
            get => _totalCustomers;
            set => SetProperty(ref _totalCustomers, value);
        }

        /// <summary>
        /// Nombre de produits actifs
        /// </summary>
        public int ActiveProducts
        {
            get => _activeProducts;
            set => SetProperty(ref _activeProducts, value);
        }

        /// <summary>
        /// Nombre de produits avec stock faible
        /// </summary>
        public int LowStockProducts
        {
            get => _lowStockProducts;
            set => SetProperty(ref _lowStockProducts, value);
        }

        /// <summary>
        /// Liste des ventes récentes
        /// </summary>
        public List<Sale> RecentSales
        {
            get => _recentSales;
            set => SetProperty(ref _recentSales, value);
        }

        /// <summary>
        /// Liste des paiements récents
        /// </summary>
        public List<Payment> RecentPayments
        {
            get => _recentPayments;
            set => SetProperty(ref _recentPayments, value);
        }

        /// <summary>
        /// Total des ventes formaté pour l'affichage
        /// </summary>
        public string FormattedTotalSales => TotalSales.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Total des paiements formaté pour l'affichage
        /// </summary>
        public string FormattedTotalPayments => TotalPayments.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Factures impayées formatées pour l'affichage
        /// </summary>
        public string FormattedOutstandingInvoices => OutstandingInvoices.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Texte descriptif pour les clients
        /// </summary>
        public string CustomersText => TotalCustomers switch
        {
            0 => "Aucun client",
            1 => "1 client",
            _ => $"{TotalCustomers} clients"
        };

        /// <summary>
        /// Texte descriptif pour les produits actifs
        /// </summary>
        public string ActiveProductsText => ActiveProducts switch
        {
            0 => "Aucun produit actif",
            1 => "1 produit actif",
            _ => $"{ActiveProducts} produits actifs"
        };

        /// <summary>
        /// Texte descriptif pour les produits à faible stock
        /// </summary>
        public string LowStockText => LowStockProducts switch
        {
            0 => "Aucun produit en rupture",
            1 => "1 produit en rupture",
            _ => $"{LowStockProducts} produits en rupture"
        };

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