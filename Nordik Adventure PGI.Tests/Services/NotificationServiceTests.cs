using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestClass]
    public class NotificationServiceTests
    {
        private SystemEventManager _eventManager;
        private NotificationService _notificationService;

        [TestInitialize]
        public void Setup()
        {
            _eventManager = new SystemEventManager();
            _notificationService = new NotificationService(_eventManager);
        }

        [TestMethod]
        public async Task AddNotificationAsync_WithValidNotification_ShouldAddToCollection()
        {
            // Arrange
            var notification = new SystemNotification
            {
                Type = NotificationType.Info,
                Priority = NotificationPriority.Low,
                Title = "Test Notification",
                Message = "This is a test notification"
            };

            // Act
            await _notificationService.AddNotificationAsync(notification);

            // Assert
            Assert.AreEqual(1, _notificationService.Notifications.Count);
            Assert.AreEqual(1, _notificationService.UnreadCount);
            Assert.IsTrue(_notificationService.HasUnreadNotifications);
            Assert.AreEqual("Test Notification", _notificationService.Notifications[0].Title);
        }

        [TestMethod]
        public async Task MarkAsReadAsync_WithValidId_ShouldMarkAsRead()
        {
            // Arrange
            var notification = new SystemNotification
            {
                Type = NotificationType.Info,
                Priority = NotificationPriority.Low,
                Title = "Test Notification",
                Message = "This is a test notification"
            };

            await _notificationService.AddNotificationAsync(notification);
            var notificationId = _notificationService.Notifications[0].NotificationId;

            // Act
            await _notificationService.MarkAsReadAsync(notificationId);

            // Assert
            Assert.IsTrue(_notificationService.Notifications[0].IsRead);
            Assert.AreEqual(0, _notificationService.UnreadCount);
            Assert.IsFalse(_notificationService.HasUnreadNotifications);
        }

        [TestMethod]
        public async Task MarkAllAsReadAsync_WithMultipleNotifications_ShouldMarkAllAsRead()
        {
            // Arrange
            for (int i = 0; i < 5; i++)
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.Info,
                    Priority = NotificationPriority.Low,
                    Title = $"Test Notification {i}",
                    Message = $"This is test notification {i}"
                };
                await _notificationService.AddNotificationAsync(notification);
            }

            // Act
            await _notificationService.MarkAllAsReadAsync();

            // Assert
            Assert.AreEqual(5, _notificationService.Notifications.Count);
            Assert.AreEqual(0, _notificationService.UnreadCount);
            Assert.IsFalse(_notificationService.HasUnreadNotifications);
            Assert.IsTrue(_notificationService.Notifications.All(n => n.IsRead));
        }

        [TestMethod]
        public async Task RemoveNotificationAsync_WithValidId_ShouldRemoveFromCollection()
        {
            // Arrange
            var notification = new SystemNotification
            {
                Type = NotificationType.Info,
                Priority = NotificationPriority.Low,
                Title = "Test Notification",
                Message = "This is a test notification"
            };

            await _notificationService.AddNotificationAsync(notification);
            var notificationId = _notificationService.Notifications[0].NotificationId;

            // Act
            await _notificationService.RemoveNotificationAsync(notificationId);

            // Assert
            Assert.AreEqual(0, _notificationService.Notifications.Count);
            Assert.AreEqual(0, _notificationService.UnreadCount);
            Assert.IsFalse(_notificationService.HasUnreadNotifications);
        }

        [TestMethod]
        public async Task ClearAllNotificationsAsync_ShouldRemoveAllNotifications()
        {
            // Arrange
            for (int i = 0; i < 3; i++)
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.Info,
                    Priority = NotificationPriority.Low,
                    Title = $"Test Notification {i}",
                    Message = $"This is test notification {i}"
                };
                await _notificationService.AddNotificationAsync(notification);
            }

            // Act
            await _notificationService.ClearAllNotificationsAsync();

            // Assert
            Assert.AreEqual(0, _notificationService.Notifications.Count);
            Assert.AreEqual(0, _notificationService.UnreadCount);
            Assert.IsFalse(_notificationService.HasUnreadNotifications);
        }

        [TestMethod]
        public void GetNotificationsByType_ShouldReturnCorrectNotifications()
        {
            // Arrange
            var infoNotification = new SystemNotification
            {
                Type = NotificationType.Info,
                Title = "Info Notification"
            };

            var warningNotification = new SystemNotification
            {
                Type = NotificationType.Warning,
                Title = "Warning Notification"
            };

            var errorNotification = new SystemNotification
            {
                Type = NotificationType.Error,
                Title = "Error Notification"
            };

            _notificationService.AddNotificationAsync(infoNotification).Wait();
            _notificationService.AddNotificationAsync(warningNotification).Wait();
            _notificationService.AddNotificationAsync(errorNotification).Wait();

            // Act
            var infoNotifications = _notificationService.GetNotificationsByType(NotificationType.Info);
            var warningNotifications = _notificationService.GetNotificationsByType(NotificationType.Warning);

            // Assert
            Assert.AreEqual(1, infoNotifications.Count);
            Assert.AreEqual(1, warningNotifications.Count);
            Assert.AreEqual("Info Notification", infoNotifications[0].Title);
            Assert.AreEqual("Warning Notification", warningNotifications[0].Title);
        }

        [TestMethod]
        public void GetNotificationsByPriority_ShouldReturnCorrectNotifications()
        {
            // Arrange
            var lowPriorityNotification = new SystemNotification
            {
                Priority = NotificationPriority.Low,
                Title = "Low Priority"
            };

            var highPriorityNotification = new SystemNotification
            {
                Priority = NotificationPriority.High,
                Title = "High Priority"
            };

            _notificationService.AddNotificationAsync(lowPriorityNotification).Wait();
            _notificationService.AddNotificationAsync(highPriorityNotification).Wait();

            // Act
            var lowPriorityNotifications = _notificationService.GetNotificationsByPriority(NotificationPriority.Low);
            var highPriorityNotifications = _notificationService.GetNotificationsByPriority(NotificationPriority.High);

            // Assert
            Assert.AreEqual(1, lowPriorityNotifications.Count);
            Assert.AreEqual(1, highPriorityNotifications.Count);
            Assert.AreEqual("Low Priority", lowPriorityNotifications[0].Title);
            Assert.AreEqual("High Priority", highPriorityNotifications[0].Title);
        }

        [TestMethod]
        public async Task LowStockAlertEvent_ShouldCreateNotification()
        {
            // Arrange
            var lowStockEvent = new LowStockAlertEvent
            {
                ProductSKU = "PROD-001",
                ProductName = "Test Product",
                CurrentStock = 2,
                Threshold = 5,
                Severity = StockAlertSeverity.Warning,
                AlertId = "ALERT-001"
            };

            // Act
            await _eventManager.PublishEventAsync(lowStockEvent);
            await Task.Delay(100); // Attendre que l'événement soit traité

            // Assert
            Assert.AreEqual(1, _notificationService.Notifications.Count);
            var notification = _notificationService.Notifications[0];
            Assert.AreEqual(NotificationType.StockAlert, notification.Type);
            Assert.AreEqual(NotificationPriority.Medium, notification.Priority);
            Assert.AreEqual("Alerte de stock", notification.Title);
            Assert.IsTrue(notification.Message.Contains("Test Product"));
            Assert.IsTrue(notification.Message.Contains("PROD-001"));
        }

        [TestMethod]
        public async Task LowCustomerRatingEvent_ShouldCreateHighPriorityNotification()
        {
            // Arrange
            var lowRatingEvent = new LowCustomerRatingEvent
            {
                CustomerId = "CUST-001",
                CustomerName = "Jean Dupont",
                InteractionId = "INT-001",
                Rating = 1.5m,
                Notes = "Service très décevant"
            };

            // Act
            await _eventManager.PublishEventAsync(lowRatingEvent);
            await Task.Delay(100); // Attendre que l'événement soit traité

            // Assert
            Assert.AreEqual(1, _notificationService.Notifications.Count);
            var notification = _notificationService.Notifications[0];
            Assert.AreEqual(NotificationType.CustomerAlert, notification.Type);
            Assert.AreEqual(NotificationPriority.High, notification.Priority);
            Assert.AreEqual("Évaluation client faible", notification.Title);
            Assert.IsTrue(notification.Message.Contains("Jean Dupont"));
            Assert.IsTrue(notification.Message.Contains("1,5"));
        }

        [TestMethod]
        public async Task SaleProcessedEvent_ShouldCreateLowPriorityNotification()
        {
            // Arrange
            var saleEvent = new SaleProcessedEvent
            {
                SaleId = "SALE-001",
                CustomerId = "CUST-001",
                InvoiceNumber = "F-2025-001",
                TotalAmount = 1500.00m
            };

            // Act
            await _eventManager.PublishEventAsync(saleEvent);
            await Task.Delay(100); // Attendre que l'événement soit traité

            // Assert
            Assert.AreEqual(1, _notificationService.Notifications.Count);
            var notification = _notificationService.Notifications[0];
            Assert.AreEqual(NotificationType.SaleUpdate, notification.Type);
            Assert.AreEqual(NotificationPriority.Low, notification.Priority);
            Assert.AreEqual("Vente traitée", notification.Title);
            Assert.IsTrue(notification.Message.Contains("1 500,00"));
            Assert.IsTrue(notification.Message.Contains("F-2025-001"));
        }

        [TestMethod]
        public async Task PaymentProcessedEvent_ShouldCreateAppropriateNotification()
        {
            // Arrange
            var paymentEvent = new PaymentProcessedEvent
            {
                PaymentId = "PAY-001",
                InvoiceNumber = "F-2025-001",
                Amount = 1500.00m,
                PaymentMethod = "Carte de crédit",
                Reference = "REF-001",
                IsFullPayment = true
            };

            // Act
            await _eventManager.PublishEventAsync(paymentEvent);
            await Task.Delay(100); // Attendre que l'événement soit traité

            // Assert
            Assert.AreEqual(1, _notificationService.Notifications.Count);
            var notification = _notificationService.Notifications[0];
            Assert.AreEqual(NotificationType.PaymentUpdate, notification.Type);
            Assert.AreEqual(NotificationPriority.Low, notification.Priority);
            Assert.AreEqual("Paiement complet reçu", notification.Title);
            Assert.IsTrue(notification.Message.Contains("1 500,00"));
            Assert.IsTrue(notification.Message.Contains("F-2025-001"));
        }

        [TestMethod]
        public async Task NotificationService_ShouldLimitNotificationCount()
        {
            // Arrange - Ajouter plus de 500 notifications
            for (int i = 0; i < 510; i++)
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.Info,
                    Priority = NotificationPriority.Low,
                    Title = $"Test Notification {i}",
                    Message = $"This is test notification {i}"
                };
                await _notificationService.AddNotificationAsync(notification);
            }

            // Assert
            Assert.AreEqual(500, _notificationService.Notifications.Count);
            // Les plus récentes doivent être conservées
            Assert.AreEqual("Test Notification 509", _notificationService.Notifications[0].Title);
            Assert.AreEqual("Test Notification 10", _notificationService.Notifications[499].Title);
        }

        [TestMethod]
        public async Task NotificationService_ShouldMaintainUnreadCountCorrectly()
        {
            // Arrange
            for (int i = 0; i < 5; i++)
            {
                var notification = new SystemNotification
                {
                    Type = NotificationType.Info,
                    Priority = NotificationPriority.Low,
                    Title = $"Test Notification {i}",
                    Message = $"This is test notification {i}"
                };
                await _notificationService.AddNotificationAsync(notification);
            }

            // Act & Assert - Marquer quelques notifications comme lues
            await _notificationService.MarkAsReadAsync(_notificationService.Notifications[0].NotificationId);
            Assert.AreEqual(4, _notificationService.UnreadCount);

            await _notificationService.MarkAsReadAsync(_notificationService.Notifications[1].NotificationId);
            Assert.AreEqual(3, _notificationService.UnreadCount);

            // Supprimer une notification non lue
            await _notificationService.RemoveNotificationAsync(_notificationService.Notifications[2].NotificationId);
            Assert.AreEqual(2, _notificationService.UnreadCount);
            Assert.AreEqual(4, _notificationService.Notifications.Count);
        }
    }
}