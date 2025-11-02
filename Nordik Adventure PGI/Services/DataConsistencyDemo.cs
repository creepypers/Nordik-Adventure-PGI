using System;
using System.Diagnostics;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Démonstration des fonctionnalités de cohérence des données
    /// </summary>
    public static class DataConsistencyDemo
    {
        /// <summary>
        /// Exécute une démonstration complète de la cohérence des données
        /// </summary>
        public static void RunDemo()
        {
            try
            {
                Console.WriteLine("=== DÉMONSTRATION DE LA COHÉRENCE DES DONNÉES ===\n");
                
                // 1. État initial
                Console.WriteLine("1. ÉTAT INITIAL DU SYSTÈME");
                Console.WriteLine("─────────────────────────────");
                ShowSystemState();
                
                // 2. Test de cohérence initial
                Console.WriteLine("\n2. TEST DE COHÉRENCE INITIAL");
                Console.WriteLine("─────────────────────────────");
                var initialTest = DataConsistencyService.RunDataConsistencyTest();
                Console.WriteLine(initialTest);
                
                // 3. Créer des incohérences intentionnelles
                Console.WriteLine("\n3. CRÉATION D'INCOHÉRENCES INTENTIONNELLES");
                Console.WriteLine("──────────────────────────────────────────");
                CreateIntentionalInconsistencies();
                
                // 4. Test après incohérences
                Console.WriteLine("\n4. TEST APRÈS INCOHÉRENCES");
                Console.WriteLine("──────────────────────────");
                var inconsistentTest = DataConsistencyService.RunDataConsistencyTest();
                Console.WriteLine(inconsistentTest);
                
                // 5. Correction automatique
                Console.WriteLine("\n5. CORRECTION AUTOMATIQUE");
                Console.WriteLine("─────────────────────────");
                var fixResult = DataConsistencyService.FixDataInconsistencies();
                Console.WriteLine(fixResult);
                
                // 6. Test final
                Console.WriteLine("\n6. TEST FINAL APRÈS CORRECTION");
                Console.WriteLine("──────────────────────────────");
                var finalTest = DataConsistencyService.RunDataConsistencyTest();
                Console.WriteLine(finalTest);
                
                // 7. Démonstration des mises à jour automatiques
                Console.WriteLine("\n7. DÉMONSTRATION DES MISES À JOUR AUTOMATIQUES");
                Console.WriteLine("──────────────────────────────────────────────");
                DemonstrateAutomaticUpdates();
                
                Console.WriteLine("\n=== DÉMONSTRATION TERMINÉE ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERREUR lors de la démonstration: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Affiche l'état actuel du système
        /// </summary>
        private static void ShowSystemState()
        {
            try
            {
                var customers = CustomerService.GetAllCustomers();
                var sales = SaleService.GetAllSales();
                var invoices = InvoiceService.GetAllInvoices();
                var payments = PaymentService.GetAllPayments();
                var products = ProductService.GetAllProducts();

                Console.WriteLine($"Clients: {customers.Count}");
                Console.WriteLine($"Ventes: {sales.Count}");
                Console.WriteLine($"Factures: {invoices.Count}");
                Console.WriteLine($"Paiements: {payments.Count}");
                Console.WriteLine($"Produits: {products.Count}");

                // Afficher quelques statistiques
                var totalSales = sales.Sum(s => s.Total);
                var totalPayments = payments.Where(p => p.Status == "Reçu").Sum(p => p.Amount);
                var totalCustomerPurchases = customers.Sum(c => c.TotalPurchases);

                Console.WriteLine($"\nStatistiques:");
                Console.WriteLine($"  Total ventes: {totalSales:C}");
                Console.WriteLine($"  Total paiements reçus: {totalPayments:C}");
                Console.WriteLine($"  Total achats clients: {totalCustomerPurchases:C}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'affichage de l'état: {ex.Message}");
            }
        }

        /// <summary>
        /// Crée des incohérences intentionnelles pour la démonstration
        /// </summary>
        private static void CreateIntentionalInconsistencies()
        {
            try
            {
                Console.WriteLine("Création d'incohérences...");

                // 1. Modifier manuellement les statistiques d'un client
                var customer = CustomerService.GetCustomerByName("Jean Tremblay");
                if (customer != null)
                {
                    customer.TotalPurchases = 999999.99m; // Valeur incorrecte
                    customer.TotalOrders = 999; // Valeur incorrecte
                    Console.WriteLine("  ✓ Statistiques client modifiées incorrectement");
                }

                // 2. Modifier manuellement le stock d'un produit
                var product = ProductService.GetProductBySku("TENT-001");
                if (product != null)
                {
                    product.Quantity = 999; // Valeur incorrecte
                    Console.WriteLine("  ✓ Stock produit modifié incorrectement");
                }

                // 3. Modifier manuellement le statut d'une facture
                var invoice = InvoiceService.GetAllInvoices().FirstOrDefault();
                if (invoice != null)
                {
                    invoice.Status = "Payée"; // Même si elle n'est pas payée
                    Console.WriteLine("  ✓ Statut facture modifié incorrectement");
                }

                Console.WriteLine("Incohérences créées avec succès!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la création d'incohérences: {ex.Message}");
            }
        }

        /// <summary>
        /// Démontre les mises à jour automatiques lors des opérations
        /// </summary>
        private static void DemonstrateAutomaticUpdates()
        {
            try
            {
                Console.WriteLine("Création d'une nouvelle vente pour démontrer les mises à jour automatiques...");

                // Obtenir l'état initial
                var customer = CustomerService.GetCustomerByName("Jean Tremblay");
                var product = ProductService.GetProductBySku("TENT-001");
                
                if (customer == null || product == null)
                {
                    Console.WriteLine("Impossible de trouver le client ou le produit pour la démonstration");
                    return;
                }

                var initialOrders = customer.TotalOrders;
                var initialPurchases = customer.TotalPurchases;
                var initialStock = product.Quantity;

                Console.WriteLine($"État initial:");
                Console.WriteLine($"  Client {customer.Name}: {initialOrders} commandes, {initialPurchases:C} d'achats");
                Console.WriteLine($"  Produit {product.Name}: {initialStock} en stock");

                // Créer une nouvelle vente
                var newSale = new Sale
                {
                    SaleId = "DEMO-001",
                    Date = DateTime.Now,
                    CustomerName = customer.Name,
                    PaymentStatus = "En attente",
                    PaymentMethod = "Démonstration"
                };
                newSale.Items = new System.Collections.Generic.List<SaleItem>
                {
                    new SaleItem 
                    { 
                        ProductSku = product.SKU, 
                        ProductName = product.Name, 
                        Quantity = 2, 
                        UnitPrice = product.SalePrice 
                    }
                };
                newSale.CalculateTotals();

                Console.WriteLine($"\nCréation de la vente {newSale.SaleId} pour {newSale.Total:C}...");
                SaleService.CreateSale(newSale);

                // Vérifier les mises à jour automatiques
                var updatedCustomer = CustomerService.GetCustomerByName(customer.Name);
                var updatedProduct = ProductService.GetProductBySku(product.SKU);

                Console.WriteLine($"\nÉtat après la vente:");
                Console.WriteLine($"  Client {updatedCustomer.Name}: {updatedCustomer.TotalOrders} commandes (+{updatedCustomer.TotalOrders - initialOrders}), {updatedCustomer.TotalPurchases:C} d'achats (+{updatedCustomer.TotalPurchases - initialPurchases:C})");
                Console.WriteLine($"  Produit {updatedProduct.Name}: {updatedProduct.Quantity} en stock (-{initialStock - updatedProduct.Quantity})");

                // Créer une facture pour cette vente
                Console.WriteLine($"\nCréation d'une facture pour la vente...");
                var invoice = InvoiceService.CreateInvoiceFromSale(newSale);
                Console.WriteLine($"Facture {invoice.InvoiceNumber} créée avec le statut: {invoice.Status}");

                // Enregistrer un paiement partiel
                Console.WriteLine($"\nEnregistrement d'un paiement partiel...");
                var partialPayment = new Payment
                {
                    PaymentId = "DEMO-PAY-001",
                    PaymentDate = DateTime.Now,
                    InvoiceNumber = invoice.InvoiceNumber,
                    CustomerName = customer.Name,
                    Amount = newSale.Total / 2,
                    PaymentMethod = "Démonstration",
                    Status = "Reçu"
                };
                PaymentService.RecordPayment(partialPayment);

                // Vérifier la mise à jour automatique du statut
                var updatedInvoice = InvoiceService.GetInvoiceByNumber(invoice.InvoiceNumber);
                var updatedSale = SaleService.GetSaleById(newSale.SaleId);
                Console.WriteLine($"Statut facture après paiement partiel: {updatedInvoice.Status}");
                Console.WriteLine($"Statut vente après paiement partiel: {updatedSale.PaymentStatus}");

                // Compléter le paiement
                Console.WriteLine($"\nComplément du paiement...");
                var fullPayment = new Payment
                {
                    PaymentId = "DEMO-PAY-002",
                    PaymentDate = DateTime.Now,
                    InvoiceNumber = invoice.InvoiceNumber,
                    CustomerName = customer.Name,
                    Amount = newSale.Total / 2,
                    PaymentMethod = "Démonstration",
                    Status = "Reçu"
                };
                PaymentService.RecordPayment(fullPayment);

                // Vérifier la mise à jour finale
                updatedInvoice = InvoiceService.GetInvoiceByNumber(invoice.InvoiceNumber);
                updatedSale = SaleService.GetSaleById(newSale.SaleId);
                Console.WriteLine($"Statut facture après paiement complet: {updatedInvoice.Status}");
                Console.WriteLine($"Statut vente après paiement complet: {updatedSale.PaymentStatus}");

                // Nettoyer les données de démonstration
                Console.WriteLine($"\nNettoyage des données de démonstration...");
                PaymentService.DeletePayment("DEMO-PAY-001");
                PaymentService.DeletePayment("DEMO-PAY-002");
                InvoiceService.DeleteInvoice(invoice.InvoiceNumber);
                SaleService.DeleteSale("DEMO-001");
                Console.WriteLine("Nettoyage terminé.");

                Console.WriteLine("\n✅ Démonstration des mises à jour automatiques terminée avec succès!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la démonstration: {ex.Message}");
                
                // Tentative de nettoyage en cas d'erreur
                try
                {
                    PaymentService.DeletePayment("DEMO-PAY-001");
                    PaymentService.DeletePayment("DEMO-PAY-002");
                    InvoiceService.DeleteInvoice("DEMO-001");
                    SaleService.DeleteSale("DEMO-001");
                }
                catch { /* Ignorer les erreurs de nettoyage */ }
            }
        }

        /// <summary>
        /// Exécute un test rapide de cohérence
        /// </summary>
        public static void RunQuickTest()
        {
            try
            {
                Console.WriteLine("=== TEST RAPIDE DE COHÉRENCE ===\n");
                
                var result = DataConsistencyService.RunDataConsistencyTest();
                Console.WriteLine(result);
                
                Console.WriteLine("=== TEST TERMINÉ ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du test rapide: {ex.Message}");
            }
        }

        /// <summary>
        /// Affiche un rapport détaillé de l'état du système
        /// </summary>
        public static void ShowDetailedReport()
        {
            try
            {
                Console.WriteLine("=== RAPPORT DÉTAILLÉ DU SYSTÈME ===\n");
                
                // Statistiques générales
                var customers = CustomerService.GetAllCustomers();
                var sales = SaleService.GetAllSales();
                var invoices = InvoiceService.GetAllInvoices();
                var payments = PaymentService.GetAllPayments();
                var products = ProductService.GetAllProducts();

                Console.WriteLine("STATISTIQUES GÉNÉRALES");
                Console.WriteLine("─────────────────────");
                Console.WriteLine($"Clients: {customers.Count}");
                Console.WriteLine($"Ventes: {sales.Count}");
                Console.WriteLine($"Factures: {invoices.Count}");
                Console.WriteLine($"Paiements: {payments.Count}");
                Console.WriteLine($"Produits: {products.Count}");

                // Totaux financiers
                Console.WriteLine("\nTOTAUX FINANCIERS");
                Console.WriteLine("─────────────────");
                var totalSales = sales.Sum(s => s.Total);
                var totalPayments = payments.Where(p => p.Status == "Reçu").Sum(p => p.Amount);
                var outstandingInvoices = InvoiceService.GetTotalOutstandingAmount();
                
                Console.WriteLine($"Total des ventes: {totalSales:C}");
                Console.WriteLine($"Total des paiements reçus: {totalPayments:C}");
                Console.WriteLine($"Factures impayées: {outstandingInvoices:C}");

                // Statuts des factures
                Console.WriteLine("\nSTATUTS DES FACTURES");
                Console.WriteLine("───────────────────");
                var invoicesByStatus = invoices.GroupBy(i => i.Status).ToDictionary(g => g.Key, g => g.Count());
                foreach (var status in invoicesByStatus)
                {
                    Console.WriteLine($"{status.Key}: {status.Value}");
                }

                // Produits en stock faible
                Console.WriteLine("\nPRODUITS EN STOCK FAIBLE");
                Console.WriteLine("───────────────────────");
                var lowStockProducts = ProductService.GetLowStockProducts();
                if (lowStockProducts.Any())
                {
                    foreach (var product in lowStockProducts)
                    {
                        Console.WriteLine($"{product.Name}: {product.Quantity} (seuil: {product.Threshold})");
                    }
                }
                else
                {
                    Console.WriteLine("Aucun produit en stock faible");
                }

                // Test de cohérence
                Console.WriteLine("\nTEST DE COHÉRENCE");
                Console.WriteLine("─────────────────");
                var validationResult = DataConsistencyService.ValidateReferentialIntegrity();
                if (validationResult.IsValid)
                {
                    Console.WriteLine("✅ Toutes les données sont cohérentes");
                }
                else
                {
                    Console.WriteLine($"❌ {validationResult.ErrorCount} erreurs détectées:");
                    foreach (var error in validationResult.Errors.Take(5)) // Limiter à 5 erreurs
                    {
                        Console.WriteLine($"  - {error}");
                    }
                    if (validationResult.ErrorCount > 5)
                    {
                        Console.WriteLine($"  ... et {validationResult.ErrorCount - 5} autres erreurs");
                    }
                }

                Console.WriteLine("\n=== RAPPORT TERMINÉ ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la génération du rapport: {ex.Message}");
            }
        }
    }
}