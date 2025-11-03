using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant un rapport financier
    /// </summary>
    public class FinancialReport : INotifyPropertyChanged
    {
        private string _reportId = string.Empty;
        private string _reportName = string.Empty;
        private DateTime _reportDate = DateTime.Now;
        private DateTime _periodStart;
        private DateTime _periodEnd;
        private decimal _totalSales;
        private decimal _costOfGoodsSold;
        private decimal _grossProfit;
        private decimal _salaries;
        private decimal _operatingExpenses;
        private decimal _netProfit;
        private decimal _totalTPS;
        private decimal _totalTVQ;
        private decimal _totalTaxes;
        private int _totalOrders;
        private int _totalCustomers;
        private decimal _averageOrderValue;
        private string _generatedBy = string.Empty;
        private DateTime _generatedDate = DateTime.Now;

        /// <summary>
        /// Identifiant unique du rapport
        /// </summary>
        public string ReportId
        {
            get => _reportId;
            set => SetProperty(ref _reportId, value);
        }

        /// <summary>
        /// Nom du rapport
        /// </summary>
        public string ReportName
        {
            get => _reportName;
            set => SetProperty(ref _reportName, value);
        }

        /// <summary>
        /// Date du rapport
        /// </summary>
        public DateTime ReportDate
        {
            get => _reportDate;
            set => SetProperty(ref _reportDate, value);
        }

        /// <summary>
        /// Début de la période couverte
        /// </summary>
        public DateTime PeriodStart
        {
            get => _periodStart;
            set => SetProperty(ref _periodStart, value);
        }

        /// <summary>
        /// Fin de la période couverte
        /// </summary>
        public DateTime PeriodEnd
        {
            get => _periodEnd;
            set => SetProperty(ref _periodEnd, value);
        }

        /// <summary>
        /// Total des ventes pour la période
        /// </summary>
        public decimal TotalSales
        {
            get => _totalSales;
            set 
            { 
                SetProperty(ref _totalSales, value);
                OnPropertyChanged(nameof(GrossMarginPercent));
            }
        }

        /// <summary>
        /// Coût des produits vendus
        /// </summary>
        public decimal CostOfGoodsSold
        {
            get => _costOfGoodsSold;
            set 
            { 
                SetProperty(ref _costOfGoodsSold, value);
                OnPropertyChanged(nameof(GrossMarginPercent));
            }
        }

        /// <summary>
        /// Profit brut (Ventes totales - Coût des produits vendus)
        /// </summary>
        public decimal GrossProfit
        {
            get => _grossProfit;
            set => SetProperty(ref _grossProfit, value);
        }

        /// <summary>
        /// Total des salaires
        /// </summary>
        public decimal Salaries
        {
            get => _salaries;
            set => SetProperty(ref _salaries, value);
        }

        /// <summary>
        /// Dépenses d'exploitation
        /// </summary>
        public decimal OperatingExpenses
        {
            get => _operatingExpenses;
            set => SetProperty(ref _operatingExpenses, value);
        }

        /// <summary>
        /// Profit net (Profit brut - Salaires - Dépenses d'exploitation)
        /// </summary>
        public decimal NetProfit
        {
            get => _netProfit;
            set => SetProperty(ref _netProfit, value);
        }

        /// <summary>
        /// Total TPS collectée
        /// </summary>
        public decimal TotalTPS
        {
            get => _totalTPS;
            set => SetProperty(ref _totalTPS, value);
        }

        /// <summary>
        /// Total TVQ collectée
        /// </summary>
        public decimal TotalTVQ
        {
            get => _totalTVQ;
            set => SetProperty(ref _totalTVQ, value);
        }

        /// <summary>
        /// Total des taxes collectées
        /// </summary>
        public decimal TotalTaxes
        {
            get => _totalTaxes;
            set => SetProperty(ref _totalTaxes, value);
        }

        /// <summary>
        /// Nombre total de commandes
        /// </summary>
        public int TotalOrders
        {
            get => _totalOrders;
            set 
            { 
                SetProperty(ref _totalOrders, value);
                OnPropertyChanged(nameof(AverageOrderValue));
            }
        }

        /// <summary>
        /// Nombre total de clients ayant commandé
        /// </summary>
        public int TotalCustomers
        {
            get => _totalCustomers;
            set => SetProperty(ref _totalCustomers, value);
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
        /// Utilisateur qui a généré le rapport
        /// </summary>
        public string GeneratedBy
        {
            get => _generatedBy;
            set => SetProperty(ref _generatedBy, value);
        }

        /// <summary>
        /// Date de génération du rapport
        /// </summary>
        public DateTime GeneratedDate
        {
            get => _generatedDate;
            set => SetProperty(ref _generatedDate, value);
        }

        /// <summary>
        /// Marge brute en pourcentage
        /// </summary>
        public decimal GrossMarginPercent => TotalSales > 0 ? Math.Round((GrossProfit / TotalSales) * 100, 2) : 0;

        /// <summary>
        /// Marge nette en pourcentage
        /// </summary>
        public decimal NetMarginPercent => TotalSales > 0 ? Math.Round((NetProfit / TotalSales) * 100, 2) : 0;

        /// <summary>
        /// Durée de la période en jours
        /// </summary>
        public int PeriodDays => (PeriodEnd - PeriodStart).Days + 1;

        /// <summary>
        /// Ventes moyennes par jour
        /// </summary>
        public decimal AverageDailySales => PeriodDays > 0 ? Math.Round(TotalSales / PeriodDays, 2) : 0;

        /// <summary>
        /// Calcule automatiquement les valeurs dérivées
        /// </summary>
        public void CalculateValues()
        {
            GrossProfit = TotalSales - CostOfGoodsSold;
            NetProfit = GrossProfit - Salaries - OperatingExpenses;
            TotalTaxes = TotalTPS + TotalTVQ;
            AverageOrderValue = TotalOrders > 0 ? Math.Round(TotalSales / TotalOrders, 2) : 0;
        }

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