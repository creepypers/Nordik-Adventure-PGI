using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les contraintes de suppression et l'intégrité référentielle
    /// Implémente les exigences 1.4, 9.1, 9.6
    /// </summary>
    public static class DeletionConstraintsService
    {
        #region Product Deletion Constraints

        /// <summary>
        /// Vérifie si un produit peut être supprimé selon les contraintes métier
        /// Exigence 1.4: Ajouter la validation avant suppression de produits liés à des factures
        /// </summary>
        /// <param name="sku">SKU du produit à supprimer</param>
        /// <returns>Résultat de validation avec détails des contraintes</returns>
        public static async Task<DeletionValidationResult> ValidateProductDeletionAsync(string sku)
        {
            var result = new DeletionValidationResult();

            try
            {
                if (string.IsNullOrWhiteSpace(sku))
                {
                    result.AddError("Le SKU du produit est requis");
                    return result;
                }

                var product = ProductService.GetProductBySku(sku);
                if (product == null)
                {
                    result.AddError($"Le produit avec le SKU '{sku}' n'existe pas");
                    return result;
                }

                await Task.Run(() =>
                {
                    // Vérifier les liens avec les factures
                    var linkedInvoices = GetInvoicesLinkedToProduct(sku);
                    if (linkedInvoices.Any())
                    {
                        result.AddError($"Le produit '{sku}' ne peut pas être supprimé car il est lié à {linkedInvoices.Count} facture(s)");
                        result.AddConstraintDetail("Factures liées", string.Join(", ", linkedInvoices.Select(i => i.InvoiceNumber)));
                    }

                    // Vérifier les mouvements de stock
                    var stockMovements = ProductService.GetStockMovementsByProduct(sku);
                    if (stockMovements.Any())
                    {
                        result.AddError($"Le produit '{sku}' ne peut pas être supprimé car il a {stockMovements.Count} mouvement(s) de stock");
                        result.AddConstraintDetail("Mouvements de stock", $"{stockMovements.Count} mouvements enregistrés");
                    }

                    // Vérifier les ventes
                    var linkedSales = GetSalesLinkedToProduct(sku);
                    if (linkedSales.Any())
                    {
                        result.AddError($"Le produit '{sku}' ne peut pas être supprimé car il est lié à {linkedSales.Count} vente(s)");
                        result.AddConstraintDetail("Ventes liées", string.Join(", ", linkedSales.Select(s => s.SaleId)));
                    }

                    // Note: Vérification des commandes d'achat désactivée temporairement
                    // car le service PurchaseOrderService n'est pas encore implémenté
                });

                ServiceLogger.LogInfo("DeletionConstraintsService", "ValidateProductDeletion",
                    $"Validation de suppression pour le produit {sku}: {(result.IsValid ? "Autorisée" : "Refusée")}");

                return result;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DeletionConstraintsService", "ValidateProductDeletion",
                    $"Erreur lors de la validation de suppression du produit {sku}", ex);
                result.AddError("Erreur lors de la validation des contraintes de suppression");
                return result;
            }
        }

        /// <summary>
        /// Supprime un produit après validation des contraintes
        /// </summary>
        /// <param name="sku">SKU du produit à supprimer</param>
        /// <returns>True si la suppression a réussi</returns>
        public static async Task<bool> DeleteProductWithConstraintsAsync(string sku)
        {
            try
            {
                var validationResult = await ValidateProductDeletionAsync(sku);
                if (!validationResult.IsValid)
                {
                    ServiceLogger.LogWarning("DeletionConstraintsService", "DeleteProductWithConstraints",
                        $"Suppression refusée pour le produit {sku}: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                return await ProductService.DeleteProductAsync(sku);
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DeletionConstraintsService", "DeleteProductWithConstraints",
                    $"Erreur lors de la suppression du produit {sku}", ex);
                return false;
            }
        }

        #endregion

        #region Customer Deletion Constraints

        /// <summary>
        /// Vérifie si un client peut être supprimé selon les contraintes métier
        /// Exigence 9.6: Créer la protection contre suppression de clients avec ventes
        /// </summary>
        /// <param name="customerId">ID du client à supprimer</param>
        /// <returns>Résultat de validation avec détails des contraintes</returns>
        public static async Task<DeletionValidationResult> ValidateCustomerDeletionAsync(string customerId)
        {
            var result = new DeletionValidationResult();

            try
            {
                if (string.IsNullOrWhiteSpace(customerId))
                {
                    result.AddError("L'ID du client est requis");
                    return result;
                }

                var customer = CustomerService.GetCustomerById(customerId);
                if (customer == null)
                {
                    result.AddError($"Le client avec l'ID '{customerId}' n'existe pas");
                    return result;
                }

                await Task.Run(() =>
                {
                    // Vérifier les ventes
                    var customerSales = SaleService.GetSalesByCustomer(customer.Name);
                    if (customerSales.Any())
                    {
                        result.AddError($"Le client '{customer.Name}' ne peut pas être supprimé car il a {customerSales.Count} vente(s)");
                        result.AddConstraintDetail("Ventes", string.Join(", ", customerSales.Select(s => s.SaleId)));
                    }

                    // Vérifier les factures
                    var customerInvoices = InvoiceService.GetInvoicesByCustomer(customer.Name);
                    if (customerInvoices.Any())
                    {
                        result.AddError($"Le client '{customer.Name}' ne peut pas être supprimé car il a {customerInvoices.Count} facture(s)");
                        result.AddConstraintDetail("Factures", string.Join(", ", customerInvoices.Select(i => i.InvoiceNumber)));
                    }

                    // Vérifier les paiements
                    var customerPayments = PaymentService.GetPaymentsByCustomer(customer.Name);
                    if (customerPayments.Any())
                    {
                        result.AddError($"Le client '{customer.Name}' ne peut pas être supprimé car il a {customerPayments.Count} paiement(s)");
                        result.AddConstraintDetail("Paiements", string.Join(", ", customerPayments.Select(p => p.PaymentId)));
                    }

                    // Vérifier les interactions
                    var customerInteractions = InteractionService.GetInteractionsByCustomer(customerId);
                    if (customerInteractions.Any())
                    {
                        result.AddError($"Le client '{customer.Name}' ne peut pas être supprimé car il a {customerInteractions.Count} interaction(s)");
                        result.AddConstraintDetail("Interactions", $"{customerInteractions.Count} interactions enregistrées");
                    }

                    // Vérifier les campagnes marketing
                    var linkedCampaigns = GetMarketingCampaignsLinkedToCustomer(customerId);
                    if (linkedCampaigns.Any())
                    {
                        result.AddError($"Le client '{customer.Name}' ne peut pas être supprimé car il est lié à {linkedCampaigns.Count} campagne(s) marketing");
                        result.AddConstraintDetail("Campagnes marketing", string.Join(", ", linkedCampaigns.Select(c => c.Name)));
                    }
                });

                ServiceLogger.LogInfo("DeletionConstraintsService", "ValidateCustomerDeletion",
                    $"Validation de suppression pour le client {customer.Name}: {(result.IsValid ? "Autorisée" : "Refusée")}");

                return result;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DeletionConstraintsService", "ValidateCustomerDeletion",
                    $"Erreur lors de la validation de suppression du client {customerId}", ex);
                result.AddError("Erreur lors de la validation des contraintes de suppression");
                return result;
            }
        }

        /// <summary>
        /// Supprime un client après validation des contraintes
        /// </summary>
        /// <param name="customerId">ID du client à supprimer</param>
        /// <returns>True si la suppression a réussi</returns>
        public static async Task<bool> DeleteCustomerWithConstraintsAsync(string customerId)
        {
            try
            {
                var validationResult = await ValidateCustomerDeletionAsync(customerId);
                if (!validationResult.IsValid)
                {
                    var customer = CustomerService.GetCustomerById(customerId);
                    ServiceLogger.LogWarning("DeletionConstraintsService", "DeleteCustomerWithConstraints",
                        $"Suppression refusée pour le client {customer?.Name}: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                // Use reflection to access the private _customers field
                var customerServiceType = typeof(CustomerService);
                var customersField = customerServiceType.GetField("_customers", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                if (customersField != null)
                {
                    var customers = (List<Customer>)customersField.GetValue(null)!;
                    var customer = customers.FirstOrDefault(c => c.CustomerId == customerId);
                    if (customer != null)
                    {
                        customers.Remove(customer);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DeletionConstraintsService", "DeleteCustomerWithConstraints",
                    $"Erreur lors de la suppression du client {customerId}", ex);
                return false;
            }
        }

        #endregion

        #region Invoice Deletion Constraints

        /// <summary>
        /// Vérifie si une facture peut être supprimée selon les contraintes métier
        /// Exigence 9.1: Implémenter les contraintes de suppression pour factures non payées
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture à supprimer</param>
        /// <returns>Résultat de validation avec détails des contraintes</returns>
        public static async Task<DeletionValidationResult> ValidateInvoiceDeletionAsync(string invoiceNumber)
        {
            var result = new DeletionValidationResult();

            try
            {
                if (string.IsNullOrWhiteSpace(invoiceNumber))
                {
                    result.AddError("Le numéro de facture est requis");
                    return result;
                }

                var invoice = InvoiceService.GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                {
                    result.AddError($"La facture '{invoiceNumber}' n'existe pas");
                    return result;
                }

                await Task.Run(() =>
                {
                    // Vérifier si la facture est entièrement payée
                    if (!invoice.IsFullyPaid)
                    {
                        result.AddError($"La facture '{invoiceNumber}' ne peut pas être supprimée car elle n'est pas entièrement payée (Solde restant: {invoice.AmountDue:C})");
                        result.AddConstraintDetail("Statut de paiement", $"Montant payé: {invoice.AmountPaid:C}, Montant dû: {invoice.AmountDue:C}");
                    }

                    // Vérifier les paiements associés
                    var invoicePayments = PaymentService.GetPaymentsByInvoice(invoiceNumber);
                    if (invoicePayments.Any(p => p.Status == "Reçu"))
                    {
                        var receivedPayments = invoicePayments.Where(p => p.Status == "Reçu").ToList();
                        result.AddError($"La facture '{invoiceNumber}' ne peut pas être supprimée car elle a {receivedPayments.Count} paiement(s) reçu(s)");
                        result.AddConstraintDetail("Paiements reçus", string.Join(", ", receivedPayments.Select(p => $"{p.PaymentId} ({p.Amount:C})")));
                    }

                    // Vérifier les liens avec les ventes
                    if (invoice.Sale != null)
                    {
                        result.AddConstraintDetail("Vente liée", $"Vente {invoice.Sale.SaleId}");
                    }
                });

                ServiceLogger.LogInfo("DeletionConstraintsService", "ValidateInvoiceDeletion",
                    $"Validation de suppression pour la facture {invoiceNumber}: {(result.IsValid ? "Autorisée" : "Refusée")}");

                return result;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DeletionConstraintsService", "ValidateInvoiceDeletion",
                    $"Erreur lors de la validation de suppression de la facture {invoiceNumber}", ex);
                result.AddError("Erreur lors de la validation des contraintes de suppression");
                return result;
            }
        }

        /// <summary>
        /// Supprime une facture après validation des contraintes
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture à supprimer</param>
        /// <returns>True si la suppression a réussi</returns>
        public static async Task<bool> DeleteInvoiceWithConstraintsAsync(string invoiceNumber)
        {
            try
            {
                var validationResult = await ValidateInvoiceDeletionAsync(invoiceNumber);
                if (!validationResult.IsValid)
                {
                    ServiceLogger.LogWarning("DeletionConstraintsService", "DeleteInvoiceWithConstraints",
                        $"Suppression refusée pour la facture {invoiceNumber}: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                // Use reflection to access the private _invoices field
                var invoiceServiceType = typeof(InvoiceService);
                var invoicesField = invoiceServiceType.GetField("_invoices", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                if (invoicesField != null)
                {
                    var invoices = (List<Invoice>)invoicesField.GetValue(null)!;
                    var invoice = invoices.FirstOrDefault(i => i.InvoiceNumber == invoiceNumber);
                    if (invoice != null)
                    {
                        invoices.Remove(invoice);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DeletionConstraintsService", "DeleteInvoiceWithConstraints",
                    $"Erreur lors de la suppression de la facture {invoiceNumber}", ex);
                return false;
            }
        }

        #endregion

        #region Referential Integrity Validation

        /// <summary>
        /// Valide l'intégrité référentielle générale du système
        /// Exigence 9.6: Ajouter la validation des contraintes référentielles
        /// </summary>
        /// <returns>Résultat de validation avec détails des problèmes d'intégrité</returns>
        public static async Task<ReferentialIntegrityResult> ValidateReferentialIntegrityAsync()
        {
            var result = new ReferentialIntegrityResult();

            try
            {
                await Task.Run(() =>
                {
                    // Vérifier l'intégrité des produits
                    ValidateProductReferentialIntegrity(result);

                    // Vérifier l'intégrité des clients
                    ValidateCustomerReferentialIntegrity(result);

                    // Vérifier l'intégrité des factures
                    ValidateInvoiceReferentialIntegrity(result);

                    // Vérifier l'intégrité des paiements
                    ValidatePaymentReferentialIntegrity(result);

                    // Vérifier l'intégrité des ventes
                    ValidateSaleReferentialIntegrity(result);

                    // Vérifier l'intégrité des interactions
                    ValidateInteractionReferentialIntegrity(result);
                });

                ServiceLogger.LogInfo("DeletionConstraintsService", "ValidateReferentialIntegrity",
                    $"Validation d'intégrité référentielle: {result.IssueCount} problème(s) détecté(s)");

                return result;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DeletionConstraintsService", "ValidateReferentialIntegrity",
                    "Erreur lors de la validation d'intégrité référentielle", ex);
                result.AddIssue("Système", "Erreur lors de la validation d'intégrité référentielle");
                return result;
            }
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Obtient les factures liées à un produit
        /// </summary>
        private static List<Invoice> GetInvoicesLinkedToProduct(string sku)
        {
            var allInvoices = InvoiceService.GetAllInvoices();
            return allInvoices.Where(invoice =>
                invoice.LineItems != null &&
                invoice.LineItems.Any(line => line.ProductSKU.Equals(sku, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        /// <summary>
        /// Obtient les ventes liées à un produit
        /// </summary>
        private static List<Sale> GetSalesLinkedToProduct(string sku)
        {
            var allSales = SaleService.GetAllSales();
            return allSales.Where(sale =>
                sale.Items != null &&
                sale.Items.Any(item => item.ProductSku.Equals(sku, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        /// <summary>
        /// Obtient les commandes d'achat liées à un produit
        /// Note: Désactivé temporairement car PurchaseOrderService n'est pas encore implémenté
        /// </summary>
        private static List<object> GetPurchaseOrdersLinkedToProduct(string sku)
        {
            // Pour l'instant, retourner une liste vide
            return new List<object>();
        }

        /// <summary>
        /// Obtient les campagnes marketing liées à un client
        /// </summary>
        private static List<MarketingCampaign> GetMarketingCampaignsLinkedToCustomer(string customerId)
        {
            // Note: Cette méthode nécessiterait une liaison entre campagnes et clients
            // Pour l'instant, retourner une liste vide
            return new List<MarketingCampaign>();
        }

        /// <summary>
        /// Valide l'intégrité référentielle des produits
        /// </summary>
        private static void ValidateProductReferentialIntegrity(ReferentialIntegrityResult result)
        {
            var allProducts = ProductService.GetAllProducts();
            var allSales = SaleService.GetAllSales();
            var allInvoices = InvoiceService.GetAllInvoices();

            foreach (var sale in allSales)
            {
                if (sale.Items != null)
                {
                    foreach (var item in sale.Items)
                    {
                        var product = allProducts.FirstOrDefault(p => p.SKU.Equals(item.ProductSku, StringComparison.OrdinalIgnoreCase));
                        if (product == null)
                        {
                            result.AddIssue("Vente", $"Vente {sale.SaleId} référence un produit inexistant: {item.ProductSku}");
                        }
                    }
                }
            }

            foreach (var invoice in allInvoices)
            {
                if (invoice.LineItems != null)
                {
                    foreach (var line in invoice.LineItems)
                    {
                        var product = allProducts.FirstOrDefault(p => p.SKU.Equals(line.ProductSKU, StringComparison.OrdinalIgnoreCase));
                        if (product == null)
                        {
                            result.AddIssue("Facture", $"Facture {invoice.InvoiceNumber} référence un produit inexistant: {line.ProductSKU}");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Valide l'intégrité référentielle des clients
        /// </summary>
        private static void ValidateCustomerReferentialIntegrity(ReferentialIntegrityResult result)
        {
            var allCustomers = CustomerService.GetAllCustomers();
            var allSales = SaleService.GetAllSales();
            var allInvoices = InvoiceService.GetAllInvoices();
            var allPayments = PaymentService.GetAllPayments();

            foreach (var sale in allSales)
            {
                var customer = allCustomers.FirstOrDefault(c => c.Name.Equals(sale.CustomerName, StringComparison.OrdinalIgnoreCase));
                if (customer == null)
                {
                    result.AddIssue("Vente", $"Vente {sale.SaleId} référence un client inexistant: {sale.CustomerName}");
                }
            }

            foreach (var invoice in allInvoices)
            {
                var customer = allCustomers.FirstOrDefault(c => c.Name.Equals(invoice.CustomerName, StringComparison.OrdinalIgnoreCase));
                if (customer == null)
                {
                    result.AddIssue("Facture", $"Facture {invoice.InvoiceNumber} référence un client inexistant: {invoice.CustomerName}");
                }
            }

            foreach (var payment in allPayments)
            {
                var customer = allCustomers.FirstOrDefault(c => c.Name.Equals(payment.CustomerName, StringComparison.OrdinalIgnoreCase));
                if (customer == null)
                {
                    result.AddIssue("Paiement", $"Paiement {payment.PaymentId} référence un client inexistant: {payment.CustomerName}");
                }
            }
        }

        /// <summary>
        /// Valide l'intégrité référentielle des factures
        /// </summary>
        private static void ValidateInvoiceReferentialIntegrity(ReferentialIntegrityResult result)
        {
            var allInvoices = InvoiceService.GetAllInvoices();
            var allPayments = PaymentService.GetAllPayments();

            foreach (var payment in allPayments)
            {
                if (!string.IsNullOrEmpty(payment.InvoiceNumber))
                {
                    var invoice = allInvoices.FirstOrDefault(i => i.InvoiceNumber.Equals(payment.InvoiceNumber, StringComparison.OrdinalIgnoreCase));
                    if (invoice == null)
                    {
                        result.AddIssue("Paiement", $"Paiement {payment.PaymentId} référence une facture inexistante: {payment.InvoiceNumber}");
                    }
                }
            }
        }

        /// <summary>
        /// Valide l'intégrité référentielle des paiements
        /// </summary>
        private static void ValidatePaymentReferentialIntegrity(ReferentialIntegrityResult result)
        {
            var allPayments = PaymentService.GetAllPayments();
            var allInvoices = InvoiceService.GetAllInvoices();

            foreach (var payment in allPayments)
            {
                if (!string.IsNullOrEmpty(payment.InvoiceNumber))
                {
                    var invoice = allInvoices.FirstOrDefault(i => i.InvoiceNumber.Equals(payment.InvoiceNumber, StringComparison.OrdinalIgnoreCase));
                    if (invoice != null)
                    {
                        // Vérifier que le client correspond
                        if (!invoice.CustomerName.Equals(payment.CustomerName, StringComparison.OrdinalIgnoreCase))
                        {
                            result.AddIssue("Paiement", $"Paiement {payment.PaymentId}: client du paiement ({payment.CustomerName}) ne correspond pas au client de la facture ({invoice.CustomerName})");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Valide l'intégrité référentielle des ventes
        /// </summary>
        private static void ValidateSaleReferentialIntegrity(ReferentialIntegrityResult result)
        {
            var allSales = SaleService.GetAllSales();
            var allInvoices = InvoiceService.GetAllInvoices();

            foreach (var sale in allSales)
            {
                // Vérifier si une facture existe pour cette vente
                var linkedInvoice = allInvoices.FirstOrDefault(i => i.Sale?.SaleId == sale.SaleId);
                if (linkedInvoice != null)
                {
                    // Vérifier que le client correspond
                    if (!linkedInvoice.CustomerName.Equals(sale.CustomerName, StringComparison.OrdinalIgnoreCase))
                    {
                        result.AddIssue("Vente", $"Vente {sale.SaleId}: client de la vente ({sale.CustomerName}) ne correspond pas au client de la facture ({linkedInvoice.CustomerName})");
                    }
                }
            }
        }

        /// <summary>
        /// Valide l'intégrité référentielle des interactions
        /// </summary>
        private static void ValidateInteractionReferentialIntegrity(ReferentialIntegrityResult result)
        {
            var allCustomers = CustomerService.GetAllCustomers();
            var allInteractions = InteractionService.GetAllInteractions();

            foreach (var interaction in allInteractions)
            {
                var customer = allCustomers.FirstOrDefault(c => c.CustomerId.Equals(interaction.CustomerId, StringComparison.OrdinalIgnoreCase));
                if (customer == null)
                {
                    result.AddIssue("Interaction", $"Interaction {interaction.InteractionId} référence un client inexistant: {interaction.CustomerId}");
                }
            }
        }

        #endregion
    }

    /// <summary>
    /// Résultat de validation de suppression avec détails des contraintes
    /// </summary>
    public class DeletionValidationResult
    {
        public List<string> Errors { get; private set; } = new List<string>();
        public Dictionary<string, string> ConstraintDetails { get; private set; } = new Dictionary<string, string>();
        public bool IsValid => !Errors.Any();

        public void AddError(string error)
        {
            Errors.Add(error);
        }

        public void AddConstraintDetail(string constraint, string detail)
        {
            ConstraintDetails[constraint] = detail;
        }
    }

    /// <summary>
    /// Résultat de validation d'intégrité référentielle
    /// </summary>
    public class ReferentialIntegrityResult
    {
        public List<ReferentialIntegrityIssue> Issues { get; private set; } = new List<ReferentialIntegrityIssue>();
        public int IssueCount => Issues.Count;
        public bool HasIssues => Issues.Any();

        public void AddIssue(string entityType, string description)
        {
            Issues.Add(new ReferentialIntegrityIssue
            {
                EntityType = entityType,
                Description = description,
                DetectedAt = DateTime.Now
            });
        }
    }

    /// <summary>
    /// Problème d'intégrité référentielle
    /// </summary>
    public class ReferentialIntegrityIssue
    {
        public string EntityType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DetectedAt { get; set; }
    }
}