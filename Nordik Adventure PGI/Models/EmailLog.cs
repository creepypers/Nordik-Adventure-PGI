using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant un log d'email envoyé
    /// </summary>
    public class EmailLog : INotifyPropertyChanged
    {
        private string _emailId = string.Empty;
        private string _customerId = string.Empty;
        private string _customerEmail = string.Empty;
        private EmailType _emailType;
        private string _subject = string.Empty;
        private string _content = string.Empty;
        private DateTime _sentDate = DateTime.Now;
        private EmailStatus _status;
        private string _errorMessage = string.Empty;
        private string _sentBy = string.Empty;
        private int _retryCount;
        private DateTime? _lastRetryDate;

        /// <summary>
        /// Identifiant unique de l'email
        /// </summary>
        public string EmailId
        {
            get => _emailId;
            set => SetProperty(ref _emailId, value);
        }

        /// <summary>
        /// ID du client destinataire
        /// </summary>
        public string CustomerId
        {
            get => _customerId;
            set => SetProperty(ref _customerId, value);
        }

        /// <summary>
        /// Adresse email du destinataire
        /// </summary>
        public string CustomerEmail
        {
            get => _customerEmail;
            set => SetProperty(ref _customerEmail, value);
        }

        /// <summary>
        /// Type d'email
        /// </summary>
        public EmailType EmailType
        {
            get => _emailType;
            set => SetProperty(ref _emailType, value);
        }

        /// <summary>
        /// Sujet de l'email
        /// </summary>
        public string Subject
        {
            get => _subject;
            set => SetProperty(ref _subject, value);
        }

        /// <summary>
        /// Contenu de l'email
        /// </summary>
        public string Content
        {
            get => _content;
            set => SetProperty(ref _content, value);
        }

        /// <summary>
        /// Date d'envoi de l'email
        /// </summary>
        public DateTime SentDate
        {
            get => _sentDate;
            set => SetProperty(ref _sentDate, value);
        }

        /// <summary>
        /// Statut de l'email
        /// </summary>
        public EmailStatus Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        /// <summary>
        /// Message d'erreur (si applicable)
        /// </summary>
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        /// <summary>
        /// Utilisateur qui a envoyé l'email
        /// </summary>
        public string SentBy
        {
            get => _sentBy;
            set => SetProperty(ref _sentBy, value);
        }

        /// <summary>
        /// Nombre de tentatives d'envoi
        /// </summary>
        public int RetryCount
        {
            get => _retryCount;
            set => SetProperty(ref _retryCount, value);
        }

        /// <summary>
        /// Date de la dernière tentative
        /// </summary>
        public DateTime? LastRetryDate
        {
            get => _lastRetryDate;
            set => SetProperty(ref _lastRetryDate, value);
        }

        /// <summary>
        /// Indique si l'email a été envoyé avec succès
        /// </summary>
        public bool IsSuccessful => Status == EmailStatus.Sent;

        /// <summary>
        /// Indique si l'email a échoué
        /// </summary>
        public bool HasFailed => Status == EmailStatus.Failed;

        /// <summary>
        /// Indique si l'email est en attente
        /// </summary>
        public bool IsPending => Status == EmailStatus.Pending;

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
    /// Types d'emails automatiques
    /// </summary>
    public enum EmailType
    {
        /// <summary>
        /// Email de bienvenue
        /// </summary>
        Welcome,

        /// <summary>
        /// Email de suivi
        /// </summary>
        FollowUp,

        /// <summary>
        /// Email promotionnel
        /// </summary>
        Promotional,

        /// <summary>
        /// Email de satisfaction
        /// </summary>
        Satisfaction,

        /// <summary>
        /// Email de réactivation
        /// </summary>
        Reactivation,

        /// <summary>
        /// Email de notification
        /// </summary>
        Notification
    }

    /// <summary>
    /// Statuts d'email
    /// </summary>
    public enum EmailStatus
    {
        /// <summary>
        /// En attente d'envoi
        /// </summary>
        Pending,

        /// <summary>
        /// Envoyé avec succès
        /// </summary>
        Sent,

        /// <summary>
        /// Échec d'envoi
        /// </summary>
        Failed,

        /// <summary>
        /// En cours d'envoi
        /// </summary>
        Sending
    }
}