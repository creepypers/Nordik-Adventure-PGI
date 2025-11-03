using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    /// <summary>
    /// Tests unitaires pour FinancialCalculationService
    /// Vérifie le respect des exigences 4.1, 4.2, 4.3, et 4.4
    /// </summary>
    [TestClass]
    public class FinancialCalculationServiceTests
    {
        #region Tests de calcul des taxes (Exigences 4.1)

        [TestMethod]
        public void CalculateTPS_WithValidAmount_ShouldReturn5Percent()
        {
            // Arrange
            decimal subtotal = 100.00m;
            decimal expectedTPS = 5.00m;

            // Act
            decimal actualTPS = FinancialCalculationService.CalculateTPS(subtotal);

            // Assert
            Assert.AreEqual(expectedTPS, actualTPS, "La TPS devrait être 5% du sous-total");
        }

        [TestMethod]
        public void CalculateTVQ_WithValidAmount_ShouldReturn9Point975Percent()
        {
            // Arrange
            decimal subtotal = 100.00m;
            decimal expectedTVQ = 9.98m; // 9.975% arrondi à 2 décimales

            // Act
            decimal actualTVQ = FinancialCalculationService.CalculateTVQ(subtotal);

            // Assert
            Assert.AreEqual(expectedTVQ, actualTVQ, "La TVQ devrait être 9.975% du sous-total");
        }

        [TestMethod]
        public void CalculateTPS_WithZeroAmount_ShouldReturnZero()
        {
            // Arrange
            decimal subtotal = 0.00m;

            // Act
            decimal actualTPS = FinancialCalculationService.CalculateTPS(subtotal);

            // Assert
            Assert.AreEqual(0.00m, actualTPS, "La TPS d'un montant zéro devrait être zéro");
        }

        [TestMethod]
        public void CalculateTVQ_WithZeroAmount_ShouldReturnZero()
        {
            // Arrange
            decimal subtotal = 0.00m;

            // Act
            decimal actualTVQ = FinancialCalculationService.CalculateTVQ(subtotal);

            // Assert
            Assert.AreEqual(0.00m, actualTVQ, "La TVQ d'un montant zéro devrait être zéro");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateTPS_WithNegativeAmount_ShouldThrowException()
        {
            // Arrange
            decimal subtotal = -50.00m;

            // Act
            FinancialCalculationService.CalculateTPS(subtotal);

            // Assert - Exception attendue
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateTVQ_WithNegativeAmount_ShouldThrowException()
        {
            // Arrange
            decimal subtotal = -50.00m;

            // Act
            FinancialCalculationService.CalculateTVQ(subtotal);

            // Assert - Exception attendue
        }

        [TestMethod]
        public void CalculateTPS_WithDecimalAmount_ShouldRoundCorrectly()
        {
            // Arrange
            decimal subtotal = 33.33m;
            decimal expectedTPS = 1.67m; // 33.33 * 0.05 = 1.6665, arrondi à 1.67

            // Act
            decimal actualTPS = FinancialCalculationService.CalculateTPS(subtotal);

            // Assert
            Assert.AreEqual(expectedTPS, actualTPS, "La TPS devrait être arrondie correctement à 2 décimales");
        }

        [TestMethod]
        public void CalculateTVQ_WithDecimalAmount_ShouldRoundCorrectly()
        {
            // Arrange
            decimal subtotal = 33.33m;
            decimal expectedTVQ = 3.32m; // 33.33 * 0.09975 = 3.324675, arrondi à 3.32

            // Act
            decimal actualTVQ = FinancialCalculationService.CalculateTVQ(subtotal);

            // Assert
            Assert.AreEqual(expectedTVQ, actualTVQ, "La TVQ devrait être arrondie correctement à 2 décimales");
        }

        #endregion

        #region Tests de calcul du total avec taxes (Exigence 4.2)

        [TestMethod]
        public void CalculateTotalWithTaxes_WithValidAmount_ShouldReturnSubtotalPlusTaxes()
        {
            // Arrange
            decimal subtotal = 100.00m;
            decimal expectedTPS = 5.00m;
            decimal expectedTVQ = 9.98m;
            decimal expectedTotal = 114.98m; // 100 + 5 + 9.98

            // Act
            decimal actualTotal = FinancialCalculationService.CalculateTotalWithTaxes(subtotal);

            // Assert
            Assert.AreEqual(expectedTotal, actualTotal, "Le total devrait être sous-total + TPS + TVQ");
        }

        [TestMethod]
        public void CalculateTotalWithTaxes_WithZeroAmount_ShouldReturnZero()
        {
            // Arrange
            decimal subtotal = 0.00m;

            // Act
            decimal actualTotal = FinancialCalculationService.CalculateTotalWithTaxes(subtotal);

            // Assert
            Assert.AreEqual(0.00m, actualTotal, "Le total d'un montant zéro devrait être zéro");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateTotalWithTaxes_WithNegativeAmount_ShouldThrowException()
        {
            // Arrange
            decimal subtotal = -100.00m;

            // Act
            FinancialCalculationService.CalculateTotalWithTaxes(subtotal);

            // Assert - Exception attendue
        }

        #endregion

        #region Tests de calcul du profit brut (Exigence 4.3)

        [TestMethod]
        public void CalculateGrossProfit_WithValidAmounts_ShouldReturnDifference()
        {
            // Arrange
            decimal totalSales = 10000.00m;
            decimal costOfGoodsSold = 6000.00m;
            decimal expectedGrossProfit = 4000.00m;

            // Act
            decimal actualGrossProfit = FinancialCalculationService.CalculateGrossProfit(totalSales, costOfGoodsSold);

            // Assert
            Assert.AreEqual(expectedGrossProfit, actualGrossProfit, 
                "Le profit brut devrait être Ventes totales - Coût des produits vendus");
        }

        [TestMethod]
        public void CalculateGrossProfit_WithEqualAmounts_ShouldReturnZero()
        {
            // Arrange
            decimal totalSales = 5000.00m;
            decimal costOfGoodsSold = 5000.00m;
            decimal expectedGrossProfit = 0.00m;

            // Act
            decimal actualGrossProfit = FinancialCalculationService.CalculateGrossProfit(totalSales, costOfGoodsSold);

            // Assert
            Assert.AreEqual(expectedGrossProfit, actualGrossProfit, 
                "Le profit brut devrait être zéro quand les ventes égalent les coûts");
        }

        [TestMethod]
        public void CalculateGrossProfit_WithHigherCosts_ShouldReturnNegative()
        {
            // Arrange
            decimal totalSales = 3000.00m;
            decimal costOfGoodsSold = 4000.00m;
            decimal expectedGrossProfit = -1000.00m;

            // Act
            decimal actualGrossProfit = FinancialCalculationService.CalculateGrossProfit(totalSales, costOfGoodsSold);

            // Assert
            Assert.AreEqual(expectedGrossProfit, actualGrossProfit, 
                "Le profit brut peut être négatif si les coûts dépassent les ventes");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateGrossProfit_WithNegativeSales_ShouldThrowException()
        {
            // Arrange
            decimal totalSales = -1000.00m;
            decimal costOfGoodsSold = 500.00m;

            // Act
            FinancialCalculationService.CalculateGrossProfit(totalSales, costOfGoodsSold);

            // Assert - Exception attendue
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateGrossProfit_WithNegativeCosts_ShouldThrowException()
        {
            // Arrange
            decimal totalSales = 1000.00m;
            decimal costOfGoodsSold = -500.00m;

            // Act
            FinancialCalculationService.CalculateGrossProfit(totalSales, costOfGoodsSold);

            // Assert - Exception attendue
        }

        #endregion

        #region Tests de calcul du profit net (Exigence 4.4)

        [TestMethod]
        public void CalculateNetProfit_WithValidAmounts_ShouldReturnCorrectResult()
        {
            // Arrange
            decimal grossProfit = 4000.00m;
            decimal salaries = 2000.00m;
            decimal operatingExpenses = 1000.00m;
            decimal expectedNetProfit = 1000.00m; // 4000 - (2000 + 1000)

            // Act
            decimal actualNetProfit = FinancialCalculationService.CalculateNetProfit(grossProfit, salaries, operatingExpenses);

            // Assert
            Assert.AreEqual(expectedNetProfit, actualNetProfit, 
                "Le profit net devrait être Profit brut - (Salaires + Dépenses d'exploitation)");
        }

        [TestMethod]
        public void CalculateNetProfit_WithNegativeGrossProfit_ShouldReturnNegative()
        {
            // Arrange
            decimal grossProfit = -1000.00m;
            decimal salaries = 2000.00m;
            decimal operatingExpenses = 1000.00m;
            decimal expectedNetProfit = -4000.00m; // -1000 - (2000 + 1000)

            // Act
            decimal actualNetProfit = FinancialCalculationService.CalculateNetProfit(grossProfit, salaries, operatingExpenses);

            // Assert
            Assert.AreEqual(expectedNetProfit, actualNetProfit, 
                "Le profit net peut être négatif si le profit brut est négatif");
        }

        [TestMethod]
        public void CalculateNetProfit_WithZeroExpenses_ShouldEqualGrossProfit()
        {
            // Arrange
            decimal grossProfit = 5000.00m;
            decimal salaries = 0.00m;
            decimal operatingExpenses = 0.00m;
            decimal expectedNetProfit = 5000.00m;

            // Act
            decimal actualNetProfit = FinancialCalculationService.CalculateNetProfit(grossProfit, salaries, operatingExpenses);

            // Assert
            Assert.AreEqual(expectedNetProfit, actualNetProfit, 
                "Le profit net devrait égaler le profit brut quand il n'y a pas de dépenses");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateNetProfit_WithNegativeSalaries_ShouldThrowException()
        {
            // Arrange
            decimal grossProfit = 4000.00m;
            decimal salaries = -1000.00m;
            decimal operatingExpenses = 1000.00m;

            // Act
            FinancialCalculationService.CalculateNetProfit(grossProfit, salaries, operatingExpenses);

            // Assert - Exception attendue
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateNetProfit_WithNegativeOperatingExpenses_ShouldThrowException()
        {
            // Arrange
            decimal grossProfit = 4000.00m;
            decimal salaries = 2000.00m;
            decimal operatingExpenses = -500.00m;

            // Act
            FinancialCalculationService.CalculateNetProfit(grossProfit, salaries, operatingExpenses);

            // Assert - Exception attendue
        }

        #endregion

        #region Tests de génération de rapport mensuel

        [TestMethod]
        public void GenerateMonthlyReport_WithValidDate_ShouldReturnReport()
        {
            // Arrange
            int year = 2024;
            int month = 3;

            // Act
            var report = FinancialCalculationService.GenerateMonthlyReport(year, month);

            // Assert
            Assert.IsNotNull(report, "Le rapport ne devrait pas être null");
            Assert.AreEqual(new DateTime(2024, 3, 1), report.PeriodStart, "La date de début devrait être le 1er du mois");
            Assert.AreEqual(new DateTime(2024, 3, 31), report.PeriodEnd, "La date de fin devrait être le dernier jour du mois");
            Assert.IsTrue(report.ReportName.Contains("03/2024"), "Le nom du rapport devrait contenir le mois et l'année");
            Assert.AreEqual("Système", report.GeneratedBy, "Le rapport devrait être généré par le système");
        }

        [TestMethod]
        public void GenerateMonthlyReport_ForFebruary_ShouldHandleCorrectEndDate()
        {
            // Arrange
            int year = 2024; // Année bissextile
            int month = 2;

            // Act
            var report = FinancialCalculationService.GenerateMonthlyReport(year, month);

            // Assert
            Assert.AreEqual(new DateTime(2024, 2, 29), report.PeriodEnd, 
                "La date de fin devrait être le 29 février pour une année bissextile");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void GenerateMonthlyReport_WithInvalidYear_ShouldThrowException()
        {
            // Arrange
            int year = 1999; // Année invalide
            int month = 3;

            // Act
            FinancialCalculationService.GenerateMonthlyReport(year, month);

            // Assert - Exception attendue
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void GenerateMonthlyReport_WithInvalidMonth_ShouldThrowException()
        {
            // Arrange
            int year = 2024;
            int month = 13; // Mois invalide

            // Act
            FinancialCalculationService.GenerateMonthlyReport(year, month);

            // Assert - Exception attendue
        }

        #endregion

        #region Tests de métriques de performance

        [TestMethod]
        public void CalculatePerformanceMetrics_WithValidDateRange_ShouldReturnMetrics()
        {
            // Arrange
            var startDate = new DateTime(2024, 1, 1);
            var endDate = new DateTime(2024, 1, 31);

            // Act
            var metrics = FinancialCalculationService.CalculatePerformanceMetrics(startDate, endDate);

            // Assert
            Assert.IsNotNull(metrics, "Les métriques ne devraient pas être null");
            Assert.AreEqual(startDate, metrics.PeriodStart, "La date de début devrait correspondre");
            Assert.AreEqual(endDate, metrics.PeriodEnd, "La date de fin devrait correspondre");
            Assert.IsTrue(metrics.CalculatedDate <= DateTime.Now, "La date de calcul devrait être récente");
            Assert.IsTrue(metrics.TotalRevenue >= 0, "Le revenu total devrait être positif ou zéro");
            Assert.IsTrue(metrics.TotalTransactions >= 0, "Le nombre de transactions devrait être positif ou zéro");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculatePerformanceMetrics_WithInvalidDateRange_ShouldThrowException()
        {
            // Arrange
            var startDate = new DateTime(2024, 2, 1);
            var endDate = new DateTime(2024, 1, 31); // Date de fin avant date de début

            // Act
            FinancialCalculationService.CalculatePerformanceMetrics(startDate, endDate);

            // Assert - Exception attendue
        }

        #endregion

        #region Tests d'intégration avec les formules métier

        [TestMethod]
        public void IntegrationTest_CompleteFinancialCalculation_ShouldFollowBusinessRules()
        {
            // Arrange - Simulation d'une facture complète
            decimal subtotal = 1000.00m;
            decimal costOfGoodsSold = 600.00m;
            decimal salaries = 200.00m;
            decimal operatingExpenses = 100.00m;

            // Act - Calculs selon les exigences métier
            decimal tps = FinancialCalculationService.CalculateTPS(subtotal);
            decimal tvq = FinancialCalculationService.CalculateTVQ(subtotal);
            decimal totalWithTaxes = FinancialCalculationService.CalculateTotalWithTaxes(subtotal);
            decimal grossProfit = FinancialCalculationService.CalculateGrossProfit(subtotal, costOfGoodsSold);
            decimal netProfit = FinancialCalculationService.CalculateNetProfit(grossProfit, salaries, operatingExpenses);

            // Assert - Vérification de la cohérence des calculs
            Assert.AreEqual(50.00m, tps, "TPS = 5% de 1000$");
            Assert.AreEqual(99.75m, tvq, "TVQ = 9.975% de 1000$");
            Assert.AreEqual(1149.75m, totalWithTaxes, "Total = 1000$ + 50$ + 99.75$");
            Assert.AreEqual(400.00m, grossProfit, "Profit brut = 1000$ - 600$");
            Assert.AreEqual(100.00m, netProfit, "Profit net = 400$ - (200$ + 100$)");

            // Vérification que le total avec taxes est cohérent
            Assert.AreEqual(subtotal + tps + tvq, totalWithTaxes, 
                "Le total avec taxes devrait égaler la somme des composants");
        }

        [TestMethod]
        public void IntegrationTest_TaxCalculation_ShouldMatchQuebecRates()
        {
            // Arrange - Montants typiques
            decimal[] testAmounts = { 10.00m, 50.00m, 100.00m, 250.00m, 1000.00m };

            foreach (decimal amount in testAmounts)
            {
                // Act
                decimal tps = FinancialCalculationService.CalculateTPS(amount);
                decimal tvq = FinancialCalculationService.CalculateTVQ(amount);
                decimal total = FinancialCalculationService.CalculateTotalWithTaxes(amount);

                // Assert - Vérification des taux québécois
                decimal expectedTPS = Math.Round(amount * 0.05m, 2);
                decimal expectedTVQ = Math.Round(amount * 0.09975m, 2);
                decimal expectedTotal = amount + expectedTPS + expectedTVQ;

                Assert.AreEqual(expectedTPS, tps, $"TPS incorrecte pour {amount:C}");
                Assert.AreEqual(expectedTVQ, tvq, $"TVQ incorrecte pour {amount:C}");
                Assert.AreEqual(expectedTotal, total, $"Total incorrect pour {amount:C}");
            }
        }

        #endregion
    }
}