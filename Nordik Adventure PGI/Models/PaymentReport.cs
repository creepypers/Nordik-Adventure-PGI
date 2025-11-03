using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle pour les rapports de paiements
    /// </summary>
    public class PaymentReport : INotifyPropertyChanged
    {
        private DateTime _startDate;
        private DateTime _endDate;
        private decimal _totalPayments;
        private int _totalTransactions;
        private decimal _averagePaymentValue;
        private List<Payment> _payments = new();
        private Dictionary<string, decimal> _paymentsByMethod = new();
        private Dictionary<string, decimal> _paymentsByCustomer = new();
        private Dictionary<string, int> _paymentsByStatus = new();

        public PaymentReport()
        {
            _payments = new List<Payment>();
            _paymentsByMethod = new Dictionary<string, decimal>();
            _paymentsByCustomer = new Dictionary<string, decimal>();
            _paymentsByStatus = new Dictionary<string, int>();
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
        /// Montant total des paiements
        /// </summary>
        public decimal TotalPayments
        {
            get => _totalPayments;
            set => SetProperty(ref _totalPayments, value);
        }

        /// <summary>
        /// Nombre total de transactions de paiement
        /// </summary>
        public int TotalTransactions
        {
            get => _totalTransactions;
            set => SetProperty(ref _totalTransactions, value);
        }

        /// <summary>
        /// Valeur moyenne par paiement
        /// </summary>
        public decimal AveragePaymentValue
        {
            get => _averagePaymentValue;
            set => SetProperty(ref _averagePaymentValue, value);
        }

        /// <summary>
        /// Liste des paiements de la période
        /// </summary>
        public List<Payment> Payments
        {
            get => _payments;
            set => SetProperty(ref _payments, value);
        }

        /// <summary>
        /// Répartition des paiements par méthode
        /// </summary>
        public Dictionary<string, decimal> PaymentsByMethod
        {
            get => _paymentsByMethod;
            set => SetProperty(ref _paymentsByMethod, value);
        }

        /// <summary>
        /// Répartition des paiements par client
        /// </summary>
        public Dictionary<string, decimal> PaymentsByCustomer
        {
            get => _paymentsByCustomer;
            set => SetProperty(ref _paymentsByCustomer, value);
        }

        /// <summary>
        /// Répartition des paiements par statut
        /// </summary>
        public Dictionary<string, int> PaymentsByStatus
        {
            get => _paymentsByStatus;
            set => SetProperty(ref _paymentsByStatus, value);
        }

        /// <summary>
        /// Période du rapport formatée
        /// </summary>
        public string FormattedPeriod => $"Du {StartDate:dd/MM/yyyy} au {EndDate:dd/MM/yyyy}";

        /// <summary>
        /// Total des paiements formaté
        /// </summary>
        public string FormattedTotalPayments => TotalPayments.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Valeur moyenne formatée
        /// </summary>
        public string FormattedAverageValue => AveragePaymentValue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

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