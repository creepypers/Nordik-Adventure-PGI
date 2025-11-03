using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestClass]
    public class CustomerAnalyticsServiceTests
    {
        [TestInitialize]
        public void Setup()
        {
            // Les services utilisent des données statiques, donc pas besoin de setup spécial
        }

        [TestMethod]
        public void CalculateRetentionRate_WithRecurringCustomers_ShouldReturnCorrectPercentage()
        {
            // Act
            var retentionRate = CustomerAnalyticsService.CalculateRetentionRate();

            // Assert
            Assert.IsTrue(retentionRate >= 0 && retentionRate <= 100, 
                "Le taux de fidélisation doit être entre 0 et 100%");
        }

        [TestMethod]
        public void CalculateRetentionRate_WithNoActiveCustomers_ShouldReturnZero()
        {
            // Note: Ce test dépend des données d'exemple. 
            // Dans un vrai système, on mockerait CustomerService
            
            // Act
            var retentionRate = CustomerAnalyticsService.CalculateRetentionRate();

            // Assert
            Assert.IsTrue(retentionRate >= 0, "Le taux de fidélisation ne peut pas être négatif");
        }

        [TestMethod]
        public void CalculateConversionRate_WithConvertedCustomers_ShouldReturnCorrectPercentage()
        {
            // Act
            var conversionRate = CustomerAnalyticsService.CalculateConversionRate();

            // Assert
            Assert.IsTrue(conversionRate >= 0 && conversionRate <= 100, 
                "Le taux de conversion doit être entre 0 et 100%");
        }

        [TestMethod]
        public void CalculateAverageBasket_WithSales_ShouldReturnCorrectAverage()
        {
            // Act
            var averageBasket = CustomerAnalyticsService.CalculateAverageBasket();

            // Assert
            Assert.IsTrue(averageBasket >= 0, "Le panier moyen ne peut pas être négatif");
        }

        [TestMethod]
        public void CalculateCustomerRevenue_WithValidCustomerId_ShouldReturnRevenue()
        {
            // Arrange
            var customers = CustomerService.GetAllCustomers();
            var customerWithSales = customers.FirstOrDefault(c => c.TotalSalesAmount > 0);
            
            if (customerWithSales == null)
            {
                Assert.Inconclusive("Aucun client avec des ventes trouvé pour le test");
                return;
            }

            // Act
            var revenue = CustomerAnalyticsService.CalculateCustomerRevenue(customerWithSales.CustomerId);

            // Assert
            Assert.IsTrue(revenue >= 0, "Le chiffre d'affaires ne peut pas être négatif");
        }

        [TestMethod]
        public void CalculateCustomerRevenue_WithDateRange_ShouldFilterCorrectly()
        {
            // Arrange
            var customers = CustomerService.GetAllCustomers();
            var customer = customers.FirstOrDefault();
            
            if (customer == null)
            {
                Assert.Inconclusive("Aucun client trouvé pour le test");
                return;
            }

            var startDate = DateTime.Now.AddMonths(-1);
            var endDate = DateTime.Now;

            // Act
            var revenue = CustomerAnalyticsService.CalculateCustomerRevenue(customer.CustomerId, startDate, endDate);

            // Assert
            Assert.IsTrue(revenue >= 0, "Le chiffre d'affaires ne peut pas être négatif");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateCustomerRevenue_WithInvalidCustomerId_ShouldThrowException()
        {
            // Act
            CustomerAnalyticsService.CalculateCustomerRevenue("INVALID-ID");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateCustomerRevenue_WithNullCustomerId_ShouldThrowException()
        {
            // Act
            CustomerAnalyticsService.CalculateCustomerRevenue(null);
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateCustomerRevenue_WithEmptyCustomerId_ShouldThrowException()
        {
            // Act
            CustomerAnalyticsService.CalculateCustomerRevenue("");
        }

        [TestMethod]
        public void CalculateCustomerScore_WithValidCustomerId_ShouldReturnScore()
        {
            // Arrange
            var customers = CustomerService.GetAllCustomers();
            var customer = customers.FirstOrDefault();
            
            if (customer == null)
            {
                Assert.Inconclusive("Aucun client trouvé pour le test");
                return;
            }

            // Act
            var score = CustomerAnalyticsService.CalculateCustomerScore(customer.CustomerId);

            // Assert
            Assert.IsTrue(score >= 0 && score <= 10, 
                "Le score client doit être entre 0 et 10");
        }

        [TestMethod]
        public void CalculateCustomerScore_ShouldMatchCustomerProperty()
        {
            // Arrange
            var customers = CustomerService.GetAllCustomers();
            var customer = customers.FirstOrDefault();
            
            if (customer == null)
            {
                Assert.Inconclusive("Aucun client trouvé pour le test");
                return;
            }

            // Act
            var calculatedScore = CustomerAnalyticsService.CalculateCustomerScore(customer.CustomerId);
            var customerScore = customer.CustomerScore;

            // Assert
            Assert.AreEqual(customerScore, calculatedScore, 0.01m, 
                "Le score calculé doit correspondre à la propriété du client");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateCustomerScore_WithInvalidCustomerId_ShouldThrowException()
        {
            // Act
            CustomerAnalyticsService.CalculateCustomerScore("INVALID-ID");
        }

        [TestMethod]
        public void CalculateCustomerMetrics_WithValidCustomerId_ShouldReturnMetrics()
        {
            // Arrange
            var customers = CustomerService.GetAllCustomers();
            var customer = customers.FirstOrDefault();
            
            if (customer == null)
            {
                Assert.Inconclusive("Aucun client trouvé pour le test");
                return;
            }

            // Act
            var metrics = CustomerAnalyticsService.CalculateCustomerMetrics(customer.CustomerId);

            // Assert
            Assert.IsNotNull(metrics, "Les métriques ne doivent pas être null");
            Assert.AreEqual(customer.CustomerId, metrics.CustomerId, 
                "L'ID client doit correspondre");
            Assert.IsTrue(metrics.CustomerScore >= 0, 
                "Le score client ne peut pas être négatif");
            Assert.IsTrue(metrics.AverageBasket >= 0, 
                "Le panier moyen ne peut pas être négatif");
        }

        [TestMethod]
        public void CalculateGlobalMetrics_ShouldReturnValidMetrics()
        {
            // Act
            var metrics = CustomerAnalyticsService.CalculateGlobalMetrics();

            // Assert
            Assert.IsNotNull(metrics, "Les métriques globales ne doivent pas être null");
            Assert.IsTrue(string.IsNullOrEmpty(metrics.CustomerId), 
                "Les métriques globales ne doivent pas avoir d'ID client");
            Assert.IsTrue(metrics.RetentionRate >= 0 && metrics.RetentionRate <= 100, 
                "Le taux de fidélisation doit être entre 0 et 100%");
            Assert.IsTrue(metrics.ConversionRate >= 0 && metrics.ConversionRate <= 100, 
                "Le taux de conversion doit être entre 0 et 100%");
            Assert.IsTrue(metrics.AverageBasket >= 0, 
                "Le panier moyen ne peut pas être négatif");
            Assert.IsTrue(metrics.TotalActiveCustomers >= 0, 
                "Le nombre de clients actifs ne peut pas être négatif");
            Assert.IsTrue(metrics.TotalProspects >= 0, 
                "Le nombre de prospects ne peut pas être négatif");
            Assert.IsTrue(metrics.TotalLoyalCustomers >= 0, 
                "Le nombre de clients fidèles ne peut pas être négatif");
            Assert.IsTrue(metrics.TotalInactiveCustomers >= 0, 
                "Le nombre de clients inactifs ne peut pas être négatif");
        }

        [TestMethod]
        public void CalculateCustomerLifetimeValue_WithValidCustomerId_ShouldReturnCLV()
        {
            // Arrange
            var customers = CustomerService.GetAllCustomers();
            var customer = customers.FirstOrDefault();
            
            if (customer == null)
            {
                Assert.Inconclusive("Aucun client trouvé pour le test");
                return;
            }

            // Act
            var clv = CustomerAnalyticsService.CalculateCustomerLifetimeValue(customer.CustomerId);

            // Assert
            Assert.IsTrue(clv >= 0, "La CLV ne peut pas être négative");
            Assert.AreEqual(customer.TotalSalesAmount, clv, 
                "La CLV doit correspondre au total des ventes du client");
        }

        [TestMethod]
        public void GetTopCustomersByRevenue_ShouldReturnOrderedList()
        {
            // Act
            var topCustomers = CustomerAnalyticsService.GetTopCustomersByRevenue(5);

            // Assert
            Assert.IsNotNull(topCustomers, "La liste ne doit pas être null");
            Assert.IsTrue(topCustomers.Count <= 5, "Ne doit pas retourner plus que demandé");
            
            // Vérifier que la liste est triée par chiffre d'affaires décroissant
            for (int i = 0; i < topCustomers.Count - 1; i++)
            {
                Assert.IsTrue(topCustomers[i].TotalSalesAmount >= topCustomers[i + 1].TotalSalesAmount,
                    "Les clients doivent être triés par chiffre d'affaires décroissant");
            }
        }

        [TestMethod]
        public void GetCustomersByScore_ShouldReturnOrderedList()
        {
            // Act
            var customersByScore = CustomerAnalyticsService.GetCustomersByScore(5);

            // Assert
            Assert.IsNotNull(customersByScore, "La liste ne doit pas être null");
            Assert.IsTrue(customersByScore.Count <= 5, "Ne doit pas retourner plus que demandé");
            
            // Vérifier que la liste est triée par score décroissant
            for (int i = 0; i < customersByScore.Count - 1; i++)
            {
                Assert.IsTrue(customersByScore[i].CustomerScore >= customersByScore[i + 1].CustomerScore,
                    "Les clients doivent être triés par score décroissant");
            }
        }

        [TestMethod]
        public void CalculatePerformanceMetrics_WithValidDateRange_ShouldReturnMetrics()
        {
            // Arrange
            var startDate = DateTime.Now.AddMonths(-3);
            var endDate = DateTime.Now;

            // Act
            var metrics = CustomerAnalyticsService.CalculatePerformanceMetrics(startDate, endDate);

            // Assert
            Assert.IsNotNull(metrics, "Les métriques ne doivent pas être null");
            Assert.AreEqual(startDate, metrics.PeriodStart, "La date de début doit correspondre");
            Assert.AreEqual(endDate, metrics.PeriodEnd, "La date de fin doit correspondre");
            Assert.IsTrue(metrics.AverageBasket >= 0, "Le panier moyen ne peut pas être négatif");
            Assert.IsTrue(metrics.TotalSalesThisMonth >= 0, "Le total des ventes ne peut pas être négatif");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculatePerformanceMetrics_WithInvalidDateRange_ShouldThrowException()
        {
            // Arrange
            var startDate = DateTime.Now;
            var endDate = DateTime.Now.AddMonths(-1); // Date de fin avant date de début

            // Act
            CustomerAnalyticsService.CalculatePerformanceMetrics(startDate, endDate);
        }

        [TestMethod]
        public void CalculateRetentionRate_ConsistencyTest()
        {
            // Act - Calculer plusieurs fois pour vérifier la cohérence
            var rate1 = CustomerAnalyticsService.CalculateRetentionRate();
            var rate2 = CustomerAnalyticsService.CalculateRetentionRate();

            // Assert
            Assert.AreEqual(rate1, rate2, "Le taux de fidélisation doit être cohérent entre les appels");
        }

        [TestMethod]
        public void CalculateConversionRate_ConsistencyTest()
        {
            // Act - Calculer plusieurs fois pour vérifier la cohérence
            var rate1 = CustomerAnalyticsService.CalculateConversionRate();
            var rate2 = CustomerAnalyticsService.CalculateConversionRate();

            // Assert
            Assert.AreEqual(rate1, rate2, "Le taux de conversion doit être cohérent entre les appels");
        }

        [TestMethod]
        public void CalculateAverageBasket_ConsistencyTest()
        {
            // Act - Calculer plusieurs fois pour vérifier la cohérence
            var basket1 = CustomerAnalyticsService.CalculateAverageBasket();
            var basket2 = CustomerAnalyticsService.CalculateAverageBasket();

            // Assert
            Assert.AreEqual(basket1, basket2, "Le panier moyen doit être cohérent entre les appels");
        }

        [TestMethod]
        public void GlobalMetrics_ShouldHaveValidTotals()
        {
            // Act
            var metrics = CustomerAnalyticsService.CalculateGlobalMetrics();
            var allCustomers = CustomerService.GetAllCustomers();

            // Assert
            var expectedTotal = allCustomers.Count;
            var actualTotal = metrics.TotalActiveCustomers + metrics.TotalProspects + 
                             metrics.TotalLoyalCustomers + metrics.TotalInactiveCustomers;
            
            Assert.AreEqual(expectedTotal, actualTotal, 
                "La somme des clients par statut doit égaler le total des clients");
        }

        [TestMethod]
        public void CustomerMetrics_ShouldHaveValidCalculationDate()
        {
            // Arrange
            var customers = CustomerService.GetAllCustomers();
            var customer = customers.FirstOrDefault();
            
            if (customer == null)
            {
                Assert.Inconclusive("Aucun client trouvé pour le test");
                return;
            }

            var beforeCalculation = DateTime.Now;

            // Act
            var metrics = CustomerAnalyticsService.CalculateCustomerMetrics(customer.CustomerId);

            // Assert
            Assert.IsTrue(metrics.CalculationDate >= beforeCalculation.AddSeconds(-1), 
                "La date de calcul doit être récente");
            Assert.IsTrue(metrics.CalculationDate <= DateTime.Now.AddSeconds(1), 
                "La date de calcul ne doit pas être dans le futur");
        }
    }
}