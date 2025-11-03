using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service de gestion des notifications et alertes système
    /// </summary>
    public class NotificationService : INotificationService, INotifyPropertyChanged
    {
        private readonly ObservableCollection<SystemNotification> _notifications;
        private readonly ISystemEventManager _eventManager;
        private int _unreadCount;

        public NotificationService(ISystemEventManager eventManager)
        {
            _eventManager = eventManager ?? throw new ArgumentNullException(nameof(eventManager));
            _notifications = new ObservableCollection<SystemNotification>();
            
            // S'abonner aux événements système pour créer des notifications
            SubscribeToSystemEvents();
        }

        /// <summary>
        /// Collection observable des notifications
        /// </summary>
        public ObservableCollection<SystemNotification> Notifications => _notifications;

        /// <summary>
        /// Nombre de notifications non lues
        /// </summary>
        public int UnreadCount
        {
            get => _unreadCount;
            private set => SetProperty(ref _unreadCount, value);
        }

        /// <summary>
        /// Indique s'il y a des notifications non lues
        /// </summary>
        public bool HasUnreadNotifications => UnreadCount > 0;

        /// <summary>
        /// Ajoute une notification
        /// </summary>
        /// <param name="notification">Notification à ajouter</param>
        public async Task AddNotificationAsync(SystemNotification notification)
        {
            if (notification == null) return;

            await Task.Run(() =>
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    _notifications.Insert(0, notification); // Ajouter au début pour avoir les plus récentes en premier
                    
                    if (!notification.IsRead)
                    {
                        UnreadCount++;
                        OnPropertyChanged(nameof(HasUnreadNotifications));
                    }

                    // Limiter le nombre de notifications pour éviter la surcharge mémoire
                    while (_notifications.Count > 500)
                    {
                        var oldestNotification = _notifications.Last();
                        if (!oldestNotification.IsRead)
                        {
                            UnreadCount--;
                        }
                        _notifications.RemoveAt(_notifications.Count - 1);
                    }
                });
            });
        }

        /// <summary>
        /// Marque une notification comme lue
        /// </summary>
        /// <param name="notificationId">ID de la notification</param>
        public async Task MarkAsReadAsync(string notificationId)
        {
            await Task.Run(() =>
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    var notification = _notifications.FirstOrDefault(n => n.NotificationId == notificationId);
                    if (notification != null && !notification.IsRead)
                    {
                        notification.IsRead = true;
                        UnreadCount--;
                        OnPropertyChanged(nameof(HasUnreadNotifications));
                    }
                });
            });
        }

        /// <summary>
        /// Marque toutes les notifications comme lues
        /// </summary>
        public async Task MarkAllAsReadAsync()
        {
            await Task.Run(() =>
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    foreach (var notification in _notifications.Where(n => !n.IsRead))
                    {
                        notification.IsRead = true;
                    }
                    UnreadCount = 0;
                    OnPropertyChanged(nameof(HasUnreadNotifications));
                });
            });
        }

        /// <summary>
        /// Supprime une notification
        /// </summary>
        /// <param name="notificationId">ID de la notification</param>
        public async Task RemoveNotificationAsync(string notificationId)
        {
            await Task.Run(() =>
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    var notification = _notifications.FirstOrDefault(n => n.NotificationId == notificationId);
                    if (notification != null)
                    {
                        if (!notification.IsRead)
                        {
                            UnreadCount--;
                            OnPropertyChanged(nameof(HasUnreadNotifications));
                        }
                        _notifications.Remove(notification);
                    }
                });
            });
        }

        /// <summary>
        /// Vide toutes les notifications
        /// </summary>
        public async Task ClearAllNotificationsAsync()
        {
            await Task.Run(() =>
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    _notifications.Clear();
                    UnreadCount = 0;
                    OnPropertyChanged(nameof(HasUnreadNotifications));
                });
            });
        }

        /// <summary>
        /// Obtient les notifications par type
        /// </summary>
        /// <param name="type">Type de notification</param>
        /// <returns>Liste des notifications du type spécifié</returns>
        public List<SystemNotification> GetNotificationsByType(NotificationType type)
        {
            return _notifications.Where(n => n.Type == type).ToList();
        }

        /// <summary>
        /// Obtient les notifications par niveau de priorité
        /// </summary>
        /// <param name="priority">Niveau de priorité</param>
        /// <returns>Liste des notifications du niveau spécifié</returns>
        public List<SystemNotification> GetNotificationsByPriority(NotificationPriority priority)
        {
            return _notifications.Where(n => n.Priority == priority).ToList();
        }

        /// <summary>
        /// S'abonne aux événements système pour créer automatiquement des notifications
        /// </summary>
        private void SubscribeToSystemEvents()
        {
            // Événements de stock faible
            _eventManager.Subscribe<LowStockAlertEvent>(async (eventData) =>
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.StockAlert,
                    Priority = eventData.Severity == StockAlertSeverity.Critical ? 
                              NotificationPriority.High : NotificationPriority.Medium,
                    Title = "Alerte de stock",
                    Message = $"Stock faible pour {eventData.ProductName} (SKU: {eventData.ProductSKU}). " +
                             $"Stock actuel: {eventData.CurrentStock}, Seuil: {eventData.Threshold}",
                    RelatedEntityId = eventData.ProductSKU,
                    RelatedEntityType = "Product"
                };
                
                await AddNotificationAsync(notification);
            });

            // Événements d'évaluation client faible
            _eventManager.Subscribe<LowCustomerRatingEvent>(async (eventData) =>
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.CustomerAlert,
                    Priority = NotificationPriority.High,
                    Title = "Évaluation client faible",
                    Message = $"Le client {eventData.CustomerName} a donné une évaluation de {eventData.Rating}/5. " +
                             "Une intervention du service client est recommandée.",
                    RelatedEntityId = eventData.CustomerId,
                    RelatedEntityType = "Customer"
                };
                
                await AddNotificationAsync(notification);
            });

            // Événements de changement de statut client
            _eventManager.Subscribe<CustomerStatusChangedEvent>(async (eventData) =>
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.CustomerUpdate,
                    Priority = NotificationPriority.Low,
                    Title = "Changement de statut client",
                    Message = $"Le statut du client a changé de {eventData.PreviousStatus} à {eventData.NewStatus}",
                    RelatedEntityId = eventData.CustomerId,
                    RelatedEntityType = "Customer"
                };
                
                await AddNotificationAsync(notification);
            });

            // Événements de vente
            _eventManager.Subscribe<SaleProcessedEvent>(async (eventData) =>
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.SaleUpdate,
                    Priority = NotificationPriority.Low,
                    Title = "Vente traitée",
                    Message = $"Vente de {eventData.TotalAmount:C} traitée avec succès. Facture: {eventData.InvoiceNumber}",
                    RelatedEntityId = eventData.SaleId,
                    RelatedEntityType = "Sale"
                };
                
                await AddNotificationAsync(notification);
            });

            // Événements de paiement
            _eventManager.Subscribe<PaymentProcessedEvent>(async (eventData) =>
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.PaymentUpdate,
                    Priority = NotificationPriority.Low,
                    Title = eventData.IsFullPayment ? "Paiement complet reçu" : "Paiement partiel reçu",
                    Message = $"Paiement de {eventData.Amount:C} reçu pour la facture {eventData.InvoiceNumber}",
                    RelatedEntityId = eventData.PaymentId,
                    RelatedEntityType = "Payment"
                };
                
                await AddNotificationAsync(notification);
            });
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
    /// Interface pour le service de notifications
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Collection des notifications
        /// </summary>
        ObservableCollection<SystemNotification> Notifications { get; }

        /// <summary>
        /// Nombre de notifications non lues
        /// </summary>
        int UnreadCount { get; }

        /// <summary>
        /// Indique s'il y a des notifications non lues
        /// </summary>
        bool HasUnreadNotifications { get; }

        /// <summary>
        /// Ajoute une notification
        /// </summary>
        Task AddNotificationAsync(SystemNotification notification);

        /// <summary>
        /// Marque une notification comme lue
        /// </summary>
        Task MarkAsReadAsync(string notificationId);

        /// <summary>
        /// Marque toutes les notifications comme lues
        /// </summary>
        Task MarkAllAsReadAsync();

        /// <summary>
        /// Supprime une notification
        /// </summary>
        Task RemoveNotificationAsync(string notificationId);

        /// <summary>
        /// Vide toutes les notifications
        /// </summary>
        Task ClearAllNotificationsAsync();

        /// <summary>
        /// Obtient les notifications par type
        /// </summary>
        List<SystemNotification> GetNotificationsByType(NotificationType type);

        /// <summary>
        /// Obtient les notifications par priorité
        /// </summary>
        List<SystemNotification> GetNotificationsByPriority(NotificationPriority priority);
    }
}