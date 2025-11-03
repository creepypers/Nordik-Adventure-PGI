using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestClass]
    public class InvoiceServiceTaxTests
    {
        [TestInitialize]
        public void Setup()
        {
            // Les services sont statiques, pas besoin d'initialisation spéciale
        }

        #region Tests de Calcul des Taxes

        [TestMethod]
        public void CalculateTaxes_WithValidSubtotal_ShouldCalculateCorrectTaxes()
        {
            // Arrange
            decimal subtotal = 100.00m;

            // Act
            var (tps, tvq, total) = InvoiceService.CalculateTaxes(subtotal);

            // Assert
            Assert.AreEqual(5.00m, tps, "TPS should be 5% of subtotal");
            Assert.AreEqual(9.98m, tvq, 0.01m, "TVQ should be 9.975% of subtotal (rounded)");
            Assert.AreEqual(114.98m, total, 0.01m, "Total should be subtotal + TPS + TVQ");
        }

        [TestMethod]
        public void CalculateTaxes_WithZeroSubtotal_ShouldReturnZeroTaxes()
        {
            // Arrange
            decimal subtotal = 0.00m;

            // Act
            var (tps, tvq, total) = InvoiceService.CalculateTaxes(subtotal);

            // Assert
            Assert.AreEqual(0.00m, tps);
            Assert.AreEqual(0.00m, tvq);
            Assert.AreEqual(0.00m, total);
        }

        [TestMethod]
        public void CalculateTaxes_WithLargeAmount_ShouldCalculateCorrectly()
        {
            // Arrange
            decimal subtotal = 1000.00m;

            // Act
            var (tps, tvq, total) = InvoiceService.CalculateTaxes(subtotal);

            // Assert
            Assert.AreEqual(50.00m, tps, "TPS should be 5% of 1000");
            Assert.AreEqual(99.75m, tvq, "TVQ should be 9.975% of 1000");
            Assert.AreEqual(1149.75m, total, "Total should be 1000 + 50 + 99.75");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CalculateTaxes_WithNegativeSubtotal_ShouldThrowException()
        {
            // Arrange
            decimal subtotal = -100.00m;

            // Act
            InvoiceService.CalculateTaxes(subtotal);

            // Assert - Exception expected
        }

        #endregion

        #region Tests de Génération de Numéros de Facture

        [TestMethod]
        public void GenerateUniqueInvoiceNumber_ShouldGenerateUniqueNumbers()
        {
            // Act
            var number1 = InvoiceService.GenerateUniqueInvoiceNumber();
            var number2 = InvoiceService.GenerateUniqueInvoiceNumber();

            // Assert
            Assert.AreNotEqual(number1, number2, "Generated invoice numbers should be unique");
            Assert.IsTrue(number1.StartsWith("F-"), "Invoice number should start with F-");
            Assert.IsTrue(number2.StartsWith("F-"), "Invoice number should start with F-");
        }

        [TestMethod]
        public void GenerateUniqueInvoiceNumber_ShouldIncludeCurrentYear()
        {
            // Act
            var number = InvoiceService.GenerateUniqueInvoiceNumber();

            // Assert
            var currentYear = DateTime.Now.Year;
            Assert.IsTrue(number.Contains(currentYear.ToString()), 
                $"Invoice number should contain current year {currentYear}");
        }

        #endregion

        #region Tests de Validation du Stock

        [TestMethod]
        public void ValidateStockAvailabilityForSale_WithSufficientStock_ShouldReturnTrue()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "TEST-001",
                CustomerName = "Jean Tremblay",
                Items = new List<SaleItem>
                {
                    new SaleItem { ProductSku = "TENT-001", Quantity = 1 }, // Ce produit existe dans les données de test
                }
            };

            // Act
            var result = InvoiceService.ValidateStockAvailabilityForSale(sale);

            // Assert
            Assert.IsTrue(result, "Should return true when stock is sufficient");
        }

        [TestMethod]
        public void ValidateStockAvailabilityForSale_WithInsufficientStock_ShouldReturnFalse()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "TEST-002",
                CustomerName = "Jean Tremblay",
                Items = new List<SaleItem>
                {
                    new SaleItem { ProductSku = "TENT-001", Quantity = 1000 }, // Quantité excessive
                }
            };

            // Act
            var result = InvoiceService.ValidateStockAvailabilityForSale(sale);

            // Assert
            Assert.IsFalse(result, "Should return false when stock is insufficient");
        }

        [TestMethod]
        public void ValidateStockAvailabilityForSale_WithNonExistentProduct_ShouldReturnFalse()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "TEST-003",
                CustomerName = "Jean Tremblay",
                Items = new List<SaleItem>
                {
                    new SaleItem { ProductSku = "NONEXISTENT", Quantity = 1 },
                }
            };

            // Act
            var result = InvoiceService.ValidateStockAvailabilityForSale(sale);

            // Assert
            Assert.IsFalse(result, "Should return false when product doesn't exist");
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void ValidateStockAvailabilityForSale_WithNullSale_ShouldThrowException()
        {
            // Act
            InvoiceService.ValidateStockAvailabilityForSale(null);

            // Assert - Exception expected
        }

        #endregion

        #region Tests de Mise à Jour du Statut après Paiement

        [TestMethod]
        public void UpdateInvoiceStatusAfterPayment_WithFullPayment_ShouldMarkAsPaid()
        {
            // Arrange
            var testInvoice = CreateTestInvoice();
            InvoiceService.CreateInvoice(testInvoice);
            var paymentAmount = testInvoice.TotalAmount;

            // Act
            var newStatus = InvoiceService.UpdateInvoiceStatusAfterPayment(testInvoice.InvoiceNumber, paymentAmount);

            // Assert
            Assert.AreEqual("Payée", newStatus);
            var updatedInvoice = InvoiceService.GetInvoiceByNumber(testInvoice.InvoiceNumber);
            Assert.IsTrue(updatedInvoice.IsFullyPaid);
            Assert.AreEqual(0, updatedInvoice.AmountDue);
        }

        [TestMethod]
        public void UpdateInvoiceStatusAfterPayment_WithPartialPayment_ShouldMarkAsPartiallyPaid()
        {
            // Arrange
            var testInvoice = CreateTestInvoice();
            InvoiceService.CreateInvoice(testInvoice);
            var paymentAmount = testInvoice.TotalAmount * 0.5m; // 50% du montant

            // Act
            var newStatus = InvoiceService.UpdateInvoiceStatusAfterPayment(testInvoice.InvoiceNumber, paymentAmount);

            // Assert
            Assert.AreEqual("Partiellement payée", newStatus);
            var updatedInvoice = InvoiceService.GetInvoiceByNumber(testInvoice.InvoiceNumber);
            Assert.IsFalse(updatedInvoice.IsFullyPaid);
            Assert.AreEqual(testInvoice.TotalAmount * 0.5m, updatedInvoice.AmountDue, 0.01m);
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void UpdateInvoiceStatusAfterPayment_WithExcessivePayment_ShouldThrowException()
        {
            // Arrange
            var testInvoice = CreateTestInvoice();
            InvoiceService.CreateInvoice(testInvoice);
            var paymentAmount = testInvoice.TotalAmount + 100m; // Paiement excessif

            // Act
            InvoiceService.UpdateInvoiceStatusAfterPayment(testInvoice.InvoiceNumber, paymentAmount);

            // Assert - Exception expected
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void UpdateInvoiceStatusAfterPayment_WithNonExistentInvoice_ShouldThrowException()
        {
            // Act
            InvoiceService.UpdateInvoiceStatusAfterPayment("NONEXISTENT", 100m);

            // Assert - Exception expected
        }

        #endregion

        #region Tests de Contraintes de Suppression

        [TestMethod]
        public void CanDeleteInvoice_WithFullyPaidInvoice_ShouldReturnTrue()
        {
            // Arrange
            var testInvoice = CreateTestInvoice();
            testInvoice.AmountPaid = testInvoice.TotalAmount; // Marquer comme payée
            testInvoice.Status = "Payée";
            InvoiceService.CreateInvoice(testInvoice);

            // Act
            var canDelete = InvoiceService.CanDeleteInvoice(testInvoice.InvoiceNumber);

            // Assert
            Assert.IsTrue(canDelete, "Should be able to delete fully paid invoice");
        }

        [TestMethod]
        public void CanDeleteInvoice_WithUnpaidInvoice_ShouldReturnFalse()
        {
            // Arrange
            var testInvoice = CreateTestInvoice();
            testInvoice.AmountPaid = 0; // Non payée
            testInvoice.Status = "Non payée";
            InvoiceService.CreateInvoice(testInvoice);

            // Act
            var canDelete = InvoiceService.CanDeleteInvoice(testInvoice.InvoiceNumber);

            // Assert
            Assert.IsFalse(canDelete, "Should not be able to delete unpaid invoice");
        }

        [TestMethod]
        public void CanDeleteInvoice_WithPartiallyPaidInvoice_ShouldReturnFalse()
        {
            // Arrange
            var testInvoice = CreateTestInvoice();
            testInvoice.AmountPaid = testInvoice.TotalAmount * 0.5m; // Partiellement payée
            testInvoice.Status = "Partiellement payée";
            InvoiceService.CreateInvoice(testInvoice);

            // Act
            var canDelete = InvoiceService.CanDeleteInvoice(testInvoice.InvoiceNumber);

            // Assert
            Assert.IsFalse(canDelete, "Should not be able to delete partially paid invoice");
        }

        [TestMethod]
        public void DeleteInvoice_WithUnpaidInvoice_ShouldThrowException()
        {
            // Arrange
            var testInvoice = CreateTestInvoice();
            testInvoice.AmountPaid = 0; // Non payée
            testInvoice.Status = "Non payée";
            InvoiceService.CreateInvoice(testInvoice);

            // Act & Assert
            var exception = Assert.ThrowsException<ServiceException>(() =>
                InvoiceService.DeleteInvoice(testInvoice.InvoiceNumber));
            
            Assert.AreEqual(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, exception.ErrorCode);
        }

        #endregion

        #region Tests d'Intégration - Création de Facture à partir de Vente

        [TestMethod]
        public void CreateInvoiceFromSale_WithValidSale_ShouldCreateInvoiceWithCorrectTaxes()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "INTEGRATION-001",
                CustomerName = "Jean Tremblay", // Client existant
                Items = new List<SaleItem>
                {
                    new SaleItem { ProductSku = "TENT-001", ProductName = "Tente Test", Quantity = 1, UnitPrice = 100.00m }
                }
            };
            sale.CalculateTotals();

            // Act
            var invoice = InvoiceService.CreateInvoiceFromSale(sale);

            // Assert
            Assert.IsNotNull(invoice);
            Assert.IsTrue(invoice.InvoiceNumber.StartsWith("F-"));
            Assert.AreEqual(sale.CustomerName, invoice.CustomerName);
            Assert.AreEqual(100.00m, invoice.Subtotal);
            Assert.AreEqual(5.00m, invoice.TPS);
            Assert.AreEqual(9.98m, invoice.TVQ, 0.01m);
            Assert.AreEqual(114.98m, invoice.TotalAmount, 0.01m);
            Assert.AreEqual("Non payée", invoice.Status);
            Assert.AreEqual(1, invoice.LineItems.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void CreateInvoiceFromSale_WithNonExistentCustomer_ShouldThrowException()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "INTEGRATION-002",
                CustomerName = "Client Inexistant",
                Items = new List<SaleItem>
                {
                    new SaleItem { ProductSku = "TENT-001", ProductName = "Tente Test", Quantity = 1, UnitPrice = 100.00m }
                }
            };

            // Act
            InvoiceService.CreateInvoiceFromSale(sale);

            // Assert - Exception expected
        }

        #endregion

        #region Méthodes Utilitaires

        private Invoice CreateTestInvoice()
        {
            var invoice = new Invoice
            {
                InvoiceNumber = $"TEST-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
                InvoiceDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(30),
                CustomerName = "Test Customer",
                CustomerAddress = "123 Test Street",
                CustomerEmail = "test@example.com",
                CustomerPhone = "(418) 555-0000",
                Subtotal = 100.00m,
                Status = "Non payée",
                Notes = "Facture de test"
            };

            // Calculer les taxes
            var (tps, tvq, total) = InvoiceService.CalculateTaxes(invoice.Subtotal);
            invoice.TPS = tps;
            invoice.TVQ = tvq;
            invoice.TotalAmount = total;

            // Créer une ligne de facture
            invoice.LineItems = new List<InvoiceLineItem>
            {
                new InvoiceLineItem
                {
                    ProductSKU = "TEST-001",
                    ProductName = "Produit Test",
                    Quantity = 1,
                    UnitPrice = 100.00m
                }
            };

            return invoice;
        }

        #endregion
    }
}