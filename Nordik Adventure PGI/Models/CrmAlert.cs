using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant une alerte CRM
    /// </summary>
    public class CrmAlert : INotifyPropertyChanged
    {
        private string _alertId = string.Empty;
        private CrmAlertType _alertType;
        private CrmAlertSeverity _severity;
        private string _customerId = string.Empty;
        private string _customerName = string.Empty;
        private string _relatedInteractionId = string.Empty;
        private string _message = string.Empty;
        private string _description = string.Empty;
        private DateTime _createdDate = DateTime.Now;
        private DateTime? _resolvedDate;
        private bool _isResolved;
        private string _resolvedBy = string.Empty;
        private string _resolutionNotes = string.Empty;
        private bool _requiresAction;
        private string _actionRequired = string.Empty;

        /// <summary>
        /// Identifiant unique de l'alerte
        /// </summary>
        public string AlertId
        {
            get => _alertId;
            set => SetProperty(ref _alertId, value);
        }

        /// <summary>
        /// Type d'alerte CRM
        /// </summary>
        public CrmAlertType AlertType
        {
            get => _alertType;
            set => SetProperty(ref _alertType, value);
        }

        /// <summary>
        /// Niveau de sévérité de l'alerte
        /// </summary>
        public CrmAlertSeverity Severity
        {
            get => _severity;
            set => SetProperty(ref _severity, value);
        }

        /// <summary>
        /// ID du client concerné
        /// </summary>
        public string CustomerId
        {
            get => _customerId;
            set => SetProperty(ref _customerId, value);
        }

        /// <summary>
        /// Nom du client concerné
        /// </summary>
        public string CustomerName
        {
            get => _customerName;
            set => SetProperty(ref _customerName, value);
        }

        /// <summary>
        /// ID de l'interaction liée (si applicable)
        /// </summary>
        public string RelatedInteractionId
        {
            get => _relatedInteractionId;
            set => SetProperty(ref _relatedInteractionId, value);
        }

        /// <summary>
        /// Message court de l'alerte
        /// </summary>
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        /// <summary>
        /// Description détaillée de l'alerte
        /// </summary>
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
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
        /// Indique si l'alerte nécessite une action
        /// </summary>
        public bool RequiresAction
        {
            get => _requiresAction;
            set => SetProperty(ref _requiresAction, value);
        }

        /// <summary>
        /// Description de l'action requise
        /// </summary>
        public string ActionRequired
        {
            get => _actionRequired;
            set => SetProperty(ref _actionRequired, value);
        }

        /// <summary>
        /// Durée depuis la création de l'alerte
        /// </summary>
        public TimeSpan Age => DateTime.Now - CreatedDate;

        /// <summary>
        /// Indique si l'alerte est critique
        /// </summary>
        public bool IsCritical => Severity == CrmAlertSeverity.Critical;

        /// <summary>
        /// Indique si l'alerte est urgente (plus de 24h sans résolution)
        /// </summary>
        public bool IsUrgent => !IsResolved && Age.TotalHours > 24;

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
    /// Types d'alertes CRM
    /// </summary>
    public enum CrmAlertType
    {
        /// <summary>
        /// Évaluation faible (≤2)
        /// </summary>
        LowRating,

        /// <summary>
        /// Client inactif
        /// </summary>
        Inactivity,

        /// <summary>
        /// Problème de service client
        /// </summary>
        ServiceIssue,

        /// <summary>
        /// Opportunité de vente
        /// </summary>
        SalesOpportunity,

        /// <summary>
        /// Suivi requis
        /// </summary>
        FollowUpRequired
    }

    /// <summary>
    /// Niveaux de sévérité des alertes CRM
    /// </summary>
    public enum CrmAlertSeverity
    {
        /// <summary>
        /// Information
        /// </summary>
        Low,

        /// <summary>
        /// Modéré
        /// </summary>
        Medium,

        /// <summary>
        /// Élevé
        /// </summary>
        High,

        /// <summary>
        /// Critique
        /// </summary>
        Critical
    }
}