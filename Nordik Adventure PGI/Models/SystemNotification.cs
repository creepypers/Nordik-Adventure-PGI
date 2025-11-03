using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant une notification système
    /// </summary>
    public class SystemNotification : INotifyPropertyChanged
    {
        private string _notificationId = Guid.NewGuid().ToString();
        private NotificationType _type;
        private NotificationPriority _priority;
        private string _title = string.Empty;
        private string _message = string.Empty;
        private DateTime _createdDate = DateTime.Now;
        private bool _isRead;
        private string _relatedEntityId = string.Empty;
        private string _relatedEntityType = string.Empty;
        private string _actionUrl = string.Empty;
        private string _iconName = string.Empty;

        /// <summary>
        /// Identifiant unique de la notification
        /// </summary>
        public string NotificationId
        {
            get => _notificationId;
            set => SetProperty(ref _notificationId, value);
        }

        /// <summary>
        /// Type de notification
        /// </summary>
        public NotificationType Type
        {
            get => _type;
            set => SetProperty(ref _type, value);
        }

        /// <summary>
        /// Niveau de priorité
        /// </summary>
        public NotificationPriority Priority
        {
            get => _priority;
            set => SetProperty(ref _priority, value);
        }

        /// <summary>
        /// Titre de la notification
        /// </summary>
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <summary>
        /// Message de la notification
        /// </summary>
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        /// <summary>
        /// Date de création de la notification
        /// </summary>
        public DateTime CreatedDate
        {
            get => _createdDate;
            set => SetProperty(ref _createdDate, value);
        }

        /// <summary>
        /// Indique si la notification a été lue
        /// </summary>
        public bool IsRead
        {
            get => _isRead;
            set => SetProperty(ref _isRead, value);
        }

        /// <summary>
        /// Identifiant de l'entité liée à la notification
        /// </summary>
        public string RelatedEntityId
        {
            get => _relatedEntityId;
            set => SetProperty(ref _relatedEntityId, value);
        }

        /// <summary>
        /// Type de l'entité liée (Product, Customer, Sale, etc.)
        /// </summary>
        public string RelatedEntityType
        {
            get => _relatedEntityType;
            set => SetProperty(ref _relatedEntityType, value);
        }

        /// <summary>
        /// URL d'action pour naviguer vers l'entité liée
        /// </summary>
        public string ActionUrl
        {
            get => _actionUrl;
            set => SetProperty(ref _actionUrl, value);
        }

        /// <summary>
        /// Nom de l'icône à afficher
        /// </summary>
        public string IconName
        {
            get => _iconName;
            set => SetProperty(ref _iconName, value);
        }

        /// <summary>
        /// Âge de la notification
        /// </summary>
        public TimeSpan Age => DateTime.Now - CreatedDate;

        /// <summary>
        /// Description formatée de l'âge de la notification
        /// </summary>
        public string AgeDescription
        {
            get
            {
                var age = Age;
                if (age.TotalMinutes < 1)
                    return "À l'instant";
                if (age.TotalMinutes < 60)
                    return $"Il y a {(int)age.TotalMinutes} minute{((int)age.TotalMinutes > 1 ? "s" : "")}";
                if (age.TotalHours < 24)
                    return $"Il y a {(int)age.TotalHours} heure{((int)age.TotalHours > 1 ? "s" : "")}";
                if (age.TotalDays < 7)
                    return $"Il y a {(int)age.TotalDays} jour{((int)age.TotalDays > 1 ? "s" : "")}";
                
                return CreatedDate.ToString("dd/MM/yyyy HH:mm");
            }
        }

        /// <summary>
        /// Couleur associée au niveau de priorité
        /// </summary>
        public string PriorityColor
        {
            get
            {
                return Priority switch
                {
                    NotificationPriority.Low => "#28a745",      // Vert
                    NotificationPriority.Medium => "#ffc107",   // Jaune
                    NotificationPriority.High => "#dc3545",     // Rouge
                    _ => "#6c757d"                              // Gris par défaut
                };
            }
        }

        /// <summary>
        /// Icône par défaut basée sur le type de notification
        /// </summary>
        public string DefaultIcon
        {
            get
            {
                if (!string.IsNullOrEmpty(IconName))
                    return IconName;

                return Type switch
                {
                    NotificationType.StockAlert => "📦",
                    NotificationType.CustomerAlert => "👤",
                    NotificationType.CustomerUpdate => "👥",
                    NotificationType.SaleUpdate => "💰",
                    NotificationType.PaymentUpdate => "💳",
                    NotificationType.SystemUpdate => "⚙️",
                    NotificationType.Warning => "⚠️",
                    NotificationType.Error => "❌",
                    NotificationType.Info => "ℹ️",
                    _ => "📋"
                };
            }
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

    /// <summary>
    /// Types de notifications système
    /// </summary>
    public enum NotificationType
    {
        /// <summary>
        /// Alerte de stock
        /// </summary>
        StockAlert,

        /// <summary>
        /// Alerte client
        /// </summary>
        CustomerAlert,

        /// <summary>
        /// Mise à jour client
        /// </summary>
        CustomerUpdate,

        /// <summary>
        /// Mise à jour de vente
        /// </summary>
        SaleUpdate,

        /// <summary>
        /// Mise à jour de paiement
        /// </summary>
        PaymentUpdate,

        /// <summary>
        /// Mise à jour système
        /// </summary>
        SystemUpdate,

        /// <summary>
        /// Avertissement
        /// </summary>
        Warning,

        /// <summary>
        /// Erreur
        /// </summary>
        Error,

        /// <summary>
        /// Information
        /// </summary>
        Info
    }

    /// <summary>
    /// Niveaux de priorité des notifications
    /// </summary>
    public enum NotificationPriority
    {
        /// <summary>
        /// Priorité faible
        /// </summary>
        Low,

        /// <summary>
        /// Priorité moyenne
        /// </summary>
        Medium,

        /// <summary>
        /// Priorité élevée
        /// </summary>
        High
    }
}