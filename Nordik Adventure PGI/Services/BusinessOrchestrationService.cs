using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service d'orchestration inter-modules pour coordonner les opérations métier complexes
    /// Exigences : 8.1, 8.2, 8.3, 8.4, 8.5, 8.6
    /// </summary>
    public static class BusinessOrchestrationService
    {
        private static readonly object _lockObject = new object();

        /// <summary>
        /// Traite une vente complète avec coordination entre tous les modules
        /// Exigences 8.1, 8.2: Coordination automatique entre modules lors d'une vente
        /// </summary>
        /// <param name="sale">Vente à traiter</param>
        /// <returns>Résultat du traitement avec facture générée</returns>
        public static async Task<SaleProcessingResult> ProcessSaleAsync(Sale sale)
        {
            var result = new SaleProcessingResult { Success = false };
            
            try
            {
                lock (_lockObject)
                {
                    ServiceLogger.LogInfo("BusinessOrchestrationService", "ProcessSale", 
                        $"Début du traitement de la vente {sale.SaleId} pour {sale.CustomerName}");

                    // 1. Valider la vente et la disponibilité des stocks
                    if (!ValidateSalePrerequisites(sale, result))
                    {
                        return result;
                    }

                    // 2. Vérifier et traiter le statut client (Prospect → Actif)
                    ProcessCustomerStatusForSale(sale.CustomerName, result);

                    // 3. Créer la vente dans le système
                    SaleService.CreateSale(sale);
                    result.SaleCreated = true;

                    // 4. Traiter les mouvements de stock
                    ProcessStockMovementsForSale(sale, result);

                    // 5. Générer la facture automatiquement
                    GenerateInvoiceForSale(sale, result);

                    // 6. Enregistrer l'interaction CRM automatique
                    RecordCrmInteractionForSale(sale, result);

                    // 7. Mettre à jour les statistiques client
                    UpdateCustomerStatisticsAfterSale(sale, result);

                    // 8. Vérifier les changements de statut de fidélité
                    CheckCustomerLoyaltyStatus(sale.CustomerName, result);

                    result.Success = true;
                    result.Message = $"Vente {sale.SaleId} traitée avec succès";

                    ServiceLogger.LogCritical("BusinessOrchestrationService", "ProcessSale", 
                        $"Vente {sale.SaleId} traitée avec succès - Facture: {result.InvoiceNumber}, Total: {sale.Total:C}");

                    return result;
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ProcessSale", 
                    $"Erreur lors du traitement de la vente {sale.SaleId}", ex);

                result.Success = false;
                result.Message = $"Erreur lors du traitement: {ex.Message}";
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Erreur lors du traitement complet de la vente", ex);
            }
        }

        /// <summary>
        /// Traite un achat fournisseur complet avec mise à jour du stock
        /// Exigence 8.3: Augmentation automatique du stock lors des achats fournisseurs
        /// </summary>
        /// <param name="purchaseOrder">Bon de commande d'achat</param>
        /// <returns>Résultat du traitement</returns>
        public static async Task<PurchaseProcessingResult> ProcessPurchaseOrderAsync(PurchaseOrder purchaseOrder)
        {
            var result = new PurchaseProcessingResult { Success = false };
            
            try
            {
                lock (_lockObject)
                {
                    ServiceLogger.LogInfo("BusinessOrchestrationService", "ProcessPurchaseOrder", 
                        $"Début du traitement de l'achat {purchaseOrder.PurchaseOrderId}");

                    // 1. Valider le bon de commande
                    if (!ValidatePurchaseOrderPrerequisites(purchaseOrder, result))
                    {
                        return result;
                    }

                    // 2. Traiter la réception des articles et mettre à jour le stock
                    ProcessPurchaseReceipt(purchaseOrder, result);

                    // 3. Résoudre les alertes de stock si applicable
                    ResolveStockAlertsAfterPurchase(purchaseOrder, result);

                    result.Success = true;
                    result.Message = $"Achat {purchaseOrder.PurchaseOrderId} traité avec succès";

                    ServiceLogger.LogCritical("BusinessOrchestrationService", "ProcessPurchaseOrder", 
                        $"Achat {purchaseOrder.PurchaseOrderId} traité avec succès - {purchaseOrder.Items.Count} articles reçus");

                    return result;
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ProcessPurchaseOrder", 
                    $"Erreur lors du traitement de l'achat {purchaseOrder.PurchaseOrderId}", ex);

                result.Success = false;
                result.Message = $"Erreur lors du traitement: {ex.Message}";
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Erreur lors du traitement complet de l'achat", ex);
            }
        }

        /// <summary>
        /// Traite un paiement complet avec mise à jour des statuts
        /// Exigence 3.7: Mise à jour automatique du statut de facture lors des paiements
        /// </summary>
        /// <param name="payment">Paiement à traiter</param>
        /// <returns>Résultat du traitement</returns>
        public static async Task<PaymentProcessingResult> ProcessPaymentAsync(Payment payment)
        {
            var result = new PaymentProcessingResult { Success = false };
            
            try
            {
                lock (_lockObject)
                {
                    ServiceLogger.LogInfo("BusinessOrchestrationService", "ProcessPayment", 
                        $"Début du traitement du paiement {payment.PaymentId} pour la facture {payment.InvoiceNumber}");

                    // 1. Valider le paiement
                    if (!ValidatePaymentPrerequisites(payment, result))
                    {
                        return result;
                    }

                    // 2. Enregistrer le paiement
                    PaymentService.RecordPayment(payment);
                    result.PaymentRecorded = true;

                    // 3. Mettre à jour le statut de la facture
                    UpdateInvoiceStatusAfterPayment(payment, result);

                    // 4. Enregistrer l'interaction CRM pour le paiement
                    RecordCrmInteractionForPayment(payment, result);

                    result.Success = true;
                    result.Message = $"Paiement {payment.PaymentId} traité avec succès";

                    ServiceLogger.LogCritical("BusinessOrchestrationService", "ProcessPayment", 
                        $"Paiement {payment.PaymentId} traité avec succès - Montant: {payment.Amount:C}");

                    return result;
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ProcessPayment", 
                    $"Erreur lors du traitement du paiement {payment.PaymentId}", ex);

                result.Success = false;
                result.Message = $"Erreur lors du traitement: {ex.Message}";
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Erreur lors du traitement complet du paiement", ex);
            }
        }

        /// <summary>
        /// Synchronise les données entre tous les modules
        /// Exigence 8.4: Synchronisation des données entre modules
        /// </summary>
        /// <returns>Résultat de la synchronisation</returns>
        public static async Task<DataSynchronizationResult> SynchronizeAllDataAsync()
        {
            var result = new DataSynchronizationResult { Success = false };
            
            try
            {
                ServiceLogger.LogInfo("BusinessOrchestrationService", "SynchronizeAllData", 
                    "Début de la synchronisation des données inter-modules");

                // 1. Synchroniser les statistiques clients avec les ventes
                CustomerService.RecalculateAllCustomerStatistics();
                var customers = CustomerService.GetAllCustomers();
                result.CustomersUpdated = customers.Count;

                // 2. Synchroniser les stocks avec les ventes et achats
                ProductService.SynchronizeStockWithSales();
                var products = ProductService.GetAllProducts();
                result.ProductsUpdated = products.Count;

                // 3. Vérifier les alertes de stock
                await StockMovementService.CheckAllReorderAlertsAsync();
                var activeAlerts = StockMovementService.GetActiveStockAlerts();
                result.ActiveAlertsCount = activeAlerts.Count;

                result.Success = true;
                result.Message = "Synchronisation complétée avec succès";

                ServiceLogger.LogCritical("BusinessOrchestrationService", "SynchronizeAllData", 
                    $"Synchronisation terminée - {result.CustomersUpdated} clients, {result.ProductsUpdated} produits");

                return result;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "SynchronizeAllData", 
                    "Erreur lors de la synchronisation des données", ex);

                result.Success = false;
                result.Message = $"Erreur lors de la synchronisation: {ex.Message}";
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la synchronisation des données", ex);
            }
        }

        #region Méthodes Privées

        private static bool ValidateSalePrerequisites(Sale sale, SaleProcessingResult result)
        {
            try
            {
                var customer = CustomerService.GetCustomerByName(sale.CustomerName);
                if (customer == null)
                {
                    result.Message = $"Client '{sale.CustomerName}' non trouvé";
                    return false;
                }

                if (!CustomerService.CanCreateOrder(customer.CustomerId))
                {
                    result.Message = $"Le client {sale.CustomerName} ne peut pas passer de commande (statut: {customer.Status})";
                    return false;
                }

                if (!InvoiceService.ValidateStockAvailabilityForSale(sale))
                {
                    result.Message = "Stock insuffisant pour un ou plusieurs produits";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ValidateSalePrerequisites", 
                    "Erreur lors de la validation des prérequis", ex);
                result.Message = $"Erreur de validation: {ex.Message}";
                return false;
            }
        }

        private static void ProcessCustomerStatusForSale(string customerName, SaleProcessingResult result)
        {
            try
            {
                var customer = CustomerService.GetCustomerByName(customerName);
                if (customer != null && customer.Status == CustomerStatus.Prospect)
                {
                    CustomerService.ProcessFirstOrder(customer.CustomerId);
                    result.CustomerStatusChanged = true;
                    result.NewCustomerStatus = CustomerStatus.Actif;
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ProcessCustomerStatusForSale", 
                    $"Erreur lors du traitement du statut client pour {customerName}", ex);
            }
        }

        private static void ProcessStockMovementsForSale(Sale sale, SaleProcessingResult result)
        {
            try
            {
                var success = StockMovementService.ProcessSaleMovementsAsync(sale.SaleId, sale.Items).Result;
                if (success)
                {
                    result.StockUpdated = true;
                }
                else
                {
                    throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                        "Échec du traitement des mouvements de stock");
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ProcessStockMovementsForSale", 
                    $"Erreur lors du traitement des mouvements de stock pour {sale.SaleId}", ex);
                throw;
            }
        }

        private static void GenerateInvoiceForSale(Sale sale, SaleProcessingResult result)
        {
            try
            {
                var invoice = InvoiceService.CreateInvoiceFromSale(sale);
                result.InvoiceGenerated = true;
                result.InvoiceNumber = invoice.InvoiceNumber;
                result.GeneratedInvoice = invoice;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "GenerateInvoiceForSale", 
                    $"Erreur lors de la génération de facture pour {sale.SaleId}", ex);
                throw;
            }
        }

        private static void RecordCrmInteractionForSale(Sale sale, SaleProcessingResult result)
        {
            try
            {
                var customer = CustomerService.GetCustomerByName(sale.CustomerName);
                if (customer != null)
                {
                    var interaction = new CustomerInteraction
                    {
                        InteractionId = Guid.NewGuid().ToString(),
                        CustomerId = customer.CustomerId,
                        Date = DateTime.Now,
                        Type = "Vente",
                        Subject = $"Vente {sale.SaleId}",
                        Description = $"Vente automatique - {sale.Items.Count} articles, Total: {sale.Total:C}",
                        CreatedBy = "Système",
                        IsSystemGenerated = true
                    };

                    InteractionService.CreateInteraction(interaction);
                    result.CrmInteractionRecorded = true;
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "RecordCrmInteractionForSale", 
                    $"Erreur lors de l'enregistrement de l'interaction CRM pour {sale.SaleId}", ex);
            }
        }

        private static void UpdateCustomerStatisticsAfterSale(Sale sale, SaleProcessingResult result)
        {
            try
            {
                CustomerService.UpdateCustomerAfterSale(sale.CustomerName, sale.Total);
                result.CustomerStatisticsUpdated = true;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "UpdateCustomerStatisticsAfterSale", 
                    $"Erreur lors de la mise à jour des statistiques pour {sale.CustomerName}", ex);
            }
        }

        private static void CheckCustomerLoyaltyStatus(string customerName, SaleProcessingResult result)
        {
            try
            {
                var customer = CustomerService.GetCustomerByName(customerName);
                if (customer != null)
                {
                    var oldStatus = customer.Status;
                    CustomerService.CheckLoyaltyStatus(customer.CustomerId);
                    
                    if (customer.Status != oldStatus)
                    {
                        result.CustomerStatusChanged = true;
                        result.NewCustomerStatus = customer.Status;
                    }
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "CheckCustomerLoyaltyStatus", 
                    $"Erreur lors de la vérification du statut de fidélité pour {customerName}", ex);
            }
        }

        private static bool ValidatePurchaseOrderPrerequisites(PurchaseOrder purchaseOrder, PurchaseProcessingResult result)
        {
            try
            {
                if (purchaseOrder.Items == null || !purchaseOrder.Items.Any())
                {
                    result.Message = "L'achat doit contenir au moins un article";
                    return false;
                }

                foreach (var item in purchaseOrder.Items)
                {
                    var product = ProductService.GetProductBySku(item.ProductSku);
                    if (product == null)
                    {
                        result.Message = $"Produit non trouvé: {item.ProductSku}";
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ValidatePurchaseOrderPrerequisites", 
                    "Erreur lors de la validation des prérequis d'achat", ex);
                result.Message = $"Erreur de validation: {ex.Message}";
                return false;
            }
        }

        private static void ProcessPurchaseReceipt(PurchaseOrder purchaseOrder, PurchaseProcessingResult result)
        {
            try
            {
                var success = StockMovementService.ProcessPurchaseReceiptAsync(
                    purchaseOrder.PurchaseOrderId, purchaseOrder.Items).Result;
                
                if (success)
                {
                    result.StockUpdated = true;
                    result.ItemsReceived = purchaseOrder.Items.Count;
                }
                else
                {
                    throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                        "Échec du traitement de la réception");
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ProcessPurchaseReceipt", 
                    $"Erreur lors du traitement de la réception pour {purchaseOrder.PurchaseOrderId}", ex);
                throw;
            }
        }

        private static void ResolveStockAlertsAfterPurchase(PurchaseOrder purchaseOrder, PurchaseProcessingResult result)
        {
            try
            {
                var alertsResolved = 0;
                var activeAlerts = StockMovementService.GetActiveStockAlerts();

                foreach (var item in purchaseOrder.Items)
                {
                    var productAlerts = activeAlerts.Where(a => a.ProductSKU == item.ProductSku).ToList();
                    foreach (var alert in productAlerts)
                    {
                        if (StockMovementService.ResolveStockAlert(alert.AlertId, "SYSTEM", 
                            $"Résolu automatiquement suite à la réception {purchaseOrder.PurchaseOrderId}"))
                        {
                            alertsResolved++;
                        }
                    }
                }

                result.AlertsResolved = alertsResolved;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ResolveStockAlertsAfterPurchase", 
                    $"Erreur lors de la résolution des alertes pour {purchaseOrder.PurchaseOrderId}", ex);
            }
        }

        private static bool ValidatePaymentPrerequisites(Payment payment, PaymentProcessingResult result)
        {
            try
            {
                var invoice = InvoiceService.GetInvoiceByNumber(payment.InvoiceNumber);
                if (invoice == null)
                {
                    result.Message = $"Facture non trouvée: {payment.InvoiceNumber}";
                    return false;
                }

                if (payment.Amount > invoice.AmountDue)
                {
                    result.Message = $"Le paiement ({payment.Amount:C}) dépasse le montant dû ({invoice.AmountDue:C})";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "ValidatePaymentPrerequisites", 
                    "Erreur lors de la validation des prérequis de paiement", ex);
                result.Message = $"Erreur de validation: {ex.Message}";
                return false;
            }
        }

        private static void UpdateInvoiceStatusAfterPayment(Payment payment, PaymentProcessingResult result)
        {
            try
            {
                var newStatus = InvoiceService.UpdateInvoiceStatusAfterPayment(payment.InvoiceNumber, payment.Amount);
                result.InvoiceStatusUpdated = true;
                result.NewInvoiceStatus = newStatus;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "UpdateInvoiceStatusAfterPayment", 
                    $"Erreur lors de la mise à jour du statut de la facture {payment.InvoiceNumber}", ex);
                throw;
            }
        }

        private static void RecordCrmInteractionForPayment(Payment payment, PaymentProcessingResult result)
        {
            try
            {
                var invoice = InvoiceService.GetInvoiceByNumber(payment.InvoiceNumber);
                if (invoice != null)
                {
                    var customer = CustomerService.GetCustomerByName(invoice.CustomerName);
                    if (customer != null)
                    {
                        var interaction = new CustomerInteraction
                        {
                            InteractionId = Guid.NewGuid().ToString(),
                            CustomerId = customer.CustomerId,
                            Date = DateTime.Now,
                            Type = "Paiement",
                            Subject = $"Paiement {payment.PaymentId}",
                            Description = $"Paiement reçu - Montant: {payment.Amount:C}, Méthode: {payment.PaymentMethod}",
                            CreatedBy = "Système",
                            IsSystemGenerated = true
                        };

                        InteractionService.CreateInteraction(interaction);
                        result.CrmInteractionRecorded = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("BusinessOrchestrationService", "RecordCrmInteractionForPayment", 
                    $"Erreur lors de l'enregistrement de l'interaction CRM pour {payment.PaymentId}", ex);
            }
        }

        #endregion
    }

    #region Classes de Résultats

    /// <summary>
    /// Résultat du traitement d'une vente
    /// </summary>
    public class SaleProcessingResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool SaleCreated { get; set; }
        public bool StockUpdated { get; set; }
        public bool InvoiceGenerated { get; set; }
        public string? InvoiceNumber { get; set; }
        public Invoice? GeneratedInvoice { get; set; }
        public bool CrmInteractionRecorded { get; set; }
        public bool CustomerStatisticsUpdated { get; set; }
        public bool CustomerStatusChanged { get; set; }
        public CustomerStatus? NewCustomerStatus { get; set; }
    }

    /// <summary>
    /// Résultat du traitement d'un achat fournisseur
    /// </summary>
    public class PurchaseProcessingResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool StockUpdated { get; set; }
        public int ItemsReceived { get; set; }
        public int AlertsResolved { get; set; }
        public bool SupplierInformationUpdated { get; set; }
    }

    /// <summary>
    /// Résultat du traitement d'un paiement
    /// </summary>
    public class PaymentProcessingResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool PaymentRecorded { get; set; }
        public bool InvoiceStatusUpdated { get; set; }
        public string? NewInvoiceStatus { get; set; }
        public bool CrmInteractionRecorded { get; set; }
        public bool CustomerCanCreateNewOrders { get; set; }
    }

    /// <summary>
    /// Résultat de la synchronisation des données
    /// </summary>
    public class DataSynchronizationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int CustomersUpdated { get; set; }
        public int ProductsUpdated { get; set; }
        public int InvoicesUpdated { get; set; }
        public int ActiveAlertsCount { get; set; }
        public DateTime SynchronizationTime { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Représente un bon de commande d'achat
    /// </summary>
    public class PurchaseOrder
    {
        public string PurchaseOrderId { get; set; } = string.Empty;
        public string SupplierId { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public DateTime ExpectedDeliveryDate { get; set; }
        public List<PurchaseItem> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "En attente";
        public string Notes { get; set; } = string.Empty;
    }

    #endregion
}