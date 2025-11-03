using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant une alerte de stock
    /// </summary>
    public class StockAlert : INotifyPropertyChanged
    {
        private string _alertId = string.Empty;
        private string _productSKU = string.Empty;
        private string _productName = string.Empty;
        private StockAlertType _alertType;
        private StockAlertSeverity _severity;
        private string _message = string.Empty;
        private DateTime _createdDate = DateTime.Now;
        private DateTime? _resolvedDate;
        private bool _isResolved;
        private string _resolvedBy = string.Empty;
        private string _resolutionNotes = string.Empty;
        private int _currentStock;
        private int _thresholdValue;

        /// <summary>
        /// Identifiant unique de l'alerte
        /// </summary>
        public string AlertId
        {
            get => _alertId;
            set => SetProperty(ref _alertId, value);
        }

        /// <summary>
        /// SKU du produit concerné
        /// </summary>
        public string ProductSKU
        {
            get => _productSKU;
            set => SetProperty(ref _productSKU, value);
        }

        /// <summary>
        /// Nom du produit concerné
        /// </summary>
        public string ProductName
        {
            get => _productName;
            set => SetProperty(ref _productName, value);
        }

        /// <summary>
        /// Type d'alerte
        /// </summary>
        public StockAlertType AlertType
        {
            get => _alertType;
            set => SetProperty(ref _alertType, value);
        }

        /// <summary>
        /// Niveau de sévérité de l'alerte
        /// </summary>
        public StockAlertSeverity Severity
        {
            get => _severity;
            set => SetProperty(ref _severity, value);
        }

        /// <summary>
        /// Message descriptif de l'alerte
        /// </summary>
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        /// <summary>
        /// Date de création de l'alerte
        /// </summary>
        public DateTime CreatedDate
        {
            get => _createdDate;
            set => SetProperty(ref _createdDate, value);
        }

        /// <summary>
        /// Date de résolution de l'alerte
        /// </summary>
        public DateTime? ResolvedDate
        {
            get => _resolvedDate;
            set => SetProperty(ref _resolvedDate, value);
        }

        /// <summary>
        /// Indique si l'alerte est résolue
        /// </summary>
        public bool IsResolved
        {
            get => _isResolved;
            set => SetProperty(ref _isResolved, value);
        }

        /// <summary>
        /// Utilisateur qui a résolu l'alerte
        /// </summary>
        public string ResolvedBy
        {
            get => _resolvedBy;
            set => SetProperty(ref _resolvedBy, value);
        }

        /// <summary>
        /// Notes de résolution
        /// </summary>
        public string ResolutionNotes
        {
            get => _resolutionNotes;
            set => SetProperty(ref _resolutionNotes, value);
        }

        /// <summary>
        /// Stock actuel au moment de l'alerte
        /// </summary>
        public int CurrentStock
        {
            get => _currentStock;
            set => SetProperty(ref _currentStock, value);
        }

        /// <summary>
        /// Valeur du seuil qui a déclenché l'alerte
        /// </summary>
        public int ThresholdValue
        {
            get => _thresholdValue;
            set => SetProperty(ref _thresholdValue, value);
        }

        /// <summary>
        /// Durée depuis la création de l'alerte
        /// </summary>
        public TimeSpan Age => DateTime.Now - CreatedDate;

        /// <summary>
        /// Indique si l'alerte est critique (stock épuisé)
        /// </summary>
        public bool IsCritical => AlertType == StockAlertType.OutOfStock || Severity == StockAlertSeverity.Critical;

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
    /// Types d'alertes de stock
    /// </summary>
    public enum StockAlertType
    {
        /// <summary>
        /// Stock faible (en dessous du seuil)
        /// </summary>
        LowStock,

        /// <summary>
        /// Stock épuisé
        /// </summary>
        OutOfStock,

        /// <summary>
        /// À commander (réapprovisionnement nécessaire)
        /// </summary>
        ReorderRequired,

        /// <summary>
        /// Surstock (quantité excessive)
        /// </summary>
        Overstock
    }

    /// <summary>
    /// Niveaux de sévérité des alertes
    /// </summary>
    public enum StockAlertSeverity
    {
        /// <summary>
        /// Information
        /// </summary>
        Info,

        /// <summary>
        /// Avertissement
        /// </summary>
        Warning,

        /// <summary>
        /// Critique
        /// </summary>
        Critical
    }
}