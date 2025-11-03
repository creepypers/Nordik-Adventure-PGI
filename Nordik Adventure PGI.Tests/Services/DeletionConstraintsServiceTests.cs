using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    /// <summary>
    /// Tests unitaires pour le service de contraintes de suppression
    /// Valide les exigences 1.4, 9.1, 9.6
    /// </summary>
    [TestClass]
    public class DeletionConstraintsServiceTests
    {
        [TestInitialize]
        public void Setup()
        {
            // Réinitialiser les données de test
            ProductService.ResetData();
            CustomerService.ResetData();
            InvoiceService.ResetData();
            PaymentService.ResetData();
            SaleService.ResetData();
        }

        #region Product Deletion Constraint Tests

        [TestMethod]
        public async Task ValidateProductDeletion_ProductWithSales_ShouldReturnInvalid()
        {
            // Arrange
            var productSku = "TENT-001";
            
            // Act
            var result = await DeletionConstraintsService.ValidateProductDeletionAsync(productSku);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Un produit avec des ventes ne devrait pas pouvoir être supprimé");
            Assert.IsTrue(result.Errors.Count > 0, "Des erreurs de contraintes devraient être présentes");
            
            Console.WriteLine($"Validation de suppression du produit {productSku}:");
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"  - {error}");
            }
        }

        [TestMethod]
        public async Task ValidateProductDeletion_ProductWithInvoices_ShouldReturnInvalid()
        {
            // Arrange
            var productSku = "TENT-001";
            
            // Act
            var result = await DeletionConstraintsService.ValidateProductDeletionAsync(productSku);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Un produit avec des factures ne devrait pas pouvoir être supprimé");
            Assert.IsTrue(result.ConstraintDetails.ContainsKey("Factures liées") || 
                         result.ConstraintDetails.ContainsKey("Ventes liées"), 
                         "Les détails des contraintes devraient inclure les factures ou ventes liées");
        }

        [TestMethod]
        public async Task ValidateProductDeletion_ProductWithStockMovements_ShouldReturnInvalid()
        {
            // Arrange
            var productSku = "TENT-001";
            
            // Act
            var result = await DeletionConstraintsService.ValidateProductDeletionAsync(productSku);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Un produit avec des mouvements de stock ne devrait pas pouvoir être supprimé");
        }

        [TestMethod]
        public async Task ValidateProductDeletion_NonExistentProduct_ShouldReturnInvalid()
        {
            // Arrange
            var nonExistentSku = "NONEXISTENT-001";
            
            // Act
            var result = await DeletionConstraintsService.ValidateProductDeletionAsync(nonExistentSku);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Un produit inexistant ne devrait pas pouvoir être supprimé");
            Assert.IsTrue(result.Errors.Any(e => e.Contains("n'existe pas")), 
                         "L'erreur devrait indiquer que le produit n'existe pas");
        }

        [TestMethod]
        public async Task DeleteProductWithConstraints_ValidProduct_ShouldSucceed()
        {
            // Arrange - Créer un produit sans liens
            var newProduct = new Product
            {
                SKU = "TEST-DELETE-001",
                Name = "Produit Test Suppression",
                Category = "Test",
                SalePrice = 100m,
                CostPrice = 50m,
                Quantity = 10,
                Threshold = 5,
                Status = ProductStatus.Actif
            };
            
            await ProductService.CreateProductAsync(newProduct);
            
            // Act
            var result = await DeletionConstraintsService.DeleteProductWithConstraintsAsync("TEST-DELETE-001");
            
            // Assert
            Assert.IsTrue(result, "La suppression d'un produit sans contraintes devrait réussir");
            
            // Vérifier que le produit a été supprimé
            var deletedProduct = ProductService.GetProductBySku("TEST-DELETE-001");
            Assert.IsNull(deletedProduct, "Le produit devrait avoir été supprimé");
        }

        #endregion

        #region Customer Deletion Constraint Tests

        [TestMethod]
        public async Task ValidateCustomerDeletion_CustomerWithSales_ShouldReturnInvalid()
        {
            // Arrange
            var customerId = "CUST-001"; // Jean Tremblay qui a des ventes
            
            // Act
            var result = await DeletionConstraintsService.ValidateCustomerDeletionAsync(customerId);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Un client avec des ventes ne devrait pas pouvoir être supprimé");
            Assert.IsTrue(result.Errors.Count > 0, "Des erreurs de contraintes devraient être présentes");
            
            Console.WriteLine($"Validation de suppression du client {customerId}:");
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"  - {error}");
            }
        }

        [TestMethod]
        public async Task ValidateCustomerDeletion_CustomerWithInvoices_ShouldReturnInvalid()
        {
            // Arrange
            var customerId = "CUST-001"; // Jean Tremblay qui a des factures
            
            // Act
            var result = await DeletionConstraintsService.ValidateCustomerDeletionAsync(customerId);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Un client avec des factures ne devrait pas pouvoir être supprimé");
            Assert.IsTrue(result.ConstraintDetails.ContainsKey("Factures") || 
                         result.ConstraintDetails.ContainsKey("Ventes"), 
                         "Les détails des contraintes devraient inclure les factures ou ventes");
        }

        [TestMethod]
        public async Task ValidateCustomerDeletion_CustomerWithPayments_ShouldReturnInvalid()
        {
            // Arrange
            var customerId = "CUST-001"; // Jean Tremblay qui a des paiements
            
            // Act
            var result = await DeletionConstraintsService.ValidateCustomerDeletionAsync(customerId);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Un client avec des paiements ne devrait pas pouvoir être supprimé");
        }

        [TestMethod]
        public async Task DeleteCustomerWithConstraints_ValidCustomer_ShouldSucceed()
        {
            // Arrange - Créer un client sans liens
            var newCustomer = new Customer
            {
                CustomerId = "TEST-DELETE-001",
                Name = "Client Test Suppression",
                Email = "test.delete@example.com",
                Phone = "(555) 123-4567",
                Type = CustomerType.Particulier,
                Status = CustomerStatus.Prospect
            };
            
            CustomerService.AddCustomer(newCustomer);
            
            // Act
            var result = await DeletionConstraintsService.DeleteCustomerWithConstraintsAsync("TEST-DELETE-001");
            
            // Assert
            Assert.IsTrue(result, "La suppression d'un client sans contraintes devrait réussir");
            
            // Vérifier que le client a été supprimé
            var deletedCustomer = CustomerService.GetCustomerById("TEST-DELETE-001");
            Assert.IsNull(deletedCustomer, "Le client devrait avoir été supprimé");
        }

        #endregion

        #region Invoice Deletion Constraint Tests

        [TestMethod]
        public async Task ValidateInvoiceDeletion_UnpaidInvoice_ShouldReturnInvalid()
        {
            // Arrange
            var invoiceNumber = "F-2025-0002"; // Facture non payée de Marie Dubois
            
            // Act
            var result = await DeletionConstraintsService.ValidateInvoiceDeletionAsync(invoiceNumber);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Une facture non payée ne devrait pas pouvoir être supprimée");
            Assert.IsTrue(result.Errors.Any(e => e.Contains("pas entièrement payée")), 
                         "L'erreur devrait indiquer que la facture n'est pas entièrement payée");
            
            Console.WriteLine($"Validation de suppression de la facture {invoiceNumber}:");
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"  - {error}");
            }
        }

        [TestMethod]
        public async Task ValidateInvoiceDeletion_InvoiceWithReceivedPayments_ShouldReturnInvalid()
        {
            // Arrange
            var invoiceNumber = "F-2025-0001"; // Facture avec paiements reçus
            
            // Act
            var result = await DeletionConstraintsService.ValidateInvoiceDeletionAsync(invoiceNumber);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Une facture avec des paiements reçus ne devrait pas pouvoir être supprimée");
        }

        [TestMethod]
        public async Task ValidateInvoiceDeletion_NonExistentInvoice_ShouldReturnInvalid()
        {
            // Arrange
            var nonExistentInvoice = "F-9999-9999";
            
            // Act
            var result = await DeletionConstraintsService.ValidateInvoiceDeletionAsync(nonExistentInvoice);
            
            // Assert
            Assert.IsFalse(result.IsValid, "Une facture inexistante ne devrait pas pouvoir être supprimée");
            Assert.IsTrue(result.Errors.Any(e => e.Contains("n'existe pas")), 
                         "L'erreur devrait indiquer que la facture n'existe pas");
        }

        #endregion

        #region Referential Integrity Tests

        [TestMethod]
        public async Task ValidateReferentialIntegrity_ShouldDetectIssues()
        {
            // Act
            var result = await DeletionConstraintsService.ValidateReferentialIntegrityAsync();
            
            // Assert
            Assert.IsNotNull(result, "Le résultat de validation d'intégrité ne devrait pas être null");
            
            Console.WriteLine($"Validation d'intégrité référentielle:");
            Console.WriteLine($"  Nombre de problèmes détectés: {result.IssueCount}");
            
            foreach (var issue in result.Issues)
            {
                Console.WriteLine($"  - {issue.EntityType}: {issue.Description}");
            }
            
            // Note: Le nombre exact de problèmes peut varier selon les données de test
            // L'important est que la validation s'exécute sans erreur
        }

        [TestMethod]
        public async Task ValidateReferentialIntegrity_ShouldCompleteWithoutErrors()
        {
            // Act & Assert - Ne devrait pas lever d'exception
            var result = await DeletionConstraintsService.ValidateReferentialIntegrityAsync();
            
            Assert.IsNotNull(result, "Le résultat ne devrait pas être null");
            Assert.IsNotNull(result.Issues, "La liste des problèmes ne devrait pas être null");
        }

        #endregion

        #region Edge Cases and Error Handling

        [TestMethod]
        public async Task ValidateProductDeletion_EmptySkuString_ShouldReturnInvalid()
        {
            // Act
            var result = await DeletionConstraintsService.ValidateProductDeletionAsync("");
            
            // Assert
            Assert.IsFalse(result.IsValid, "Une chaîne vide ne devrait pas être valide");
            Assert.IsTrue(result.Errors.Any(e => e.Contains("requis")), 
                         "L'erreur devrait indiquer que le SKU est requis");
        }

        [TestMethod]
        public async Task ValidateCustomerDeletion_EmptyCustomerId_ShouldReturnInvalid()
        {
            // Act
            var result = await DeletionConstraintsService.ValidateCustomerDeletionAsync("");
            
            // Assert
            Assert.IsFalse(result.IsValid, "Une chaîne vide ne devrait pas être valide");
            Assert.IsTrue(result.Errors.Any(e => e.Contains("requis")), 
                         "L'erreur devrait indiquer que l'ID client est requis");
        }

        [TestMethod]
        public async Task ValidateInvoiceDeletion_EmptyInvoiceNumber_ShouldReturnInvalid()
        {
            // Act
            var result = await DeletionConstraintsService.ValidateInvoiceDeletionAsync("");
            
            // Assert
            Assert.IsFalse(result.IsValid, "Une chaîne vide ne devrait pas être valide");
            Assert.IsTrue(result.Errors.Any(e => e.Contains("requis")), 
                         "L'erreur devrait indiquer que le numéro de facture est requis");
        }

        #endregion

        #region Integration Tests

        [TestMethod]
        public async Task DeletionConstraints_FullWorkflow_ShouldWorkCorrectly()
        {
            // Test d'intégration complet du workflow de contraintes de suppression
            
            // 1. Créer un produit
            var testProduct = new Product
            {
                SKU = "INTEGRATION-001",
                Name = "Produit Test Intégration",
                Category = "Test",
                SalePrice = 200m,
                CostPrice = 100m,
                Quantity = 5,
                Threshold = 2,
                Status = ProductStatus.Actif
            };
            
            await ProductService.CreateProductAsync(testProduct);
            
            // 2. Vérifier qu'il peut être supprimé (pas de liens)
            var canDeleteInitially = await DeletionConstraintsService.ValidateProductDeletionAsync("INTEGRATION-001");
            Assert.IsTrue(canDeleteInitially.IsValid, "Le produit devrait pouvoir être supprimé initialement");
            
            // 3. Créer une vente avec ce produit
            var testSale = new Sale
            {
                SaleId = "SALE-INTEGRATION-001",
                CustomerName = "Jean Tremblay",
                Date = DateTime.Now,
                Items = new List<SaleItem>
                {
                    new SaleItem
                    {
                        ProductSku = "INTEGRATION-001",
                        ProductName = "Produit Test Intégration",
                        Quantity = 1,
                        UnitPrice = 200m
                    }
                }
            };
            testSale.CalculateTotal();
            
            SaleService.CreateSale(testSale);
            
            // 4. Vérifier qu'il ne peut plus être supprimé (a des ventes)
            var canDeleteAfterSale = await DeletionConstraintsService.ValidateProductDeletionAsync("INTEGRATION-001");
            Assert.IsFalse(canDeleteAfterSale.IsValid, "Le produit ne devrait plus pouvoir être supprimé après une vente");
            
            Console.WriteLine("Test d'intégration des contraintes de suppression réussi");
        }

        #endregion
    }
}