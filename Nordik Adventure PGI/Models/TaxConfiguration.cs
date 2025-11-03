using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant la configuration des taxes
    /// </summary>
    public class TaxConfiguration : INotifyPropertyChanged
    {
        private string _taxId = string.Empty;
        private string _name = string.Empty;
        private decimal _rate;
        private bool _isActive = true;
        private DateTime _effectiveDate = DateTime.Now;
        private DateTime? _endDate;
        private string _description = string.Empty;
        private DateTime _createdDate = DateTime.Now;
        private DateTime _lastUpdated = DateTime.Now;

        /// <summary>
        /// Identifiant unique de la taxe
        /// </summary>
        public string TaxId
        {
            get => _taxId;
            set => SetProperty(ref _taxId, value);
        }

        /// <summary>
        /// Nom de la taxe (ex: TPS, TVQ)
        /// </summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        /// <summary>
        /// Taux de la taxe (en pourcentage, ex: 5.0 pour 5%)
        /// </summary>
        public decimal Rate
        {
            get => _rate;
            set => SetProperty(ref _rate, value);
        }

        /// <summary>
        /// Indique si la taxe est active
        /// </summary>
        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        /// <summary>
        /// Date d'entrée en vigueur de la taxe
        /// </summary>
        public DateTime EffectiveDate
        {
            get => _effectiveDate;
            set => SetProperty(ref _effectiveDate, value);
        }

        /// <summary>
        /// Date de fin de validité de la taxe (optionnelle)
        /// </summary>
        public DateTime? EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        /// <summary>
        /// Description de la taxe
        /// </summary>
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        /// <summary>
        /// Date de création de la configuration
        /// </summary>
        public DateTime CreatedDate
        {
            get => _createdDate;
            set => SetProperty(ref _createdDate, value);
        }

        /// <summary>
        /// Date de dernière mise à jour
        /// </summary>
        public DateTime LastUpdated
        {
            get => _lastUpdated;
            set => SetProperty(ref _lastUpdated, value);
        }

        /// <summary>
        /// Indique si la taxe est valide à une date donnée
        /// </summary>
        public bool IsValidForDate(DateTime date)
        {
            return IsActive && 
                   date >= EffectiveDate && 
                   (EndDate == null || date <= EndDate.Value);
        }

        /// <summary>
        /// Calcule le montant de taxe pour un montant donné
        /// </summary>
        public decimal CalculateTaxAmount(decimal amount)
        {
            return Math.Round(amount * (Rate / 100), 2);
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