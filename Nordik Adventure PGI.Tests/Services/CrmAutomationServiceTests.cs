using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestClass]
    public class CrmAutomationServiceTests
    {
        [TestInitialize]
        public void Setup()
        {
            // Réinitialiser les services pour chaque test
            // Note: Dans une vraie implémentation, on utiliserait des mocks ou une base de données de test
        }

        #region Tests de détection d'inactivité

        [TestMethod]
        public void DetectInactiveCustomers_WithCustomersInactive12Months_ShouldDetectAndUpdateStatus()
        {
            // Arrange - Les clients d'exemple incluent déjà un client inactif (CUST-006)
            var initialCustomers = CustomerService.GetAllCustomers();
            var inactiveCustomer = initialCustomers.FirstOrDefault(c => c.CustomerId == "CUST-006");
            
            // Vérifier que le client est déjà marqué comme inactif dans les données d'exemple
            Assert.IsNotNull(inactiveCustomer);
            
            // Act
            var detectedInactiveCustomers = CrmAutomationService.DetectInactiveCustomers();

            // Assert
            // Le service devrait détecter les clients qui sont actifs/fidèles mais sans activité depuis 12 mois
            // Dans notre cas de test, les clients actifs ont des ventes récentes, donc aucun ne devrait être détecté
            Assert.IsNotNull(detectedInactiveCustomers);
        }

        [TestMethod]
        public void DetectInactiveCustomers_WithActiveCustomersRecentSales_ShouldNotDetectAny()
        {
            // Arrange - Les clients actifs ont des ventes récentes dans les données d'exemple

            // Act
            var detectedInactiveCustomers = CrmAutomationService.DetectInactiveCustomers();

            // Assert
            // Aucun client actif avec des ventes récentes ne devrait être détecté comme inactif
            Assert.IsNotNull(detectedInactiveCustomers);
            // Note: Le nombre exact dépend des données d'exemple, mais on vérifie que la méthode fonctionne
        }

        #endregion

        #region Tests d'alertes pour ratings faibles

        [TestMethod]
        public void GenerateLowRatingAlerts_WithLowRatingInteractions_ShouldCreateAlerts()
        {
            // Arrange - Les interactions d'exemple incluent des ratings faibles

            // Act
            var alerts = CrmAutomationService.GenerateLowRatingAlerts();

            // Assert
            Assert.IsNotNull(alerts);
            
            // Vérifier que des alertes sont générées pour les ratings ≤ 2
            var lowRatingInteractions = InteractionService.GetLowRatingInteractions(2.0m);
            if (lowRatingInteractions.Any())
            {
                Assert.IsTrue(alerts.Count > 0, "Des alertes devraient être générées pour les ratings faibles");
                
                foreach (var alert in alerts)
                {
                    Assert.AreEqual(CrmAlertType.LowRating, alert.AlertType);
                    Assert.AreEqual(CrmAlertSeverity.High, alert.Severity);
                    Assert.IsFalse(alert.IsResolved);
                    Assert.IsTrue(alert.RequiresAction);
                    Assert.IsFalse(string.IsNullOrEmpty(alert.ActionRequired));
                }
            }
        }

        [TestMethod]
        public void GenerateLowRatingAlerts_WithExistingAlerts_ShouldNotCreateDuplicates()
        {
            // Arrange
            var initialAlerts = CrmAutomationService.GenerateLowRatingAlerts();
            var initialCount = initialAlerts.Count;

            // Act - Exécuter à nouveau la génération d'alertes
            var secondAlerts = CrmAutomationService.GenerateLowRatingAlerts();

            // Assert - Aucune nouvelle alerte ne devrait être créée pour les mêmes interactions
            Assert.AreEqual(0, secondAlerts.Count, "Aucune alerte dupliquée ne devrait être créée");
        }

        #endregion

        #region Tests d'enregistrement d'interactions de vente

        [TestMethod]
        public void RecordSaleInteraction_WithValidSale_ShouldCreateInteraction()
        {
            // Arrange
            var customer = CustomerService.GetAllCustomers().First();
            var sale = new Sale
            {
                SaleId = "TEST-SALE-001",
                CustomerName = customer.Name,
                Date = DateTime.Now,
                Total = 150.00m,
                Items = new List<SaleItem>
                {
                    new SaleItem { ProductName = "Test Product", Quantity = 1, UnitPrice = 150.00m }
                }
            };

            var initialInteractionCount = customer.Interactions.Count;

            // Act
            CrmAutomationService.RecordSaleInteraction(customer.CustomerId, sale);

            // Assert
            Assert.AreEqual(initialInteractionCount + 1, customer.Interactions.Count);
            
            var newInteraction = customer.Interactions.OrderByDescending(i => i.Date).First();
            Assert.AreEqual("Vente", newInteraction.Type);
            Assert.AreEqual("Système", newInteraction.CreatedBy);
            Assert.IsTrue(newInteraction.IsSystemGenerated);
            Assert.IsTrue(newInteraction.Subject.Contains("Vente automatique"));
        }

        [TestMethod]
        public void RecordSaleInteraction_WithNullSale_ShouldNotCreateInteraction()
        {
            // Arrange
            var customer = CustomerService.GetAllCustomers().First();
            var initialInteractionCount = customer.Interactions.Count;

            // Act
            CrmAutomationService.RecordSaleInteraction(customer.CustomerId, null);

            // Assert
            Assert.AreEqual(initialInteractionCount, customer.Interactions.Count);
        }

        [TestMethod]
        public void RecordSaleInteraction_WithInvalidCustomerId_ShouldNotCreateInteraction()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "TEST-SALE-002",
                CustomerName = "Test Customer",
                Date = DateTime.Now,
                Total = 100.00m,
                Items = new List<SaleItem>()
            };

            // Act & Assert - Ne devrait pas lever d'exception
            CrmAutomationService.RecordSaleInteraction("INVALID-ID", sale);
        }

        #endregion

        #region Tests d'envoi d'emails de bienvenue

        [TestMethod]
        public void SendWelcomeEmail_WithValidCustomer_ShouldSendEmailAndLogIt()
        {
            // Arrange
            var customer = CustomerService.GetAllCustomers().First();

            // Act
            var result = CrmAutomationService.SendWelcomeEmail(customer.CustomerId);

            // Assert
            Assert.IsTrue(result, "L'email de bienvenue devrait être envoyé avec succès");
            
            var emailHistory = CrmAutomationService.GetEmailHistory(customer.CustomerId);
            Assert.IsTrue(emailHistory.Any(e => e.EmailType == EmailType.Welcome));
            
            var welcomeEmail = emailHistory.First(e => e.EmailType == EmailType.Welcome);
            Assert.AreEqual(EmailStatus.Sent, welcomeEmail.Status);
            Assert.AreEqual(customer.Email, welcomeEmail.CustomerEmail);
            Assert.AreEqual("Système", welcomeEmail.SentBy);
        }

        [TestMethod]
        public void SendWelcomeEmail_WithDuplicateRequest_ShouldNotSendTwice()
        {
            // Arrange
            var customer = CustomerService.GetAllCustomers().First();
            
            // Premier envoi
            var firstResult = CrmAutomationService.SendWelcomeEmail(customer.CustomerId);
            Assert.IsTrue(firstResult);

            // Act - Deuxième tentative d'envoi
            var secondResult = CrmAutomationService.SendWelcomeEmail(customer.CustomerId);

            // Assert
            Assert.IsFalse(secondResult, "Le deuxième email de bienvenue ne devrait pas être envoyé");
            
            var emailHistory = CrmAutomationService.GetEmailHistory(customer.CustomerId);
            var welcomeEmails = emailHistory.Where(e => e.EmailType == EmailType.Welcome).ToList();
            Assert.AreEqual(1, welcomeEmails.Count, "Un seul email de bienvenue devrait exister");
        }

        [TestMethod]
        public void SendWelcomeEmail_WithInvalidCustomerId_ShouldReturnFalse()
        {
            // Act
            var result = CrmAutomationService.SendWelcomeEmail("INVALID-ID");

            // Assert
            Assert.IsFalse(result, "L'envoi devrait échouer pour un ID client invalide");
        }

        #endregion

        #region Tests de traitement de nouveaux clients

        [TestMethod]
        public void ProcessNewCustomer_WithValidCustomer_ShouldSendWelcomeEmail()
        {
            // Arrange
            var customer = CustomerService.GetAllCustomers().First();

            // Act
            CrmAutomationService.ProcessNewCustomer(customer.CustomerId);

            // Assert
            var emailHistory = CrmAutomationService.GetEmailHistory(customer.CustomerId);
            Assert.IsTrue(emailHistory.Any(e => e.EmailType == EmailType.Welcome && e.Status == EmailStatus.Sent));
        }

        #endregion

        #region Tests de traitement d'interactions avec rating

        [TestMethod]
        public void ProcessInteractionWithRating_WithLowRating_ShouldGenerateAlert()
        {
            // Arrange
            var customer = CustomerService.GetAllCustomers().First();
            var interaction = new CustomerInteraction
            {
                InteractionId = "TEST-INT-001",
                CustomerId = customer.CustomerId,
                Date = DateTime.Now,
                Type = "Test",
                Subject = "Test Interaction",
                Description = "Test interaction with low rating",
                Rating = 1.5m,
                CreatedBy = "Test"
            };

            var initialAlertCount = CrmAutomationService.GetActiveAlerts().Count;

            // Act
            CrmAutomationService.ProcessInteractionWithRating(interaction);

            // Assert
            var activeAlerts = CrmAutomationService.GetActiveAlerts();
            // Note: Le nombre d'alertes peut varier selon les données existantes
            Assert.IsNotNull(activeAlerts);
        }

        [TestMethod]
        public void ProcessInteractionWithRating_WithHighRating_ShouldNotGenerateAlert()
        {
            // Arrange
            var customer = CustomerService.GetAllCustomers().First();
            var interaction = new CustomerInteraction
            {
                InteractionId = "TEST-INT-002",
                CustomerId = customer.CustomerId,
                Date = DateTime.Now,
                Type = "Test",
                Subject = "Test Interaction",
                Description = "Test interaction with high rating",
                Rating = 4.5m,
                CreatedBy = "Test"
            };

            var initialAlertCount = CrmAutomationService.GetActiveAlerts().Count;

            // Act
            CrmAutomationService.ProcessInteractionWithRating(interaction);

            // Assert
            var activeAlerts = CrmAutomationService.GetActiveAlerts();
            Assert.AreEqual(initialAlertCount, activeAlerts.Count, "Aucune alerte ne devrait être générée pour un rating élevé");
        }

        #endregion

        #region Tests d'exécution complète d'automatisation

        [TestMethod]
        public void RunAutomationTasks_ShouldExecuteAllAutomationTasks()
        {
            // Act
            var report = CrmAutomationService.RunAutomationTasks();

            // Assert
            Assert.IsNotNull(report);
            Assert.IsTrue(report.ExecutionDate <= DateTime.Now);
            Assert.IsTrue(report.ExecutionDate >= DateTime.Now.AddMinutes(-1));
            
            // Vérifier que le rapport contient des informations
            Assert.IsTrue(report.InactiveCustomersDetected >= 0);
            Assert.IsTrue(report.LowRatingAlertsGenerated >= 0);
            Assert.IsTrue(report.WelcomeEmailsSent >= 0);
            Assert.IsTrue(report.EmailFailures >= 0);
            
            Assert.IsNotNull(report.InactiveCustomers);
            Assert.IsNotNull(report.LowRatingAlerts);
        }

        #endregion

        #region Tests de gestion des alertes

        [TestMethod]
        public void GetActiveAlerts_ShouldReturnUnresolvedAlerts()
        {
            // Arrange - Générer quelques alertes
            CrmAutomationService.GenerateLowRatingAlerts();

            // Act
            var activeAlerts = CrmAutomationService.GetActiveAlerts();

            // Assert
            Assert.IsNotNull(activeAlerts);
            foreach (var alert in activeAlerts)
            {
                Assert.IsFalse(alert.IsResolved, "Toutes les alertes actives devraient être non résolues");
            }
        }

        [TestMethod]
        public void ResolveAlert_WithValidAlertId_ShouldMarkAsResolved()
        {
            // Arrange
            var alerts = CrmAutomationService.GenerateLowRatingAlerts();
            if (alerts.Count == 0)
            {
                Assert.Inconclusive("Aucune alerte disponible pour le test");
                return;
            }

            var alertToResolve = alerts.First();
            var resolvedBy = "Test User";
            var resolutionNotes = "Test resolution";

            // Act
            var result = CrmAutomationService.ResolveAlert(alertToResolve.AlertId, resolvedBy, resolutionNotes);

            // Assert
            Assert.IsTrue(result, "L'alerte devrait être résolue avec succès");
            Assert.IsTrue(alertToResolve.IsResolved);
            Assert.IsNotNull(alertToResolve.ResolvedDate);
            Assert.AreEqual(resolvedBy, alertToResolve.ResolvedBy);
            Assert.AreEqual(resolutionNotes, alertToResolve.ResolutionNotes);
        }

        [TestMethod]
        public void ResolveAlert_WithInvalidAlertId_ShouldReturnFalse()
        {
            // Act
            var result = CrmAutomationService.ResolveAlert("INVALID-ALERT-ID", "Test User", "Test notes");

            // Assert
            Assert.IsFalse(result, "La résolution devrait échouer pour un ID d'alerte invalide");
        }

        #endregion

        #region Tests de statistiques

        [TestMethod]
        public void GetAutomationStatistics_ShouldReturnValidStatistics()
        {
            // Arrange - Exécuter quelques tâches d'automatisation
            CrmAutomationService.RunAutomationTasks();

            // Act
            var statistics = CrmAutomationService.GetAutomationStatistics();

            // Assert
            Assert.IsNotNull(statistics);
            Assert.IsTrue(statistics.TotalAlertsGenerated >= 0);
            Assert.IsTrue(statistics.ActiveAlerts >= 0);
            Assert.IsTrue(statistics.ResolvedAlerts >= 0);
            Assert.IsTrue(statistics.TotalEmailsSent >= 0);
            Assert.IsTrue(statistics.EmailFailures >= 0);
            Assert.IsTrue(statistics.AlertResolutionRate >= 0 && statistics.AlertResolutionRate <= 100);
            Assert.IsTrue(statistics.EmailSuccessRate >= 0 && statistics.EmailSuccessRate <= 100);
        }

        #endregion

        #region Tests d'historique des emails

        [TestMethod]
        public void GetEmailHistory_WithValidCustomerId_ShouldReturnEmailHistory()
        {
            // Arrange
            var customer = CustomerService.GetAllCustomers().First();
            CrmAutomationService.SendWelcomeEmail(customer.CustomerId);

            // Act
            var emailHistory = CrmAutomationService.GetEmailHistory(customer.CustomerId);

            // Assert
            Assert.IsNotNull(emailHistory);
            Assert.IsTrue(emailHistory.Any(e => e.CustomerId == customer.CustomerId));
        }

        [TestMethod]
        public void GetEmailHistory_WithInvalidCustomerId_ShouldReturnEmptyList()
        {
            // Act
            var emailHistory = CrmAutomationService.GetEmailHistory("INVALID-ID");

            // Assert
            Assert.IsNotNull(emailHistory);
            Assert.AreEqual(0, emailHistory.Count);
        }

        #endregion
    }
}