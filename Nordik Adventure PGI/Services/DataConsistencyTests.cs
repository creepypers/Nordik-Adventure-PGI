using System;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Tests pour valider la cohérence des données entre services
    /// </summary>
    public static class DataConsistencyTests
    {
        /// <summary>
        /// Exécute tous les tests de cohérence des données
        /// </summary>
        public static TestResult RunAllTests()
        {
            var result = new TestResult();
            
            try
            {
                ServiceLogger.LogInfo("DataConsistencyTests", "RunAllTests", "Début des tests de cohérence des données");

                // Test 1: Cohérence des statistiques clients
                TestCustomerStatisticsConsistency(result);

                // Test 2: Cohérence des stocks avec les ventes
                TestStockConsistencyWithSales(result);

                // Test 3: Cohérence des statuts de factures avec les paiements
                TestInvoiceStatusConsistency(result);

                // Test 4: Cohérence des statuts de ventes
                TestSaleStatusConsistency(result);

                // Test 5: Intégrité référentielle
                TestReferentialIntegrity(result);

                // Test 6: Test des mises à jour automatiques
                TestAutomaticUpdates(result);

                // Test 7: Test de synchronisation complète
                TestFullSynchronization(result);

                ServiceLogger.LogInfo("DataConsistencyTests", "RunAllTests", 
                    $"Tests terminés: {result.PassedTests}/{result.TotalTests} réussis");
            }
            catch (Exception ex)
            {
                result.AddError($"Erreur lors de l'exécution des tests: {ex.Message}");
                ServiceLogger.LogError("DataConsistencyTests", "RunAllTests", "Erreur lors des tests", ex);
            }

            return result;
        }

        /// <summary>
        /// Test la cohérence des statistiques clients avec les ventes réelles
        /// </summary>
        private static void TestCustomerStatisticsConsistency(TestResult result)
        {
            try
            {
                result.StartTest("Cohérence des statistiques clients");

                var customers = CustomerService.GetAllCustomers();
                var sales = SaleService.GetAllSales();

                foreach (var customer in customers)
                {
                    var customerSales = sales.Where(s => s.CustomerName.Equals(customer.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                    var expectedTotalOrders = customerSales.Count;
                    var expectedTotalPurchases = customerSales.Sum(s => s.Total);

                    if (customer.TotalOrders != expectedTotalOrders)
                    {
                        result.AddError($"Client {customer.Name}: Nombre de commandes incorrect. Attendu: {expectedTotalOrders}, Actuel: {customer.TotalOrders}");
                    }

                    if (Math.Abs(customer.TotalPurchases - expectedTotalPurchases) > 0.01m)
                    {
                        result.AddError($"Client {customer.Name}: Total des achats incorrect. Attendu: {expectedTotalPurchases:C}, Actuel: {customer.TotalPurchases:C}");
                    }
                }

                if (result.CurrentTestErrors == 0)
                {
                    result.PassTest("Statistiques clients cohérentes");
                }
                else
                {
                    result.FailTest($"Incohérences détectées dans les statistiques clients");
                }
            }
            catch (Exception ex)
            {
                result.FailTest($"Erreur lors du test des statistiques clients: {ex.Message}");
            }
        }

        /// <summary>
        /// Test la cohérence des stocks avec les ventes
        /// </summary>
        private static void TestStockConsistencyWithSales(TestResult result)
        {
            try
            {
                result.StartTest("Cohérence des stocks avec les ventes");

                var products = ProductService.GetAllProducts();
                var sales = SaleService.GetAllSales();

                foreach (var product in products)
                {
                    var totalSold = sales
                        .SelectMany(s => s.Items)
                        .Where(item => item.ProductSku.Equals(product.SKU, StringComparison.OrdinalIgnoreCase))
                        .Sum(item => item.Quantity);

                    var stockMovements = ProductService.GetStockMovementsByProduct(product.SKU);
                    var totalOutMovements = stockMovements
                        .Where(m => m.Type == MovementType.OUT)
                        .Sum(m => m.Quantity);

                    if (totalSold != totalOutMovements)
                    {
                        result.AddError($"Produit {product.Name}: Incohérence stock. Ventes: {totalSold}, Mouvements sortie: {totalOutMovements}");
                    }
                }

                if (result.CurrentTestErrors == 0)
                {
                    result.PassTest("Stocks cohérents avec les ventes");
                }
                else
                {
                    result.FailTest("Incohérences détectées dans les stocks");
                }
            }
            catch (Exception ex)
            {
                result.FailTest($"Erreur lors du test de cohérence des stocks: {ex.Message}");
            }
        }

        /// <summary>
        /// Test la cohérence des statuts de factures avec les paiements
        /// </summary>
        private static void TestInvoiceStatusConsistency(TestResult result)
        {
            try
            {
                result.StartTest("Cohérence des statuts de factures");

                var invoices = InvoiceService.GetAllInvoices();

                foreach (var invoice in invoices)
                {
                    var totalPayments = PaymentService.GetTotalPaymentsForInvoice(invoice.InvoiceNumber);
                    var invoiceTotal = invoice.Sale?.Total ?? 0;

                    string expectedStatus;
                    if (totalPayments >= invoiceTotal && invoiceTotal > 0)
                    {
                        expectedStatus = "Payée";
                    }
                    else if (totalPayments > 0)
                    {
                        expectedStatus = "Partiellement payée";
                    }
                    else if (invoice.DueDate.Date < DateTime.Now.Date)
                    {
                        expectedStatus = "En retard";
                    }
                    else
                    {
                        expectedStatus = "Non payée";
                    }

                    if (!invoice.Status.Equals(expectedStatus, StringComparison.OrdinalIgnoreCase))
                    {
                        result.AddError($"Facture {invoice.InvoiceNumber}: Statut incorrect. Attendu: {expectedStatus}, Actuel: {invoice.Status}");
                    }
                }

                if (result.CurrentTestErrors == 0)
                {
                    result.PassTest("Statuts de factures cohérents");
                }
                else
                {
                    result.FailTest("Incohérences détectées dans les statuts de factures");
                }
            }
            catch (Exception ex)
            {
                result.FailTest($"Erreur lors du test des statuts de factures: {ex.Message}");
            }
        }

        /// <summary>
        /// Test la cohérence des statuts de ventes
        /// </summary>
        private static void TestSaleStatusConsistency(TestResult result)
        {
            try
            {
                result.StartTest("Cohérence des statuts de ventes");

                var sales = SaleService.GetAllSales();
                var invoices = InvoiceService.GetAllInvoices();

                foreach (var sale in sales)
                {
                    var saleInvoices = invoices.Where(i => i.Sale?.SaleId == sale.SaleId).ToList();
                    
                    if (saleInvoices.Any())
                    {
                        var totalPayments = saleInvoices.Sum(i => PaymentService.GetTotalPaymentsForInvoice(i.InvoiceNumber));
                        
                        string expectedStatus;
                        if (totalPayments >= sale.Total)
                        {
                            expectedStatus = "Payé";
                        }
                        else if (totalPayments > 0)
                        {
                            expectedStatus = "Partiellement payé";
                        }
                        else
                        {
                            expectedStatus = "En attente";
                        }

                        if (!sale.PaymentStatus.Equals(expectedStatus, StringComparison.OrdinalIgnoreCase))
                        {
                            result.AddError($"Vente {sale.SaleId}: Statut incorrect. Attendu: {expectedStatus}, Actuel: {sale.PaymentStatus}");
                        }
                    }
                }

                if (result.CurrentTestErrors == 0)
                {
                    result.PassTest("Statuts de ventes cohérents");
                }
                else
                {
                    result.FailTest("Incohérences détectées dans les statuts de ventes");
                }
            }
            catch (Exception ex)
            {
                result.FailTest($"Erreur lors du test des statuts de ventes: {ex.Message}");
            }
        }

        /// <summary>
        /// Test l'intégrité référentielle des données
        /// </summary>
        private static void TestReferentialIntegrity(TestResult result)
        {
            try
            {
                result.StartTest("Intégrité référentielle");

                var validationResult = DataConsistencyService.ValidateReferentialIntegrity();
                
                if (validationResult.IsValid)
                {
                    result.PassTest("Intégrité référentielle validée");
                }
                else
                {
                    foreach (var error in validationResult.Errors)
                    {
                        result.AddError($"Intégrité: {error}");
                    }
                    result.FailTest($"Erreurs d'intégrité référentielle détectées: {validationResult.ErrorCount}");
                }
            }
            catch (Exception ex)
            {
                result.FailTest($"Erreur lors du test d'intégrité référentielle: {ex.Message}");
            }
        }

        /// <summary>
        /// Test les mises à jour automatiques lors des opérations
        /// </summary>
        private static void TestAutomaticUpdates(TestResult result)
        {
            try
            {
                result.StartTest("Mises à jour automatiques");

                // Créer une vente de test
                var testSale = new Sale
                {
                    SaleId = "TEST-001",
                    Date = DateTime.Now,
                    CustomerName = "Jean Tremblay",
                    PaymentStatus = "En attente",
                    PaymentMethod = "Test"
                };
                testSale.Items = new System.Collections.Generic.List<SaleItem>
                {
                    new SaleItem { ProductSku = "TENT-001", ProductName = "Tente Test", Quantity = 1, UnitPrice = 100.00m }
                };
                testSale.CalculateTotals();

                // Vérifier les stocks avant
                var product = ProductService.GetProductBySku("TENT-001");
                var initialStock = product?.Quantity ?? 0;

                // Vérifier les statistiques client avant
                var customer = CustomerService.GetCustomerByName("Jean Tremblay");
                var initialOrders = customer?.TotalOrders ?? 0;
                var initialPurchases = customer?.TotalPurchases ?? 0;

                // Créer la vente
                SaleService.CreateSale(testSale);

                // Vérifier que le stock a été mis à jour
                var updatedProduct = ProductService.GetProductBySku("TENT-001");
                if (updatedProduct != null && updatedProduct.Quantity != initialStock - 1)
                {
                    result.AddError($"Stock non mis à jour automatiquement. Attendu: {initialStock - 1}, Actuel: {updatedProduct.Quantity}");
                }

                // Vérifier que les statistiques client ont été mises à jour
                var updatedCustomer = CustomerService.GetCustomerByName("Jean Tremblay");
                if (updatedCustomer != null)
                {
                    if (updatedCustomer.TotalOrders != initialOrders + 1)
                    {
                        result.AddError($"Nombre de commandes client non mis à jour. Attendu: {initialOrders + 1}, Actuel: {updatedCustomer.TotalOrders}");
                    }
                    if (Math.Abs(updatedCustomer.TotalPurchases - (initialPurchases + testSale.Total)) > 0.01m)
                    {
                        result.AddError($"Total achats client non mis à jour. Attendu: {initialPurchases + testSale.Total:C}, Actuel: {updatedCustomer.TotalPurchases:C}");
                    }
                }

                // Nettoyer - supprimer la vente de test
                SaleService.DeleteSale("TEST-001");

                if (result.CurrentTestErrors == 0)
                {
                    result.PassTest("Mises à jour automatiques fonctionnelles");
                }
                else
                {
                    result.FailTest("Problèmes avec les mises à jour automatiques");
                }
            }
            catch (Exception ex)
            {
                result.FailTest($"Erreur lors du test des mises à jour automatiques: {ex.Message}");
                
                // Tentative de nettoyage en cas d'erreur
                try
                {
                    SaleService.DeleteSale("TEST-001");
                }
                catch { /* Ignorer les erreurs de nettoyage */ }
            }
        }

        /// <summary>
        /// Test la synchronisation complète du système
        /// </summary>
        private static void TestFullSynchronization(TestResult result)
        {
            try
            {
                result.StartTest("Synchronisation complète");

                // Exécuter la synchronisation complète
                DataConsistencyService.SynchronizeAllData();

                // Vérifier que tout est cohérent après synchronisation
                var validationResult = DataConsistencyService.ValidateReferentialIntegrity();
                
                if (validationResult.IsValid)
                {
                    result.PassTest("Synchronisation complète réussie");
                }
                else
                {
                    foreach (var error in validationResult.Errors)
                    {
                        result.AddError($"Post-sync: {error}");
                    }
                    result.FailTest($"Erreurs persistantes après synchronisation: {validationResult.ErrorCount}");
                }
            }
            catch (Exception ex)
            {
                result.FailTest($"Erreur lors de la synchronisation complète: {ex.Message}");
            }
        }

        /// <summary>
        /// Test spécifique pour la cohérence des paiements et factures
        /// </summary>
        public static TestResult TestPaymentInvoiceConsistency()
        {
            var result = new TestResult();
            
            try
            {
                result.StartTest("Cohérence paiements-factures");

                // Créer une facture de test
                var testInvoice = InvoiceService.GetAllInvoices().FirstOrDefault();
                if (testInvoice == null)
                {
                    result.FailTest("Aucune facture disponible pour le test");
                    return result;
                }

                var initialStatus = testInvoice.Status;
                var invoiceTotal = testInvoice.Sale?.Total ?? 0;

                // Créer un paiement partiel
                var partialPayment = new Payment
                {
                    PaymentId = "TEST-PAY-001",
                    PaymentDate = DateTime.Now,
                    InvoiceNumber = testInvoice.InvoiceNumber,
                    CustomerName = testInvoice.CustomerName,
                    Amount = invoiceTotal / 2,
                    PaymentMethod = "Test",
                    Status = "Reçu"
                };

                PaymentService.RecordPayment(partialPayment);

                // Vérifier que le statut de la facture a été mis à jour
                var updatedInvoice = InvoiceService.GetInvoiceByNumber(testInvoice.InvoiceNumber);
                if (updatedInvoice?.Status != "Partiellement payée")
                {
                    result.AddError($"Statut facture non mis à jour après paiement partiel. Attendu: Partiellement payée, Actuel: {updatedInvoice?.Status}");
                }

                // Compléter le paiement
                var fullPayment = new Payment
                {
                    PaymentId = "TEST-PAY-002",
                    PaymentDate = DateTime.Now,
                    InvoiceNumber = testInvoice.InvoiceNumber,
                    CustomerName = testInvoice.CustomerName,
                    Amount = invoiceTotal / 2,
                    PaymentMethod = "Test",
                    Status = "Reçu"
                };

                PaymentService.RecordPayment(fullPayment);

                // Vérifier que le statut est maintenant "Payée"
                updatedInvoice = InvoiceService.GetInvoiceByNumber(testInvoice.InvoiceNumber);
                if (updatedInvoice?.Status != "Payée")
                {
                    result.AddError($"Statut facture non mis à jour après paiement complet. Attendu: Payée, Actuel: {updatedInvoice?.Status}");
                }

                // Nettoyer
                PaymentService.DeletePayment("TEST-PAY-001");
                PaymentService.DeletePayment("TEST-PAY-002");

                if (result.CurrentTestErrors == 0)
                {
                    result.PassTest("Cohérence paiements-factures validée");
                }
                else
                {
                    result.FailTest("Problèmes de cohérence paiements-factures");
                }
            }
            catch (Exception ex)
            {
                result.FailTest($"Erreur lors du test paiements-factures: {ex.Message}");
                
                // Nettoyage en cas d'erreur
                try
                {
                    PaymentService.DeletePayment("TEST-PAY-001");
                    PaymentService.DeletePayment("TEST-PAY-002");
                }
                catch { /* Ignorer les erreurs de nettoyage */ }
            }

            return result;
        }
    }

    /// <summary>
    /// Résultat des tests de cohérence
    /// </summary>
    public class TestResult
    {
        public int TotalTests { get; private set; }
        public int PassedTests { get; private set; }
        public int FailedTests { get; private set; }
        public System.Collections.Generic.List<string> Errors { get; } = new();
        public System.Collections.Generic.List<string> Messages { get; } = new();
        
        public int CurrentTestErrors { get; private set; }
        public bool IsSuccess => FailedTests == 0;

        public void StartTest(string testName)
        {
            CurrentTestErrors = Errors.Count;
            Messages.Add($"[TEST] {testName}");
        }

        public void PassTest(string message)
        {
            TotalTests++;
            PassedTests++;
            Messages.Add($"[PASS] {message}");
        }

        public void FailTest(string message)
        {
            TotalTests++;
            FailedTests++;
            Messages.Add($"[FAIL] {message}");
        }

        public void AddError(string error)
        {
            Errors.Add(error);
            Messages.Add($"[ERROR] {error}");
        }

        public override string ToString()
        {
            var result = $"Tests de cohérence: {PassedTests}/{TotalTests} réussis\n";
            result += $"Erreurs: {Errors.Count}\n\n";
            
            foreach (var message in Messages)
            {
                result += message + "\n";
            }
            
            return result;
        }
    }
}