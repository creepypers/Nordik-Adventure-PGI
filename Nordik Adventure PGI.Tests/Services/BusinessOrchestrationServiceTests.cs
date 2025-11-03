using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestClass]
    public class BusinessOrchestrationServiceTests
    {
        [TestInitialize]
        public void Setup()
        {
            // Les services utilisent des données statiques, pas besoin d'initialisation spéciale
        }

        #region Tests de Traitement des Ventes

        [TestMethod]
        public async Task ProcessSaleAsync_WithValidSale_ShouldSucceed()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "TEST-SALE-001",
                Date = DateTime.Now,
                CustomerName = "Pierre Gagnon", // Client prospect dans les données d'exemple
                PaymentMethod = "Carte de crédit"
            };

            sale.Items = new List<SaleItem>
            {
                new SaleItem 
                { 
                    ProductSku = "TENT-001", 
                    ProductName = "Tente 4 saisons Nordik", 
                    Quantity = 1, 
                    UnitPrice = 450.00m 
                }
            };
            sale.CalculateTotals();

            // Act
            var result = await BusinessOrchestrationService.ProcessSaleAsync(sale);

            // Assert
            Assert.IsTrue(result.Success, $"Le traitement de la vente devrait réussir. Message: {result.Message}");
            Assert.IsTrue(result.SaleCreated, "La vente devrait être créée");
            Assert.IsTrue(result.StockUpdated, "Le stock devrait être mis à jour");
            Assert.IsTrue(result.InvoiceGenerated, "Une facture devrait être générée");
            Assert.IsNotNull(result.InvoiceNumber, "Un numéro de facture devrait être assigné");
            Assert.IsTrue(result.CrmInteractionRecorded, "Une interaction CRM devrait être enregistrée");
            Assert.IsTrue(result.CustomerStatisticsUpdated, "Les statistiques client devraient être mises à jour");

            // Vérifier que le client prospect est devenu actif
            var customer = CustomerService.GetCustomerByName(sale.CustomerName);
            Assert.IsNotNull(customer, "Le client devrait exister");
            Assert.AreEqual(CustomerStatus.Actif, customer.Status, "Le client prospect devrait devenir actif");
        }

        [TestMethod]
        public async Task ProcessSaleAsync_WithInsufficientStock_ShouldFail()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "TEST-SALE-002",
                Date = DateTime.Now,
                CustomerName = "Jean Tremblay", // Client actif
                PaymentMethod = "Carte de crédit"
            };

            sale.Items = new List<SaleItem>
            {
                new SaleItem 
                { 
                    ProductSku = "TENT-001", 
                    ProductName = "Tente 4 saisons Nordik", 
                    Quantity = 1000, // Quantité excessive
                    UnitPrice = 450.00m 
                }
            };
            sale.CalculateTotals();

            // Act & Assert
            await Assert.ThrowsExceptionAsync<ServiceException>(
                async () => await BusinessOrchestrationService.ProcessSaleAsync(sale),
                "Une exception devrait être levée pour stock insuffisant"
            );
        }

        [TestMethod]
        public async Task ProcessSaleAsync_WithInactiveCustomer_ShouldFail()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "TEST-SALE-003",
                Date = DateTime.Now,
                CustomerName = "Isabelle Roy", // Client inactif dans les données d'exemple
                PaymentMethod = "Carte de crédit"
            };

            sale.Items = new List<SaleItem>
            {
                new SaleItem 
                { 
                    ProductSku = "TENT-001", 
                    ProductName = "Tente 4 saisons Nordik", 
                    Quantity = 1, 
                    UnitPrice = 450.00m 
                }
            };
            sale.CalculateTotals();

            // Act
            var result = await BusinessOrchestrationService.ProcessSaleAsync(sale);

            // Assert
            Assert.IsFalse(result.Success, "Le traitement devrait échouer pour un client inactif");
            Assert.IsTrue(result.Message.Contains("ne peut pas passer de commande"), 
                "Le message devrait indiquer que le client ne peut pas passer de commande");
        }

        [TestMethod]
        public async Task ProcessSaleAsync_WithNonExistentCustomer_ShouldFail()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "TEST-SALE-004",
                Date = DateTime.Now,
                CustomerName = "Client Inexistant",
                PaymentMethod = "Carte de crédit"
            };

            sale.Items = new List<SaleItem>
            {
                new SaleItem 
                { 
                    ProductSku = "TENT-001", 
                    ProductName = "Tente 4 saisons Nordik", 
                    Quantity = 1, 
                    UnitPrice = 450.00m 
                }
            };
            sale.CalculateTotals();

            // Act
            var result = await BusinessOrchestrationService.ProcessSaleAsync(sale);

            // Assert
            Assert.IsFalse(result.Success, "Le traitement devrait échouer pour un client inexistant");
            Assert.IsTrue(result.Message.Contains("non trouvé"), 
                "Le message devrait indiquer que le client n'est pas trouvé");
        }

        #endregion

        #region Tests de Traitement des Achats

        [TestMethod]
        public async Task ProcessPurchaseOrderAsync_WithValidOrder_ShouldSucceed()
        {
            // Arrange
            var purchaseOrder = new PurchaseOrder
            {
                PurchaseOrderId = "TEST-PO-001",
                SupplierId = "SUPP-001",
                SupplierName = "Fournisseur Test",
                OrderDate = DateTime.Now.AddDays(-7),
                ExpectedDeliveryDate = DateTime.Now
            };

            purchaseOrder.Items = new List<PurchaseItem>
            {
                new PurchaseItem 
                { 
                    ProductSku = "TENT-001", 
                    ProductName = "Tente 4 saisons Nordik", 
                    Quantity = 5, 
                    UnitCost = 300.00m 
                }
            };

            // Obtenir le stock initial
            var product = ProductService.GetProductBySku("TENT-001");
            var initialStock = product?.Quantity ?? 0;

            // Act
            var result = await BusinessOrchestrationService.ProcessPurchaseOrderAsync(purchaseOrder);

            // Assert
            Assert.IsTrue(result.Success, $"Le traitement de l'achat devrait réussir. Message: {result.Message}");
            Assert.IsTrue(result.StockUpdated, "Le stock devrait être mis à jour");
            Assert.AreEqual(1, result.ItemsReceived, "Un article devrait être reçu");
            Assert.IsTrue(result.SupplierInformationUpdated, "Les informations fournisseur devraient être mises à jour");

            // Vérifier que le stock a été augmenté
            var updatedProduct = ProductService.GetProductBySku("TENT-001");
            Assert.IsNotNull(updatedProduct, "Le produit devrait exister");
            Assert.AreEqual(initialStock + 5, updatedProduct.Quantity, "Le stock devrait être augmenté de 5");
        }

        [TestMethod]
        public async Task ProcessPurchaseOrderAsync_WithNonExistentProduct_ShouldFail()
        {
            // Arrange
            var purchaseOrder = new PurchaseOrder
            {
                PurchaseOrderId = "TEST-PO-002",
                SupplierId = "SUPP-001",
                SupplierName = "Fournisseur Test"
            };

            purchaseOrder.Items = new List<PurchaseItem>
            {
                new PurchaseItem 
                { 
                    ProductSku = "INEXISTANT-001", 
                    ProductName = "Produit Inexistant", 
                    Quantity = 5, 
                    UnitCost = 100.00m 
                }
            };

            // Act
            var result = await BusinessOrchestrationService.ProcessPurchaseOrderAsync(purchaseOrder);

            // Assert
            Assert.IsFalse(result.Success, "Le traitement devrait échouer pour un produit inexistant");
            Assert.IsTrue(result.Message.Contains("non trouvé"), 
                "Le message devrait indiquer que le produit n'est pas trouvé");
        }

        [TestMethod]
        public async Task ProcessPurchaseOrderAsync_WithEmptyItems_ShouldFail()
        {
            // Arrange
            var purchaseOrder = new PurchaseOrder
            {
                PurchaseOrderId = "TEST-PO-003",
                SupplierId = "SUPP-001",
                SupplierName = "Fournisseur Test",
                Items = new List<PurchaseItem>() // Liste vide
            };

            // Act
            var result = await BusinessOrchestrationService.ProcessPurchaseOrderAsync(purchaseOrder);

            // Assert
            Assert.IsFalse(result.Success, "Le traitement devrait échouer pour une commande vide");
            Assert.IsTrue(result.Message.Contains("au moins un article"), 
                "Le message devrait indiquer qu'il faut au moins un article");
        }

        #endregion

        #region Tests de Traitement des Paiements

        [TestMethod]
        public async Task ProcessPaymentAsync_WithValidPayment_ShouldSucceed()
        {
            // Arrange - Créer d'abord une facture non payée
            var sale = new Sale
            {
                SaleId = "TEST-SALE-PAY-001",
                Date = DateTime.Now,
                CustomerName = "Jean Tremblay",
                PaymentMethod = "Carte de crédit"
            };

            sale.Items = new List<SaleItem>
            {
                new SaleItem 
                { 
                    ProductSku = "BAG-001", 
                    ProductName = "Sac de couchage -20°C", 
                    Quantity = 1, 
                    UnitPrice = 120.00m 
                }
            };
            sale.CalculateTotals();

            var saleResult = await BusinessOrchestrationService.ProcessSaleAsync(sale);
            Assert.IsTrue(saleResult.Success, "La vente devrait être créée avec succès");

            var payment = new Payment
            {
                PaymentId = "TEST-PAY-001",
                InvoiceNumber = saleResult.InvoiceNumber!,
                Amount = 50.00m, // Paiement partiel
                PaymentDate = DateTime.Now,
                PaymentMethod = "Carte de crédit",
                Reference = "TEST-REF-001",
                Status = "Reçu"
            };

            // Act
            var result = await BusinessOrchestrationService.ProcessPaymentAsync(payment);

            // Assert
            Assert.IsTrue(result.Success, $"Le traitement du paiement devrait réussir. Message: {result.Message}");
            Assert.IsTrue(result.PaymentRecorded, "Le paiement devrait être enregistré");
            Assert.IsTrue(result.InvoiceStatusUpdated, "Le statut de la facture devrait être mis à jour");
            Assert.AreEqual("Partiellement payée", result.NewInvoiceStatus, "Le statut devrait être 'Partiellement payée'");
            Assert.IsTrue(result.CrmInteractionRecorded, "Une interaction CRM devrait être enregistrée");
        }

        [TestMethod]
        public async Task ProcessPaymentAsync_WithExcessiveAmount_ShouldFail()
        {
            // Arrange - Utiliser une facture existante
            var invoices = InvoiceService.GetAllInvoices();
            var invoice = invoices.FirstOrDefault(i => !i.Status.Equals("Payée", StringComparison.OrdinalIgnoreCase));
            
            if (invoice == null)
            {
                Assert.Inconclusive("Aucune facture non payée disponible pour le test");
                return;
            }

            var payment = new Payment
            {
                PaymentId = "TEST-PAY-002",
                InvoiceNumber = invoice.InvoiceNumber,
                Amount = invoice.AmountDue + 100.00m, // Montant excessif
                PaymentDate = DateTime.Now,
                PaymentMethod = "Carte de crédit",
                Status = "Reçu"
            };

            // Act
            var result = await BusinessOrchestrationService.ProcessPaymentAsync(payment);

            // Assert
            Assert.IsFalse(result.Success, "Le traitement devrait échouer pour un montant excessif");
            Assert.IsTrue(result.Message.Contains("dépasse"), 
                "Le message devrait indiquer que le montant dépasse le montant dû");
        }

        [TestMethod]
        public async Task ProcessPaymentAsync_WithNonExistentInvoice_ShouldFail()
        {
            // Arrange
            var payment = new Payment
            {
                PaymentId = "TEST-PAY-003",
                InvoiceNumber = "INEXISTANT-001",
                Amount = 100.00m,
                PaymentDate = DateTime.Now,
                PaymentMethod = "Carte de crédit",
                Status = "Reçu"
            };

            // Act
            var result = await BusinessOrchestrationService.ProcessPaymentAsync(payment);

            // Assert
            Assert.IsFalse(result.Success, "Le traitement devrait échouer pour une facture inexistante");
            Assert.IsTrue(result.Message.Contains("non trouvée"), 
                "Le message devrait indiquer que la facture n'est pas trouvée");
        }

        #endregion

        #region Tests de Synchronisation

        [TestMethod]
        public async Task SynchronizeAllDataAsync_ShouldSucceed()
        {
            // Act
            var result = await BusinessOrchestrationService.SynchronizeAllDataAsync();

            // Assert
            Assert.IsTrue(result.Success, $"La synchronisation devrait réussir. Message: {result.Message}");
            Assert.IsTrue(result.CustomersUpdated >= 0, "Le nombre de clients mis à jour devrait être positif ou nul");
            Assert.IsTrue(result.ProductsUpdated >= 0, "Le nombre de produits mis à jour devrait être positif ou nul");
            Assert.IsTrue(result.InvoicesUpdated >= 0, "Le nombre de factures mises à jour devrait être positif ou nul");
            Assert.IsTrue(result.ActiveAlertsCount >= 0, "Le nombre d'alertes actives devrait être positif ou nul");
            Assert.IsTrue(result.SynchronizationTime <= DateTime.Now, "L'heure de synchronisation devrait être récente");
        }

        #endregion

        #region Tests d'Intégration

        [TestMethod]
        public async Task CompleteBusinessFlow_SaleToPayment_ShouldWork()
        {
            // Arrange - Créer un scénario complet de vente à paiement
            var sale = new Sale
            {
                SaleId = "TEST-FLOW-001",
                Date = DateTime.Now,
                CustomerName = "Pierre Gagnon", // Client prospect
                PaymentMethod = "Carte de crédit"
            };

            sale.Items = new List<SaleItem>
            {
                new SaleItem 
                { 
                    ProductSku = "LIGHT-001", 
                    ProductName = "Lampe frontale LED 500 lumens", 
                    Quantity = 2, 
                    UnitPrice = 65.00m 
                }
            };
            sale.CalculateTotals();

            // Act 1 - Traiter la vente
            var saleResult = await BusinessOrchestrationService.ProcessSaleAsync(sale);

            // Assert 1 - Vérifier que la vente est traitée correctement
            Assert.IsTrue(saleResult.Success, "La vente devrait être traitée avec succès");
            Assert.IsTrue(saleResult.CustomerStatusChanged, "Le statut du client devrait changer");
            Assert.AreEqual(CustomerStatus.Actif, saleResult.NewCustomerStatus, "Le client devrait devenir actif");

            // Act 2 - Traiter un paiement complet
            var payment = new Payment
            {
                PaymentId = "TEST-FLOW-PAY-001",
                InvoiceNumber = saleResult.InvoiceNumber!,
                Amount = saleResult.GeneratedInvoice!.TotalAmount, // Paiement complet
                PaymentDate = DateTime.Now,
                PaymentMethod = "Carte de crédit",
                Status = "Reçu"
            };

            var paymentResult = await BusinessOrchestrationService.ProcessPaymentAsync(payment);

            // Assert 2 - Vérifier que le paiement est traité correctement
            Assert.IsTrue(paymentResult.Success, "Le paiement devrait être traité avec succès");
            Assert.AreEqual("Payée", paymentResult.NewInvoiceStatus, "La facture devrait être marquée comme payée");
            Assert.IsTrue(paymentResult.CustomerCanCreateNewOrders, "Le client devrait pouvoir créer de nouvelles commandes");

            // Act 3 - Synchroniser les données
            var syncResult = await BusinessOrchestrationService.SynchronizeAllDataAsync();

            // Assert 3 - Vérifier que la synchronisation fonctionne
            Assert.IsTrue(syncResult.Success, "La synchronisation devrait réussir");

            // Vérifications finales
            var finalCustomer = CustomerService.GetCustomerByName(sale.CustomerName);
            Assert.IsNotNull(finalCustomer, "Le client devrait exister");
            Assert.AreEqual(CustomerStatus.Actif, finalCustomer.Status, "Le client devrait être actif");
            Assert.IsTrue(finalCustomer.TotalOrders > 0, "Le client devrait avoir des commandes");
            Assert.IsTrue(finalCustomer.TotalPurchases > 0, "Le client devrait avoir des achats");

            var finalInvoice = InvoiceService.GetInvoiceByNumber(saleResult.InvoiceNumber!);
            Assert.IsNotNull(finalInvoice, "La facture devrait exister");
            Assert.AreEqual("Payée", finalInvoice.Status, "La facture devrait être payée");
            Assert.IsTrue(finalInvoice.IsFullyPaid, "La facture devrait être entièrement payée");
        }

        [TestMethod]
        public async Task PurchaseToStockAlert_ShouldResolveAlerts()
        {
            // Arrange - Créer une situation de stock faible puis un réapprovisionnement
            var product = ProductService.GetProductBySku("ROPE-001");
            if (product != null)
            {
                // Réduire le stock pour déclencher une alerte
                await StockMovementService.AdjustStockAsync("ROPE-001", 1, "Test - Stock faible");
            }

            // Vérifier qu'une alerte est créée
            await StockMovementService.CheckAllReorderAlertsAsync();
            var alertsBefore = StockMovementService.GetActiveStockAlerts()
                .Where(a => a.ProductSKU == "ROPE-001").ToList();

            // Act - Traiter un réapprovisionnement
            var purchaseOrder = new PurchaseOrder
            {
                PurchaseOrderId = "TEST-RESTOCK-001",
                SupplierId = "SUPP-001",
                SupplierName = "Fournisseur Test"
            };

            purchaseOrder.Items = new List<PurchaseItem>
            {
                new PurchaseItem 
                { 
                    ProductSku = "ROPE-001", 
                    ProductName = "Corde d'escalade 60m", 
                    Quantity = 20, 
                    UnitCost = 200.00m 
                }
            };

            var result = await BusinessOrchestrationService.ProcessPurchaseOrderAsync(purchaseOrder);

            // Assert
            Assert.IsTrue(result.Success, "Le réapprovisionnement devrait réussir");
            Assert.IsTrue(result.StockUpdated, "Le stock devrait être mis à jour");

            // Vérifier que les alertes ont été résolues
            if (alertsBefore.Any())
            {
                Assert.IsTrue(result.AlertsResolved > 0, "Des alertes devraient être résolues");
            }

            // Vérifier que le stock a été reconstitué
            var restockedProduct = ProductService.GetProductBySku("ROPE-001");
            Assert.IsNotNull(restockedProduct, "Le produit devrait exister");
            Assert.IsTrue(restockedProduct.Quantity > 10, "Le stock devrait être reconstitué");
        }

        #endregion

        #region Tests de Gestion d'Erreurs

        [TestMethod]
        public async Task ProcessSaleAsync_WithException_ShouldRollback()
        {
            // Ce test est difficile à implémenter sans mocker les services
            // Il nécessiterait une refactorisation pour injecter les dépendances
            // Pour l'instant, on teste que les exceptions sont bien propagées
            
            var sale = new Sale
            {
                SaleId = "TEST-ERROR-001",
                Date = DateTime.Now,
                CustomerName = "Jean Tremblay",
                PaymentMethod = "Carte de crédit",
                Items = null! // Cela devrait causer une erreur
            };

            // Act & Assert
            await Assert.ThrowsExceptionAsync<Exception>(
                async () => await BusinessOrchestrationService.ProcessSaleAsync(sale),
                "Une exception devrait être levée pour des données invalides"
            );
        }

        #endregion

        #region Tests des Classes de Résultats

        [TestMethod]
        public void SaleProcessingResult_DefaultValues_ShouldBeCorrect()
        {
            // Arrange & Act
            var result = new SaleProcessingResult();

            // Assert
            Assert.IsFalse(result.Success, "Success devrait être false par défaut");
            Assert.AreEqual(string.Empty, result.Message, "Message devrait être vide par défaut");
            Assert.IsFalse(result.SaleCreated, "SaleCreated devrait être false par défaut");
            Assert.IsFalse(result.StockUpdated, "StockUpdated devrait être false par défaut");
            Assert.IsFalse(result.InvoiceGenerated, "InvoiceGenerated devrait être false par défaut");
            Assert.IsNull(result.InvoiceNumber, "InvoiceNumber devrait être null par défaut");
            Assert.IsFalse(result.CrmInteractionRecorded, "CrmInteractionRecorded devrait être false par défaut");
            Assert.IsFalse(result.CustomerStatisticsUpdated, "CustomerStatisticsUpdated devrait être false par défaut");
            Assert.IsFalse(result.CustomerStatusChanged, "CustomerStatusChanged devrait être false par défaut");
            Assert.IsNull(result.NewCustomerStatus, "NewCustomerStatus devrait être null par défaut");
        }

        [TestMethod]
        public void PurchaseProcessingResult_DefaultValues_ShouldBeCorrect()
        {
            // Arrange & Act
            var result = new PurchaseProcessingResult();

            // Assert
            Assert.IsFalse(result.Success, "Success devrait être false par défaut");
            Assert.AreEqual(string.Empty, result.Message, "Message devrait être vide par défaut");
            Assert.IsFalse(result.StockUpdated, "StockUpdated devrait être false par défaut");
            Assert.AreEqual(0, result.ItemsReceived, "ItemsReceived devrait être 0 par défaut");
            Assert.AreEqual(0, result.AlertsResolved, "AlertsResolved devrait être 0 par défaut");
            Assert.IsFalse(result.SupplierInformationUpdated, "SupplierInformationUpdated devrait être false par défaut");
        }

        [TestMethod]
        public void PaymentProcessingResult_DefaultValues_ShouldBeCorrect()
        {
            // Arrange & Act
            var result = new PaymentProcessingResult();

            // Assert
            Assert.IsFalse(result.Success, "Success devrait être false par défaut");
            Assert.AreEqual(string.Empty, result.Message, "Message devrait être vide par défaut");
            Assert.IsFalse(result.PaymentRecorded, "PaymentRecorded devrait être false par défaut");
            Assert.IsFalse(result.InvoiceStatusUpdated, "InvoiceStatusUpdated devrait être false par défaut");
            Assert.IsNull(result.NewInvoiceStatus, "NewInvoiceStatus devrait être null par défaut");
            Assert.IsFalse(result.CrmInteractionRecorded, "CrmInteractionRecorded devrait être false par défaut");
            Assert.IsFalse(result.CustomerCanCreateNewOrders, "CustomerCanCreateNewOrders devrait être false par défaut");
        }

        [TestMethod]
        public void DataSynchronizationResult_DefaultValues_ShouldBeCorrect()
        {
            // Arrange & Act
            var result = new DataSynchronizationResult();

            // Assert
            Assert.IsFalse(result.Success, "Success devrait être false par défaut");
            Assert.AreEqual(string.Empty, result.Message, "Message devrait être vide par défaut");
            Assert.AreEqual(0, result.CustomersUpdated, "CustomersUpdated devrait être 0 par défaut");
            Assert.AreEqual(0, result.ProductsUpdated, "ProductsUpdated devrait être 0 par défaut");
            Assert.AreEqual(0, result.InvoicesUpdated, "InvoicesUpdated devrait être 0 par défaut");
            Assert.AreEqual(0, result.ActiveAlertsCount, "ActiveAlertsCount devrait être 0 par défaut");
            Assert.IsTrue((DateTime.Now - result.SynchronizationTime).TotalSeconds < 1, 
                "SynchronizationTime devrait être proche de maintenant");
        }

        [TestMethod]
        public void PurchaseOrder_DefaultValues_ShouldBeCorrect()
        {
            // Arrange & Act
            var purchaseOrder = new PurchaseOrder();

            // Assert
            Assert.AreEqual(string.Empty, purchaseOrder.PurchaseOrderId, "PurchaseOrderId devrait être vide par défaut");
            Assert.AreEqual(string.Empty, purchaseOrder.SupplierId, "SupplierId devrait être vide par défaut");
            Assert.AreEqual(string.Empty, purchaseOrder.SupplierName, "SupplierName devrait être vide par défaut");
            Assert.IsTrue((DateTime.Now - purchaseOrder.OrderDate).TotalSeconds < 1, 
                "OrderDate devrait être proche de maintenant");
            Assert.IsNotNull(purchaseOrder.Items, "Items ne devrait pas être null");
            Assert.AreEqual(0, purchaseOrder.Items.Count, "Items devrait être une liste vide");
            Assert.AreEqual(0, purchaseOrder.TotalAmount, "TotalAmount devrait être 0 par défaut");
            Assert.AreEqual("En attente", purchaseOrder.Status, "Status devrait être 'En attente' par défaut");
            Assert.AreEqual(string.Empty, purchaseOrder.Notes, "Notes devrait être vide par défaut");
        }

        #endregion
    }
}