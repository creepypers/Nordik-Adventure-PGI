using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service central pour maintenir la cohérence des données entre tous les services
    /// </summary>
    public static class DataConsistencyService
    {
        /// <summary>
        /// Synchronise toutes les données du système pour assurer la cohérence
        /// </summary>
        public static void SynchronizeAllData()
        {
            try
            {
                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeAllData", "Début de la synchronisation globale des données");

                // 1. Synchroniser les statistiques des clients
                SynchronizeCustomerStatistics();

                // 2. Synchroniser les stocks avec les ventes
                SynchronizeProductStockWithSales();

                // 3. Synchroniser les statuts des factures avec les paiements
                SynchronizeInvoiceStatusWithPayments();

                // 4. Synchroniser les statuts des ventes avec les factures et paiements
                SynchronizeSaleStatusWithPayments();

                // 5. Valider l'intégrité référentielle
                ValidateReferentialIntegrity();

                ServiceLogger.LogCritical("DataConsistencyService", "SynchronizeAllData", "Synchronisation globale terminée avec succès");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "SynchronizeAllData", "Erreur lors de la synchronisation globale", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la synchronisation des données", ex);
            }
        }

        /// <summary>
        /// Synchronise les statistiques de tous les clients avec les données réelles
        /// </summary>
        public static void SynchronizeCustomerStatistics()
        {
            try
            {
                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeCustomerStatistics", "Synchronisation des statistiques clients");

                var customers = CustomerService.GetAllCustomers();
                int updatedCount = 0;

                foreach (var customer in customers)
                {
                    var oldTotalPurchases = customer.TotalPurchases;
                    var oldTotalOrders = customer.TotalOrders;

                    // Recalculer les statistiques depuis les ventes réelles
                    CustomerService.RecalculateCustomerStatistics(customer.Name);

                    if (customer.TotalPurchases != oldTotalPurchases || customer.TotalOrders != oldTotalOrders)
                    {
                        updatedCount++;
                        ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeCustomerStatistics", 
                            $"Client {customer.Name}: Commandes {oldTotalOrders} → {customer.TotalOrders}, Achats {oldTotalPurchases:C} → {customer.TotalPurchases:C}");
                    }
                }

                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeCustomerStatistics", 
                    $"Synchronisation terminée: {updatedCount} clients mis à jour sur {customers.Count}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "SynchronizeCustomerStatistics", "Erreur lors de la synchronisation des statistiques clients", ex);
                throw;
            }
        }

        /// <summary>
        /// Synchronise les stocks des produits avec les ventes enregistrées
        /// </summary>
        public static void SynchronizeProductStockWithSales()
        {
            try
            {
                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeProductStockWithSales", "Synchronisation des stocks avec les ventes");

                var products = ProductService.GetAllProducts();
                var sales = SaleService.GetAllSales();
                int updatedCount = 0;

                foreach (var product in products)
                {
                    // Calculer la quantité vendue depuis les ventes
                    var totalSold = sales
                        .SelectMany(s => s.Items)
                        .Where(item => item.ProductSku.Equals(product.SKU, StringComparison.OrdinalIgnoreCase))
                        .Sum(item => item.Quantity);

                    // Vérifier si les mouvements de stock correspondent
                    var stockMovements = ProductService.GetStockMovementsByProduct(product.SKU);
                    var totalOutMovements = stockMovements
                        .Where(m => m.Type == MovementType.OUT)
                        .Sum(m => m.Quantity);

                    if (totalSold != totalOutMovements)
                    {
                        ServiceLogger.LogWarning("DataConsistencyService", "SynchronizeProductStockWithSales", 
                            $"Incohérence détectée pour {product.Name}: Ventes={totalSold}, Mouvements sortie={totalOutMovements}");

                        // Créer un mouvement d'ajustement si nécessaire
                        var difference = totalSold - totalOutMovements;
                        if (difference != 0)
                        {
                            ProductService.UpdateStock(product.SKU, Math.Abs(difference), 
                                difference > 0 ? MovementType.OUT : MovementType.IN, 
                                "SYNC", "Ajustement de synchronisation");
                            updatedCount++;
                        }
                    }
                }

                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeProductStockWithSales", 
                    $"Synchronisation terminée: {updatedCount} produits ajustés");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "SynchronizeProductStockWithSales", "Erreur lors de la synchronisation des stocks", ex);
                throw;
            }
        }

        /// <summary>
        /// Synchronise les statuts des factures avec les paiements reçus
        /// </summary>
        public static void SynchronizeInvoiceStatusWithPayments()
        {
            try
            {
                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeInvoiceStatusWithPayments", "Synchronisation des statuts de factures");

                var invoices = InvoiceService.GetAllInvoices();
                int updatedCount = 0;

                foreach (var invoice in invoices)
                {
                    var oldStatus = invoice.Status;
                    var totalPayments = PaymentService.GetTotalPaymentsForInvoice(invoice.InvoiceNumber);
                    var invoiceTotal = invoice.Sale?.Total ?? 0;

                    string newStatus;
                    if (totalPayments >= invoiceTotal && invoiceTotal > 0)
                    {
                        newStatus = "Payée";
                    }
                    else if (totalPayments > 0)
                    {
                        newStatus = "Partiellement payée";
                    }
                    else
                    {
                        // Vérifier si la facture est en retard
                        if (invoice.DueDate.Date < DateTime.Now.Date)
                        {
                            newStatus = "En retard";
                        }
                        else
                        {
                            newStatus = "Non payée";
                        }
                    }

                    if (newStatus != oldStatus)
                    {
                        InvoiceService.UpdateInvoiceStatus(invoice.InvoiceNumber, newStatus);
                        updatedCount++;
                        ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeInvoiceStatusWithPayments", 
                            $"Facture {invoice.InvoiceNumber}: {oldStatus} → {newStatus} (Paiements: {totalPayments:C}/{invoiceTotal:C})");
                    }
                }

                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeInvoiceStatusWithPayments", 
                    $"Synchronisation terminée: {updatedCount} factures mises à jour sur {invoices.Count}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "SynchronizeInvoiceStatusWithPayments", "Erreur lors de la synchronisation des statuts de factures", ex);
                throw;
            }
        }

        /// <summary>
        /// Synchronise les statuts des ventes avec les paiements et factures
        /// </summary>
        public static void SynchronizeSaleStatusWithPayments()
        {
            try
            {
                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeSaleStatusWithPayments", "Synchronisation des statuts de ventes");

                var sales = SaleService.GetAllSales();
                int updatedCount = 0;

                foreach (var sale in sales)
                {
                    var oldStatus = sale.PaymentStatus;
                    
                    // Trouver les factures et paiements liés à cette vente
                    var invoices = InvoiceService.GetAllInvoices()
                        .Where(i => i.Sale?.SaleId == sale.SaleId)
                        .ToList();

                    string newStatus = "En attente";

                    if (invoices.Any())
                    {
                        var totalPayments = invoices.Sum(i => PaymentService.GetTotalPaymentsForInvoice(i.InvoiceNumber));
                        
                        if (totalPayments >= sale.Total)
                        {
                            newStatus = "Payé";
                        }
                        else if (totalPayments > 0)
                        {
                            newStatus = "Partiellement payé";
                        }
                        else
                        {
                            newStatus = "En attente";
                        }
                    }
                    else
                    {
                        // Vérifier s'il y a des paiements directs pour ce client à la même date
                        var customerPayments = PaymentService.GetPaymentsByCustomer(sale.CustomerName)
                            .Where(p => p.PaymentDate.Date == sale.Date.Date && 
                                       p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase))
                            .Sum(p => p.Amount);

                        if (customerPayments >= sale.Total)
                        {
                            newStatus = "Payé";
                        }
                        else if (customerPayments > 0)
                        {
                            newStatus = "Partiellement payé";
                        }
                    }

                    if (newStatus != oldStatus)
                    {
                        sale.PaymentStatus = newStatus;
                        updatedCount++;
                        ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeSaleStatusWithPayments", 
                            $"Vente {sale.SaleId}: {oldStatus} → {newStatus}");
                    }
                }

                ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeSaleStatusWithPayments", 
                    $"Synchronisation terminée: {updatedCount} ventes mises à jour sur {sales.Count}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "SynchronizeSaleStatusWithPayments", "Erreur lors de la synchronisation des statuts de ventes", ex);
                throw;
            }
        }

        /// <summary>
        /// Valide l'intégrité référentielle de toutes les données
        /// </summary>
        public static ValidationResult ValidateReferentialIntegrity()
        {
            try
            {
                ServiceLogger.LogInfo("DataConsistencyService", "ValidateReferentialIntegrity", "Validation de l'intégrité référentielle");

                var result = new ValidationResult();

                // 1. Vérifier que tous les clients référencés dans les ventes existent
                ValidateCustomerReferences(result);

                // 2. Vérifier que tous les produits référencés dans les ventes existent
                ValidateProductReferences(result);

                // 3. Vérifier que toutes les factures référencées dans les paiements existent
                ValidateInvoiceReferences(result);

                // 4. Vérifier que tous les clients référencés dans les paiements existent
                ValidatePaymentCustomerReferences(result);

                // 5. Vérifier que toutes les ventes référencées dans les factures existent
                ValidateSaleReferences(result);

                // 6. Vérifier la cohérence des montants
                ValidateAmountConsistency(result);

                ServiceLogger.LogInfo("DataConsistencyService", "ValidateReferentialIntegrity", 
                    $"Validation terminée: {result.ErrorCount} erreurs, {result.WarningCount} avertissements");

                return result;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "ValidateReferentialIntegrity", "Erreur lors de la validation de l'intégrité", ex);
                throw;
            }
        }

        /// <summary>
        /// Méthode appelée automatiquement lors de la création d'une vente
        /// </summary>
        public static void OnSaleCreated(Sale sale)
        {
            try
            {
                // Mettre à jour les statistiques du client
                CustomerService.UpdateCustomerPurchases(sale.CustomerName, sale.Total);

                // Mettre à jour les stocks des produits
                foreach (var item in sale.Items)
                {
                    ProductService.UpdateProductQuantity(item.ProductSku, item.Quantity);
                }

                ServiceLogger.LogInfo("DataConsistencyService", "OnSaleCreated", 
                    $"Cohérence mise à jour pour la vente {sale.SaleId}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "OnSaleCreated", $"Erreur lors de la mise à jour de cohérence pour la vente {sale.SaleId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Méthode appelée automatiquement lors de la mise à jour d'une vente
        /// </summary>
        public static void OnSaleUpdated(Sale oldSale, Sale newSale)
        {
            try
            {
                // Restaurer les anciens changements
                if (oldSale != null)
                {
                    var oldCustomer = CustomerService.GetCustomerByName(oldSale.CustomerName);
                    if (oldCustomer != null)
                    {
                        oldCustomer.TotalPurchases -= oldSale.Total;
                        oldCustomer.TotalOrders--;
                    }

                    foreach (var item in oldSale.Items)
                    {
                        ProductService.RestoreProductQuantity(item.ProductSku, item.Quantity);
                    }
                }

                // Appliquer les nouveaux changements
                OnSaleCreated(newSale);

                ServiceLogger.LogInfo("DataConsistencyService", "OnSaleUpdated", 
                    $"Cohérence mise à jour pour la modification de la vente {newSale.SaleId}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "OnSaleUpdated", $"Erreur lors de la mise à jour de cohérence pour la vente {newSale?.SaleId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Méthode appelée automatiquement lors de la suppression d'une vente
        /// </summary>
        public static void OnSaleDeleted(Sale sale)
        {
            try
            {
                // Restaurer les statistiques du client
                var customer = CustomerService.GetCustomerByName(sale.CustomerName);
                if (customer != null)
                {
                    customer.TotalPurchases -= sale.Total;
                    customer.TotalOrders--;
                    
                    // S'assurer que les valeurs ne deviennent pas négatives
                    if (customer.TotalPurchases < 0) customer.TotalPurchases = 0;
                    if (customer.TotalOrders < 0) customer.TotalOrders = 0;
                }

                // Restaurer les stocks des produits
                foreach (var item in sale.Items)
                {
                    ProductService.RestoreProductQuantity(item.ProductSku, item.Quantity);
                }

                ServiceLogger.LogInfo("DataConsistencyService", "OnSaleDeleted", 
                    $"Cohérence restaurée pour la suppression de la vente {sale.SaleId}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "OnSaleDeleted", $"Erreur lors de la restauration de cohérence pour la vente {sale.SaleId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Méthode appelée automatiquement lors de l'enregistrement d'un paiement
        /// </summary>
        public static void OnPaymentRecorded(Payment payment)
        {
            try
            {
                // Mettre à jour le statut de la facture si applicable
                if (!string.IsNullOrEmpty(payment.InvoiceNumber) && 
                    payment.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase))
                {
                    var invoice = InvoiceService.GetInvoiceByNumber(payment.InvoiceNumber);
                    if (invoice != null)
                    {
                        var totalPayments = PaymentService.GetTotalPaymentsForInvoice(payment.InvoiceNumber);
                        var invoiceTotal = invoice.Sale?.Total ?? 0;

                        string newStatus;
                        if (totalPayments >= invoiceTotal)
                        {
                            newStatus = "Payée";
                        }
                        else if (totalPayments > 0)
                        {
                            newStatus = "Partiellement payée";
                        }
                        else
                        {
                            newStatus = "Non payée";
                        }

                        InvoiceService.UpdateInvoiceStatus(payment.InvoiceNumber, newStatus);

                        // Mettre à jour le statut de la vente associée
                        if (invoice.Sale != null)
                        {
                            invoice.Sale.PaymentStatus = newStatus == "Payée" ? "Payé" : 
                                                        newStatus == "Partiellement payée" ? "Partiellement payé" : "En attente";
                        }
                    }
                }

                ServiceLogger.LogInfo("DataConsistencyService", "OnPaymentRecorded", 
                    $"Cohérence mise à jour pour le paiement {payment.PaymentId}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "OnPaymentRecorded", $"Erreur lors de la mise à jour de cohérence pour le paiement {payment.PaymentId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Méthode appelée automatiquement lors de la mise à jour d'un paiement
        /// </summary>
        public static void OnPaymentUpdated(Payment oldPayment, Payment newPayment)
        {
            try
            {
                // Recalculer les statuts des factures affectées
                if (!string.IsNullOrEmpty(oldPayment?.InvoiceNumber))
                {
                    RecalculateInvoiceStatus(oldPayment.InvoiceNumber);
                }

                if (!string.IsNullOrEmpty(newPayment?.InvoiceNumber) && 
                    newPayment.InvoiceNumber != oldPayment?.InvoiceNumber)
                {
                    RecalculateInvoiceStatus(newPayment.InvoiceNumber);
                }

                ServiceLogger.LogInfo("DataConsistencyService", "OnPaymentUpdated", 
                    $"Cohérence mise à jour pour la modification du paiement {newPayment?.PaymentId}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "OnPaymentUpdated", $"Erreur lors de la mise à jour de cohérence pour le paiement {newPayment?.PaymentId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Méthode appelée automatiquement lors de la suppression d'un paiement
        /// </summary>
        public static void OnPaymentDeleted(Payment payment)
        {
            try
            {
                // Recalculer le statut de la facture si applicable
                if (!string.IsNullOrEmpty(payment.InvoiceNumber))
                {
                    RecalculateInvoiceStatus(payment.InvoiceNumber);
                }

                ServiceLogger.LogInfo("DataConsistencyService", "OnPaymentDeleted", 
                    $"Cohérence restaurée pour la suppression du paiement {payment.PaymentId}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "OnPaymentDeleted", $"Erreur lors de la restauration de cohérence pour le paiement {payment.PaymentId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Méthode appelée automatiquement lors de la création d'une facture
        /// </summary>
        public static void OnInvoiceCreated(Invoice invoice)
        {
            try
            {
                // Synchroniser le statut avec les paiements existants
                if (!string.IsNullOrEmpty(invoice.InvoiceNumber))
                {
                    RecalculateInvoiceStatus(invoice.InvoiceNumber);
                }

                ServiceLogger.LogInfo("DataConsistencyService", "OnInvoiceCreated", 
                    $"Cohérence mise à jour pour la facture {invoice.InvoiceNumber}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "OnInvoiceCreated", $"Erreur lors de la mise à jour de cohérence pour la facture {invoice.InvoiceNumber}", ex);
                throw;
            }
        }

        /// <summary>
        /// Recalcule le statut d'une facture basé sur les paiements reçus
        /// </summary>
        private static void RecalculateInvoiceStatus(string invoiceNumber)
        {
            try
            {
                var invoice = InvoiceService.GetInvoiceByNumber(invoiceNumber);
                if (invoice == null) return;

                var totalPayments = PaymentService.GetTotalPaymentsForInvoice(invoiceNumber);
                var invoiceTotal = invoice.Sale?.Total ?? 0;

                string newStatus;
                if (totalPayments >= invoiceTotal && invoiceTotal > 0)
                {
                    newStatus = "Payée";
                }
                else if (totalPayments > 0)
                {
                    newStatus = "Partiellement payée";
                }
                else
                {
                    // Vérifier si la facture est en retard
                    if (invoice.DueDate.Date < DateTime.Now.Date)
                    {
                        newStatus = "En retard";
                    }
                    else
                    {
                        newStatus = "Non payée";
                    }
                }

                // Mettre à jour le statut si nécessaire
                if (invoice.Status != newStatus)
                {
                    InvoiceService.UpdateInvoiceStatus(invoiceNumber, newStatus);
                    
                    // Mettre à jour le statut de la vente associée
                    if (invoice.Sale != null)
                    {
                        string saleStatus = newStatus == "Payée" ? "Payé" : 
                                           newStatus == "Partiellement payée" ? "Partiellement payé" : "En attente";
                        
                        if (invoice.Sale.PaymentStatus != saleStatus)
                        {
                            invoice.Sale.PaymentStatus = saleStatus;
                            ServiceLogger.LogInfo("DataConsistencyService", "RecalculateInvoiceStatus", 
                                $"Statut de vente mis à jour: {invoice.Sale.SaleId} → {saleStatus}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataConsistencyService", "RecalculateInvoiceStatus", $"Erreur lors du recalcul du statut de la facture {invoiceNumber}", ex);
                throw;
            }
        }

        #region Méthodes de validation privées

        private static void ValidateCustomerReferences(ValidationResult result)
        {
            var sales = SaleService.GetAllSales();
            var customers = CustomerService.GetAllCustomers();
            var customerNames = customers.Select(c => c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var sale in sales)
            {
                if (!customerNames.Contains(sale.CustomerName))
                {
                    result.AddError($"Vente {sale.SaleId}: Client '{sale.CustomerName}' n'existe pas");
                }
            }
        }

        private static void ValidateProductReferences(ValidationResult result)
        {
            var sales = SaleService.GetAllSales();
            var products = ProductService.GetAllProducts();
            var productSkus = products.Select(p => p.SKU).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var sale in sales)
            {
                foreach (var item in sale.Items)
                {
                    if (!productSkus.Contains(item.ProductSku))
                    {
                        result.AddError($"Vente {sale.SaleId}: Produit '{item.ProductSku}' n'existe pas");
                    }
                }
            }
        }

        private static void ValidateInvoiceReferences(ValidationResult result)
        {
            var payments = PaymentService.GetAllPayments();
            var invoices = InvoiceService.GetAllInvoices();
            var invoiceNumbers = invoices.Select(i => i.InvoiceNumber).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var payment in payments)
            {
                if (!string.IsNullOrEmpty(payment.InvoiceNumber) && !invoiceNumbers.Contains(payment.InvoiceNumber))
                {
                    result.AddError($"Paiement {payment.PaymentId}: Facture '{payment.InvoiceNumber}' n'existe pas");
                }
            }
        }

        private static void ValidatePaymentCustomerReferences(ValidationResult result)
        {
            var payments = PaymentService.GetAllPayments();
            var customers = CustomerService.GetAllCustomers();
            var customerNames = customers.Select(c => c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var payment in payments)
            {
                if (!customerNames.Contains(payment.CustomerName))
                {
                    result.AddError($"Paiement {payment.PaymentId}: Client '{payment.CustomerName}' n'existe pas");
                }
            }
        }

        private static void ValidateSaleReferences(ValidationResult result)
        {
            var invoices = InvoiceService.GetAllInvoices();
            var sales = SaleService.GetAllSales();
            var saleIds = sales.Select(s => s.SaleId).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var invoice in invoices)
            {
                if (invoice.Sale != null && !saleIds.Contains(invoice.Sale.SaleId))
                {
                    result.AddWarning($"Facture {invoice.InvoiceNumber}: Vente '{invoice.Sale.SaleId}' n'existe plus dans le système");
                }
            }
        }

        private static void ValidateAmountConsistency(ValidationResult result)
        {
            var invoices = InvoiceService.GetAllInvoices();

            foreach (var invoice in invoices)
            {
                var totalPayments = PaymentService.GetTotalPaymentsForInvoice(invoice.InvoiceNumber);
                var invoiceTotal = invoice.Sale?.Total ?? 0;

                if (totalPayments > invoiceTotal && invoiceTotal > 0)
                {
                    result.AddWarning($"Facture {invoice.InvoiceNumber}: Paiements ({totalPayments:C}) supérieurs au montant de la facture ({invoiceTotal:C})");
                }

                // Vérifier la cohérence du statut
                if (invoice.Status == "Payée" && totalPayments < invoiceTotal)
                {
                    result.AddError($"Facture {invoice.InvoiceNumber}: Marquée comme payée mais paiements insuffisants ({totalPayments:C}/{invoiceTotal:C})");
                }
            }
        }

        #endregion

        /// <summary>
        /// Exécute un test complet de cohérence des données et retourne un rapport
        /// </summary>
        public static string RunDataConsistencyTest()
        {
            try
            {
                ServiceLogger.LogInfo("DataConsistencyService", "RunDataConsistencyTest", "Début du test de cohérence des données");

                var validationResult = ValidateReferentialIntegrity();

                var report = "=== RAPPORT DE COHÉRENCE DES DONNÉES ===\n\n";
                report += $"Date du test: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n";
                
                report += "--- VALIDATION DE L'INTÉGRITÉ RÉFÉRENTIELLE ---\n";
                report += validationResult.ToString();
                report += "\n";

                // Test simple de cohérence des statistiques clients
                report += "--- TEST DE COHÉRENCE DES STATISTIQUES CLIENTS ---\n";
                var customerTestResult = TestCustomerStatisticsConsistency();
                report += customerTestResult + "\n";

                // Test simple de cohérence des stocks
                report += "--- TEST DE COHÉRENCE DES STOCKS ---\n";
                var stockTestResult = TestStockConsistency();
                report += stockTestResult + "\n";

                if (validationResult.IsValid && customerTestResult.Contains("✅") && stockTestResult.Contains("✅"))
                {
                    report += "✅ RÉSULTAT GLOBAL: TOUTES LES DONNÉES SONT COHÉRENTES\n";
                }
                else
                {
                    report += "❌ RÉSULTAT GLOBAL: INCOHÉRENCES DÉTECTÉES\n";
                    report += $"   - Erreurs d'intégrité: {validationResult.ErrorCount}\n";
                }

                ServiceLogger.LogInfo("DataConsistencyService", "RunDataConsistencyTest", 
                    $"Test terminé - Succès: {validationResult.IsValid}");

                return report;
            }
            catch (Exception ex)
            {
                var errorReport = $"ERREUR lors du test de cohérence: {ex.Message}\n";
                errorReport += $"Stack trace: {ex.StackTrace}";
                
                ServiceLogger.LogError("DataConsistencyService", "RunDataConsistencyTest", "Erreur lors du test de cohérence", ex);
                return errorReport;
            }
        }

        /// <summary>
        /// Test simple de cohérence des statistiques clients
        /// </summary>
        private static string TestCustomerStatisticsConsistency()
        {
            try
            {
                var customers = CustomerService.GetAllCustomers();
                var sales = SaleService.GetAllSales();
                var errors = 0;

                foreach (var customer in customers)
                {
                    var customerSales = sales.Where(s => s.CustomerName.Equals(customer.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                    var expectedTotalOrders = customerSales.Count;
                    var expectedTotalPurchases = customerSales.Sum(s => s.Total);

                    if (customer.TotalOrders != expectedTotalOrders || Math.Abs(customer.TotalPurchases - expectedTotalPurchases) > 0.01m)
                    {
                        errors++;
                    }
                }

                return errors == 0 ? "✅ Statistiques clients cohérentes" : $"❌ {errors} incohérences détectées dans les statistiques clients";
            }
            catch (Exception ex)
            {
                return $"❌ Erreur lors du test des statistiques clients: {ex.Message}";
            }
        }

        /// <summary>
        /// Test simple de cohérence des stocks
        /// </summary>
        private static string TestStockConsistency()
        {
            try
            {
                var products = ProductService.GetAllProducts();
                var sales = SaleService.GetAllSales();
                var errors = 0;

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
                        errors++;
                    }
                }

                return errors == 0 ? "✅ Stocks cohérents avec les ventes" : $"❌ {errors} incohérences détectées dans les stocks";
            }
            catch (Exception ex)
            {
                return $"❌ Erreur lors du test de cohérence des stocks: {ex.Message}";
            }
        }

        /// <summary>
        /// Corrige automatiquement les incohérences détectées
        /// </summary>
        public static string FixDataInconsistencies()
        {
            try
            {
                ServiceLogger.LogInfo("DataConsistencyService", "FixDataInconsistencies", "Début de la correction des incohérences");

                var report = "=== CORRECTION DES INCOHÉRENCES ===\n\n";
                report += $"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n";

                // 1. Synchroniser toutes les données
                report += "1. Synchronisation globale des données...\n";
                SynchronizeAllData();
                report += "   ✅ Synchronisation terminée\n\n";

                // 2. Valider le résultat
                report += "2. Validation post-correction...\n";
                var validationResult = ValidateReferentialIntegrity();
                
                if (validationResult.IsValid)
                {
                    report += "   ✅ Toutes les incohérences ont été corrigées\n";
                }
                else
                {
                    report += $"   ⚠️  {validationResult.ErrorCount} erreurs persistent:\n";
                    foreach (var error in validationResult.Errors)
                    {
                        report += $"      - {error}\n";
                    }
                }

                ServiceLogger.LogInfo("DataConsistencyService", "FixDataInconsistencies", 
                    $"Correction terminée - Erreurs restantes: {validationResult.ErrorCount}");

                return report;
            }
            catch (Exception ex)
            {
                var errorReport = $"ERREUR lors de la correction: {ex.Message}\n";
                errorReport += $"Stack trace: {ex.StackTrace}";
                
                ServiceLogger.LogError("DataConsistencyService", "FixDataInconsistencies", "Erreur lors de la correction", ex);
                return errorReport;
            }
        }
    }

    /// <summary>
    /// Résultat de validation de l'intégrité des données
    /// </summary>
    public class ValidationResult
    {
        public List<string> Errors { get; } = new();
        public List<string> Warnings { get; } = new();

        public int ErrorCount => Errors.Count;
        public int WarningCount => Warnings.Count;
        public bool IsValid => ErrorCount == 0;

        public void AddError(string message)
        {
            Errors.Add(message);
        }

        public void AddWarning(string message)
        {
            Warnings.Add(message);
        }

        public override string ToString()
        {
            var result = $"Validation: {ErrorCount} erreurs, {WarningCount} avertissements\n";
            
            if (Errors.Any())
            {
                result += "\nErreurs:\n" + string.Join("\n", Errors.Select(e => $"- {e}"));
            }
            
            if (Warnings.Any())
            {
                result += "\nAvertissements:\n" + string.Join("\n", Warnings.Select(w => $"- {w}"));
            }
            
            return result;
        }
    }
}