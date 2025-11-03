using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestClass]
    public class SystemEventManagerTests
    {
        private SystemEventManager _eventManager;
        private List<SystemEventBase> _receivedEvents;

        [TestInitialize]
        public void Setup()
        {
            _eventManager = new SystemEventManager();
            _receivedEvents = new List<SystemEventBase>();
        }

        [TestMethod]
        public async Task PublishEventAsync_WithValidEvent_ShouldAddToHistory()
        {
            // Arrange
            var saleEvent = new SaleProcessedEvent
            {
                SaleId = "SALE-001",
                CustomerId = "CUST-001",
                InvoiceNumber = "F-2025-001",
                TotalAmount = 1500.00m,
                Source = "TestModule",
                UserId = "USER-001"
            };

            // Act
            await _eventManager.PublishEventAsync(saleEvent);

            // Assert
            var history = _eventManager.GetEventHistory(10);
            Assert.AreEqual(1, history.Count);
            Assert.AreEqual(saleEvent.EventId, history[0].EventId);
            Assert.AreEqual("SALE-001", ((SaleProcessedEvent)history[0]).SaleId);
        }

        [TestMethod]
        public async Task Subscribe_WithAsyncHandler_ShouldReceiveEvent()
        {
            // Arrange
            var eventReceived = false;
            SaleProcessedEvent receivedEvent = null;

            _eventManager.Subscribe<SaleProcessedEvent>(async (eventData) =>
            {
                eventReceived = true;
                receivedEvent = eventData;
                await Task.CompletedTask;
            });

            var saleEvent = new SaleProcessedEvent
            {
                SaleId = "SALE-002",
                CustomerId = "CUST-002",
                TotalAmount = 2500.00m
            };

            // Act
            await _eventManager.PublishEventAsync(saleEvent);

            // Assert
            Assert.IsTrue(eventReceived);
            Assert.IsNotNull(receivedEvent);
            Assert.AreEqual("SALE-002", receivedEvent.SaleId);
            Assert.AreEqual(2500.00m, receivedEvent.TotalAmount);
        }

        [TestMethod]
        public async Task Subscribe_WithSyncHandler_ShouldReceiveEvent()
        {
            // Arrange
            var eventReceived = false;
            CustomerStatusChangedEvent receivedEvent = null;

            _eventManager.Subscribe<CustomerStatusChangedEvent>((eventData) =>
            {
                eventReceived = true;
                receivedEvent = eventData;
            });

            var statusEvent = new CustomerStatusChangedEvent
            {
                CustomerId = "CUST-003",
                PreviousStatus = CustomerStatus.Prospect,
                NewStatus = CustomerStatus.Actif,
                Reason = "Première commande",
                IsAutomatic = true
            };

            // Act
            await _eventManager.PublishEventAsync(statusEvent);

            // Assert
            Assert.IsTrue(eventReceived);
            Assert.IsNotNull(receivedEvent);
            Assert.AreEqual("CUST-003", receivedEvent.CustomerId);
            Assert.AreEqual(CustomerStatus.Actif, receivedEvent.NewStatus);
        }

        [TestMethod]
        public async Task PublishEventAsync_WithMultipleSubscribers_ShouldNotifyAll()
        {
            // Arrange
            var handler1Called = false;
            var handler2Called = false;
            var handler3Called = false;

            _eventManager.Subscribe<StockUpdatedEvent>((eventData) => { handler1Called = true; });
            _eventManager.Subscribe<StockUpdatedEvent>(async (eventData) => 
            { 
                handler2Called = true; 
                await Task.Delay(10); // Simuler un traitement asynchrone
            });
            _eventManager.Subscribe<StockUpdatedEvent>((eventData) => { handler3Called = true; });

            var stockEvent = new StockUpdatedEvent
            {
                ProductSKU = "PROD-001",
                PreviousQuantity = 10,
                NewQuantity = 5,
                MovementType = MovementType.OUT,
                Reason = "Vente"
            };

            // Act
            await _eventManager.PublishEventAsync(stockEvent);

            // Assert
            Assert.IsTrue(handler1Called);
            Assert.IsTrue(handler2Called);
            Assert.IsTrue(handler3Called);
        }

        [TestMethod]
        public async Task GetEventHistory_WithSpecificType_ShouldReturnOnlyThatType()
        {
            // Arrange
            var saleEvent = new SaleProcessedEvent { SaleId = "SALE-001" };
            var stockEvent = new StockUpdatedEvent { ProductSKU = "PROD-001" };
            var customerEvent = new CustomerStatusChangedEvent { CustomerId = "CUST-001" };

            await _eventManager.PublishEventAsync(saleEvent);
            await _eventManager.PublishEventAsync(stockEvent);
            await _eventManager.PublishEventAsync(customerEvent);

            // Act
            var saleEvents = _eventManager.GetEventHistory<SaleProcessedEvent>(10);
            var stockEvents = _eventManager.GetEventHistory<StockUpdatedEvent>(10);

            // Assert
            Assert.AreEqual(1, saleEvents.Count);
            Assert.AreEqual(1, stockEvents.Count);
            Assert.AreEqual("SALE-001", saleEvents[0].SaleId);
            Assert.AreEqual("PROD-001", stockEvents[0].ProductSKU);
        }

        [TestMethod]
        public async Task GetEventHistory_WithLimit_ShouldRespectLimit()
        {
            // Arrange
            for (int i = 0; i < 15; i++)
            {
                var saleEvent = new SaleProcessedEvent { SaleId = $"SALE-{i:D3}" };
                await _eventManager.PublishEventAsync(saleEvent);
            }

            // Act
            var recentEvents = _eventManager.GetEventHistory(10);
            var allEvents = _eventManager.GetEventHistory(20);

            // Assert
            Assert.AreEqual(10, recentEvents.Count);
            Assert.AreEqual(15, allEvents.Count);
        }

        [TestMethod]
        public void ClearEventHistory_ShouldRemoveAllEvents()
        {
            // Arrange
            var saleEvent = new SaleProcessedEvent { SaleId = "SALE-001" };
            _eventManager.PublishEventAsync(saleEvent).Wait();

            // Act
            _eventManager.ClearEventHistory();

            // Assert
            var history = _eventManager.GetEventHistory(10);
            Assert.AreEqual(0, history.Count);
        }

        [TestMethod]
        public async Task PublishEventAsync_WithHandlerException_ShouldNotStopOtherHandlers()
        {
            // Arrange
            var handler1Called = false;
            var handler2Called = false;
            var handler3Called = false;

            _eventManager.Subscribe<LowStockAlertEvent>((eventData) => { handler1Called = true; });
            _eventManager.Subscribe<LowStockAlertEvent>((eventData) => 
            { 
                throw new Exception("Handler error"); // Ce gestionnaire lève une exception
            });
            _eventManager.Subscribe<LowStockAlertEvent>((eventData) => { handler3Called = true; });

            var alertEvent = new LowStockAlertEvent
            {
                ProductSKU = "PROD-001",
                ProductName = "Test Product",
                CurrentStock = 2,
                Threshold = 5,
                Severity = StockAlertSeverity.Warning
            };

            // Act
            await _eventManager.PublishEventAsync(alertEvent);

            // Assert
            Assert.IsTrue(handler1Called);
            Assert.IsTrue(handler3Called);
            // handler2Called reste false car il a levé une exception, mais les autres ont été exécutés
        }

        [TestMethod]
        public async Task OnEventPublished_ShouldBeTriggeredForAllEvents()
        {
            // Arrange
            var publishedEvents = new List<SystemEventBase>();
            _eventManager.OnEventPublished += (eventData) => publishedEvents.Add(eventData);

            var saleEvent = new SaleProcessedEvent { SaleId = "SALE-001" };
            var stockEvent = new StockUpdatedEvent { ProductSKU = "PROD-001" };

            // Act
            await _eventManager.PublishEventAsync(saleEvent);
            await _eventManager.PublishEventAsync(stockEvent);

            // Assert
            Assert.AreEqual(2, publishedEvents.Count);
            Assert.IsInstanceOfType(publishedEvents[0], typeof(SaleProcessedEvent));
            Assert.IsInstanceOfType(publishedEvents[1], typeof(StockUpdatedEvent));
        }

        [TestMethod]
        public async Task EventHistory_ShouldMaintainChronologicalOrder()
        {
            // Arrange
            var events = new List<SaleProcessedEvent>();
            for (int i = 0; i < 5; i++)
            {
                var saleEvent = new SaleProcessedEvent 
                { 
                    SaleId = $"SALE-{i:D3}",
                    Timestamp = DateTime.Now.AddMinutes(i) // Chaque événement a un timestamp différent
                };
                events.Add(saleEvent);
                await _eventManager.PublishEventAsync(saleEvent);
                await Task.Delay(1); // Petit délai pour s'assurer que les timestamps sont différents
            }

            // Act
            var history = _eventManager.GetEventHistory<SaleProcessedEvent>(10);

            // Assert
            Assert.AreEqual(5, history.Count);
            for (int i = 0; i < 4; i++)
            {
                Assert.IsTrue(history[i].Timestamp <= history[i + 1].Timestamp, 
                    "Les événements doivent être dans l'ordre chronologique");
            }
        }

        [TestMethod]
        public async Task EventManager_ShouldHandleConcurrentPublishing()
        {
            // Arrange
            var receivedEvents = new List<SaleProcessedEvent>();
            var lockObject = new object();

            _eventManager.Subscribe<SaleProcessedEvent>((eventData) =>
            {
                lock (lockObject)
                {
                    receivedEvents.Add(eventData);
                }
            });

            // Act - Publier plusieurs événements en parallèle
            var tasks = new List<Task>();
            for (int i = 0; i < 10; i++)
            {
                var saleEvent = new SaleProcessedEvent { SaleId = $"SALE-{i:D3}" };
                tasks.Add(_eventManager.PublishEventAsync(saleEvent));
            }

            await Task.WhenAll(tasks);

            // Assert
            Assert.AreEqual(10, receivedEvents.Count);
            var history = _eventManager.GetEventHistory(20);
            Assert.AreEqual(10, history.Count);
        }
    }
}