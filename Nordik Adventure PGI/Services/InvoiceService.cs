using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les factures
    /// </summary>
    public static class InvoiceService
    {
        private static List<Invoice> _invoices = new();
        private static int _nextInvoiceNumber = 1;

        static InvoiceService()
        {
            LoadSampleInvoices();
        }

        /// <summary>
        /// Obtient toutes les factures
        /// </summary>
        public static List<Invoice> GetAllInvoices()
        {
            try
            {
                ServiceLogger.LogInfo("InvoiceService", "GetAllInvoices", $"Récupération de {_invoices.Count} factures");
                return _invoices.ToList();
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "GetAllInvoices", "Erreur lors de la récupération des factures", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la récupération des factures", ex);
            }
        }

        /// <summary>
        /// Trouve une facture par son numéro
        /// </summary>
        public static Invoice? GetInvoiceByNumber(string invoiceNumber)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(invoiceNumber, nameof(invoiceNumber));

                var invoice = _invoices.FirstOrDefault(i => i.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase));
                if (invoice == null)
                {
                    ServiceLogger.LogWarning("InvoiceService", "GetInvoiceByNumber", $"Facture non trouvée: {invoiceNumber}");
                }
                else
                {
                    ServiceLogger.LogInfo("InvoiceService", "GetInvoiceByNumber", $"Facture trouvée: {invoiceNumber}");
                }

                return invoice;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "GetInvoiceByNumber", $"Erreur lors de la recherche de la facture {invoiceNumber}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la recherche de la facture {invoiceNumber}", ex);
            }
        }

        /// <summary>
        /// Crée une nouvelle facture
        /// </summary>
        public static void CreateInvoice(Invoice invoice)
        {
            try
            {
                ValidationHelper.ValidateNotNull(invoice, nameof(invoice));

                // Générer un numéro automatique si nécessaire
                if (string.IsNullOrEmpty(invoice.InvoiceNumber))
                {
                    invoice.InvoiceNumber = GenerateNextInvoiceNumber();
                }

                // Vérifier que le numéro n'existe pas déjà
                if (_invoices.Any(i => i.InvoiceNumber.Equals(invoice.InvoiceNumber, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.DUPLICATE_KEY, 
                        $"Une facture avec le numéro {invoice.InvoiceNumber} existe déjà.");
                }

                // Valider les données de la facture
                ValidateInvoiceData(invoice);

                _invoices.Add(invoice);

                // Déclencher la mise à jour de cohérence des données
                DataConsistencyService.OnInvoiceCreated(invoice);
                
                ServiceLogger.LogCritical("InvoiceService", "CreateInvoice", 
                    $"Facture créée: {invoice.InvoiceNumber} pour {invoice.CustomerName}, montant: {invoice.Sale?.Total:C ?? 0:C}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "CreateInvoice", "Erreur lors de la création de la facture", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la création de la facture", ex);
            }
        }

        /// <summary>
        /// Met à jour une facture existante
        /// </summary>
        public static void UpdateInvoice(Invoice invoice)
        {
            try
            {
                ValidationHelper.ValidateNotNull(invoice, nameof(invoice));
                ValidationHelper.ValidateNotNullOrWhiteSpace(invoice.InvoiceNumber, nameof(invoice.InvoiceNumber));

                var existingInvoice = GetInvoiceByNumber(invoice.InvoiceNumber);
                if (existingInvoice == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Aucune facture trouvée avec le numéro {invoice.InvoiceNumber}.");
                }

                // Valider les données de la facture
                ValidateInvoiceData(invoice);

                // Remplacer la facture existante
                var index = _invoices.IndexOf(existingInvoice);
                _invoices[index] = invoice;
                
                ServiceLogger.LogCritical("InvoiceService", "UpdateInvoice", 
                    $"Facture mise à jour: {invoice.InvoiceNumber}, statut: {invoice.Status}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "UpdateInvoice", $"Erreur lors de la mise à jour de la facture {invoice?.InvoiceNumber}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la mise à jour de la facture {invoice?.InvoiceNumber}", ex);
            }
        }

        /// <summary>
        /// Supprime une facture après validation des contraintes métier
        /// Exigence 9.1: Empêcher la suppression des factures non payées
        /// </summary>
        public static async Task<bool> DeleteInvoiceAsync(string invoiceNumber)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(invoiceNumber, nameof(invoiceNumber));
                
                // Utiliser le nouveau service de contraintes de suppression
                var validationResult = await DeletionConstraintsService.ValidateInvoiceDeletionAsync(invoiceNumber);
                if (!validationResult.IsValid)
                {
                    ServiceLogger.LogWarning("InvoiceService", "DeleteInvoice", 
                        $"Tentative de suppression refusée pour la facture {invoiceNumber} - contraintes métier non respectées: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                var invoice = GetInvoiceByNumber(invoiceNumber);
                if (invoice != null)
                {
                    var result = _invoices.Remove(invoice);
                    if (result)
                    {
                        ServiceLogger.LogCritical("InvoiceService", "DeleteInvoice", 
                            $"Facture supprimée: {invoiceNumber}");
                    }
                    return result;
                }
                return false;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "DeleteInvoice", $"Erreur lors de la suppression de la facture {invoiceNumber}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la suppression de la facture {invoiceNumber}", ex);
            }
        }

        /// <summary>
        /// Supprime une facture (version synchrone pour compatibilité)
        /// </summary>
        [Obsolete("Utiliser DeleteInvoiceAsync pour une validation complète des contraintes métier")]
        public static void DeleteInvoice(string invoiceNumber)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(invoiceNumber, nameof(invoiceNumber));
                
                var invoice = GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Aucune facture trouvée avec le numéro {invoiceNumber}.");
                }

                // Vérifier les contraintes de suppression
                if (!CanDeleteInvoice(invoiceNumber))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION,
                        $"La facture {invoiceNumber} ne peut pas être supprimée car elle n'est pas entièrement payée (Solde restant: {invoice.AmountDue:C})");
                }

                _invoices.Remove(invoice);
                
                ServiceLogger.LogCritical("InvoiceService", "DeleteInvoice", 
                    $"Facture supprimée: {invoiceNumber}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "DeleteInvoice", $"Erreur lors de la suppression de la facture {invoiceNumber}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la suppression de la facture {invoiceNumber}", ex);
            }
        }

        /// <summary>
        /// Obtient les factures d'un client spécifique
        /// </summary>
        public static List<Invoice> GetInvoicesByCustomer(string customerName)
        {
            if (string.IsNullOrEmpty(customerName))
                return new List<Invoice>();

            return _invoices.Where(i => i.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                           .OrderByDescending(i => i.InvoiceDate)
                           .ToList();
        }

        /// <summary>
        /// Obtient les factures en retard de paiement
        /// </summary>
        public static List<Invoice> GetOverdueInvoices()
        {
            var today = DateTime.Now.Date;
            return _invoices.Where(i => i.DueDate.Date < today && 
                                       !i.Status.Equals("Payée", StringComparison.OrdinalIgnoreCase))
                           .OrderBy(i => i.DueDate)
                           .ToList();
        }

        /// <summary>
        /// Obtient les factures par statut
        /// </summary>
        public static List<Invoice> GetInvoicesByStatus(string status)
        {
            if (string.IsNullOrEmpty(status))
                return new List<Invoice>();

            return _invoices.Where(i => i.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                           .OrderByDescending(i => i.InvoiceDate)
                           .ToList();
        }

        /// <summary>
        /// Obtient les factures dans une plage de dates
        /// </summary>
        public static List<Invoice> GetInvoicesByDateRange(DateTime startDate, DateTime endDate)
        {
            return _invoices.Where(i => i.InvoiceDate.Date >= startDate.Date && i.InvoiceDate.Date <= endDate.Date)
                           .OrderByDescending(i => i.InvoiceDate)
                           .ToList();
        }

        /// <summary>
        /// Crée une facture à partir d'une vente avec calculs fiscaux automatiques
        /// Exigences 3.6, 4.1, 4.2: Génération automatique de facture lors d'une vente avec calculs fiscaux
        /// </summary>
        public static Invoice CreateInvoiceFromSale(Sale sale)
        {
            try
            {
                ValidationHelper.ValidateNotNull(sale, nameof(sale));

                // Valider que le stock est suffisant avant de créer la facture
                // Exigence 3.1: Vérifier que le stock est suffisant pour chaque produit
                if (!ValidateStockAvailabilityForSale(sale))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.INSUFFICIENT_STOCK,
                        "Stock insuffisant pour un ou plusieurs produits de la vente");
                }

                // Obtenir les informations du client
                var customer = CustomerService.GetCustomerByName(sale.CustomerName);
                if (customer == null)
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND,
                        $"Le client '{sale.CustomerName}' n'existe pas.");

                var invoice = new Invoice
                {
                    InvoiceNumber = GenerateUniqueInvoiceNumber(),
                    InvoiceDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(30), // Échéance à 30 jours par défaut
                    CustomerName = customer.Name,
                    CustomerAddress = customer.Address,
                    CustomerEmail = customer.Email,
                    CustomerPhone = customer.Phone,
                    Sale = sale,
                    Status = "Non payée",
                    Notes = $"Facture générée automatiquement pour la vente {sale.SaleId}"
                };

                // Créer les lignes de facture à partir des articles de vente
                CreateInvoiceLineItems(invoice, sale);

                // Calculer les taxes automatiquement
                CalculateInvoiceTaxes(invoice);

                CreateInvoice(invoice);
                
                ServiceLogger.LogInfo("InvoiceService", "CreateInvoiceFromSale",
                    $"Facture {invoice.InvoiceNumber} créée automatiquement pour la vente {sale.SaleId}, montant total: {invoice.TotalAmount:C}");
                
                return invoice;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "CreateInvoiceFromSale", 
                    $"Erreur lors de la création de facture pour la vente {sale?.SaleId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR,
                    "Erreur lors de la création automatique de la facture", ex);
            }
        }

        /// <summary>
        /// Met à jour le statut d'une facture
        /// </summary>
        public static void UpdateInvoiceStatus(string invoiceNumber, string newStatus)
        {
            var invoice = GetInvoiceByNumber(invoiceNumber);
            if (invoice == null)
                throw new InvalidOperationException($"Aucune facture trouvée avec le numéro {invoiceNumber}.");

            invoice.Status = newStatus;
        }

        /// <summary>
        /// Calcule le montant total des factures impayées
        /// </summary>
        public static decimal GetTotalOutstandingAmount()
        {
            return _invoices.Where(i => !i.Status.Equals("Payée", StringComparison.OrdinalIgnoreCase))
                           .Sum(i => i.Sale?.Total ?? 0);
        }

        /// <summary>
        /// Obtient les factures récentes (derniers 30 jours)
        /// </summary>
        public static List<Invoice> GetRecentInvoices(int days = 30)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            return _invoices.Where(i => i.InvoiceDate >= cutoffDate)
                           .OrderByDescending(i => i.InvoiceDate)
                           .ToList();
        }

        /// <summary>
        /// Recherche des factures par terme de recherche
        /// </summary>
        public static List<Invoice> SearchInvoices(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return GetAllInvoices();

            var term = searchTerm.ToLower();
            return _invoices.Where(i => 
                i.InvoiceNumber.ToLower().Contains(term) ||
                i.CustomerName.ToLower().Contains(term) ||
                i.Status.ToLower().Contains(term) ||
                (i.Notes != null && i.Notes.ToLower().Contains(term)))
                .OrderByDescending(i => i.InvoiceDate)
                .ToList();
        }

        // ===== NOUVELLES MÉTHODES POUR LES CALCULS FISCAUX =====

        /// <summary>
        /// Calcule automatiquement les taxes TPS (5%) et TVQ (9.975%)
        /// Exigence 4.1: Appliquer TPS = 5% du sous-total et TVQ = 9,975% du sous-total
        /// </summary>
        /// <param name="subtotal">Sous-total avant taxes</param>
        /// <returns>Tuple contenant (TPS, TVQ, Total)</returns>
        public static (decimal TPS, decimal TVQ, decimal Total) CalculateTaxes(decimal subtotal)
        {
            try
            {
                ValidationHelper.ValidateNonNegativeAmount(subtotal, nameof(subtotal));

                // Calcul des taxes selon les taux québécois
                var tps = Math.Round(subtotal * 0.05m, 2);      // TPS = 5%
                var tvq = Math.Round(subtotal * 0.09975m, 2);   // TVQ = 9.975%
                var total = subtotal + tps + tvq;

                ServiceLogger.LogInfo("InvoiceService", "CalculateTaxes",
                    $"Calcul des taxes - Sous-total: {subtotal:C}, TPS: {tps:C}, TVQ: {tvq:C}, Total: {total:C}");

                return (tps, tvq, total);
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "CalculateTaxes", 
                    $"Erreur lors du calcul des taxes pour le sous-total {subtotal:C}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR,
                    "Erreur lors du calcul des taxes", ex);
            }
        }

        /// <summary>
        /// Génère un numéro de facture séquentiel et unique
        /// Exigence 3.3: Numéro de facture unique et séquentiel
        /// </summary>
        /// <returns>Numéro de facture unique</returns>
        public static string GenerateUniqueInvoiceNumber()
        {
            try
            {
                var year = DateTime.Now.Year;
                string invoiceNumber;
                
                do
                {
                    invoiceNumber = $"F-{year}-{_nextInvoiceNumber:D4}";
                    _nextInvoiceNumber++;
                }
                while (_invoices.Any(i => i.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase)));

                ServiceLogger.LogInfo("InvoiceService", "GenerateUniqueInvoiceNumber",
                    $"Numéro de facture généré: {invoiceNumber}");

                return invoiceNumber;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "GenerateUniqueInvoiceNumber", 
                    "Erreur lors de la génération du numéro de facture", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR,
                    "Erreur lors de la génération du numéro de facture", ex);
            }
        }

        /// <summary>
        /// Valide que le stock est suffisant pour une vente avant validation
        /// Exigence 3.1: Vérifier que le stock est suffisant pour chaque produit
        /// </summary>
        /// <param name="sale">Vente à valider</param>
        /// <returns>True si le stock est suffisant</returns>
        public static bool ValidateStockAvailabilityForSale(Sale sale)
        {
            try
            {
                ValidationHelper.ValidateNotNull(sale, nameof(sale));

                if (sale.Items == null || !sale.Items.Any())
                {
                    ServiceLogger.LogWarning("InvoiceService", "ValidateStockAvailabilityForSale",
                        "Aucun article dans la vente");
                    return false;
                }

                foreach (var item in sale.Items)
                {
                    var product = ProductService.GetProductBySku(item.ProductSku);
                    if (product == null)
                    {
                        ServiceLogger.LogWarning("InvoiceService", "ValidateStockAvailabilityForSale",
                            $"Produit non trouvé: {item.ProductSku}");
                        return false;
                    }

                    if (product.AvailableStock < item.Quantity)
                    {
                        ServiceLogger.LogWarning("InvoiceService", "ValidateStockAvailabilityForSale",
                            $"Stock insuffisant pour {item.ProductSku}: disponible={product.AvailableStock}, demandé={item.Quantity}");
                        return false;
                    }
                }

                ServiceLogger.LogInfo("InvoiceService", "ValidateStockAvailabilityForSale",
                    $"Stock suffisant validé pour la vente {sale.SaleId}");
                return true;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "ValidateStockAvailabilityForSale", 
                    $"Erreur lors de la validation du stock pour la vente {sale?.SaleId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR,
                    "Erreur lors de la validation de la disponibilité du stock", ex);
            }
        }

        /// <summary>
        /// Met à jour le statut d'une facture lors d'un paiement
        /// Exigence 3.7: Mise à jour automatique du statut de facture lors des paiements
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture</param>
        /// <param name="paymentAmount">Montant du paiement</param>
        /// <returns>Nouveau statut de la facture</returns>
        public static string UpdateInvoiceStatusAfterPayment(string invoiceNumber, decimal paymentAmount)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(invoiceNumber, nameof(invoiceNumber));
                ValidationHelper.ValidatePositiveAmount(paymentAmount, nameof(paymentAmount));

                var invoice = GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND,
                        $"Facture non trouvée: {invoiceNumber}");
                }

                // Valider que le paiement n'excède pas le montant dû
                if (paymentAmount > invoice.AmountDue)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR,
                        $"Le paiement ({paymentAmount:C}) excède le montant dû ({invoice.AmountDue:C})");
                }

                // Mettre à jour le montant payé
                invoice.AmountPaid += paymentAmount;

                // Déterminer le nouveau statut
                string newStatus;
                if (invoice.IsFullyPaid)
                {
                    newStatus = "Payée";
                }
                else if (invoice.AmountPaid > 0)
                {
                    newStatus = "Partiellement payée";
                }
                else
                {
                    newStatus = "Non payée";
                }

                invoice.Status = newStatus;

                ServiceLogger.LogCritical("InvoiceService", "UpdateInvoiceStatusAfterPayment",
                    $"Facture {invoiceNumber} - Paiement de {paymentAmount:C} reçu, nouveau statut: {newStatus}, solde restant: {invoice.AmountDue:C}");

                return newStatus;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "UpdateInvoiceStatusAfterPayment", 
                    $"Erreur lors de la mise à jour du statut de la facture {invoiceNumber}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR,
                    "Erreur lors de la mise à jour du statut de la facture", ex);
            }
        }

        /// <summary>
        /// Valide qu'une facture peut être supprimée (doit être entièrement payée)
        /// Exigence 9.1: Empêcher la suppression des factures non payées
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture</param>
        /// <returns>True si la facture peut être supprimée</returns>
        public static bool CanDeleteInvoice(string invoiceNumber)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(invoiceNumber, nameof(invoiceNumber));

                var invoice = GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                {
                    ServiceLogger.LogWarning("InvoiceService", "CanDeleteInvoice",
                        $"Facture non trouvée: {invoiceNumber}");
                    return true; // Si elle n'existe pas, elle peut être "supprimée"
                }

                var canDelete = invoice.IsFullyPaid;
                
                ServiceLogger.LogInfo("InvoiceService", "CanDeleteInvoice",
                    $"Facture {invoiceNumber} - Peut être supprimée: {canDelete} (Statut: {invoice.Status}, Solde: {invoice.AmountDue:C})");

                return canDelete;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "CanDeleteInvoice", 
                    $"Erreur lors de la vérification de suppression pour la facture {invoiceNumber}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR,
                    "Erreur lors de la vérification des contraintes de suppression", ex);
            }
        }

        /// <summary>
        /// Crée les lignes de facture à partir des articles de vente
        /// </summary>
        /// <param name="invoice">Facture à remplir</param>
        /// <param name="sale">Vente source</param>
        private static void CreateInvoiceLineItems(Invoice invoice, Sale sale)
        {
            try
            {
                invoice.LineItems = new List<InvoiceLineItem>();
                decimal subtotal = 0;

                foreach (var saleItem in sale.Items)
                {
                    var lineItem = new InvoiceLineItem
                    {
                        ProductSKU = saleItem.ProductSku,
                        ProductName = saleItem.ProductName,
                        Quantity = saleItem.Quantity,
                        UnitPrice = saleItem.UnitPrice
                    };

                    invoice.LineItems.Add(lineItem);
                    subtotal += lineItem.LineTotal;
                }

                invoice.Subtotal = subtotal;

                ServiceLogger.LogInfo("InvoiceService", "CreateInvoiceLineItems",
                    $"Créé {invoice.LineItems.Count} lignes de facture, sous-total: {subtotal:C}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "CreateInvoiceLineItems", 
                    "Erreur lors de la création des lignes de facture", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR,
                    "Erreur lors de la création des lignes de facture", ex);
            }
        }

        /// <summary>
        /// Calcule et applique les taxes à une facture
        /// </summary>
        /// <param name="invoice">Facture à calculer</param>
        private static void CalculateInvoiceTaxes(Invoice invoice)
        {
            try
            {
                var (tps, tvq, total) = CalculateTaxes(invoice.Subtotal);
                
                invoice.TPS = tps;
                invoice.TVQ = tvq;
                invoice.TotalAmount = total;

                ServiceLogger.LogInfo("InvoiceService", "CalculateInvoiceTaxes",
                    $"Taxes calculées pour facture {invoice.InvoiceNumber}: TPS={tps:C}, TVQ={tvq:C}, Total={total:C}");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "CalculateInvoiceTaxes", 
                    $"Erreur lors du calcul des taxes pour la facture {invoice?.InvoiceNumber}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR,
                    "Erreur lors du calcul des taxes de la facture", ex);
            }
        }

        /// <summary>
        /// Génère le prochain numéro de facture
        /// </summary>
        private static string GenerateNextInvoiceNumber()
        {
            var year = DateTime.Now.Year;
            string invoiceNumber;
            
            do
            {
                invoiceNumber = $"F-{year}-{_nextInvoiceNumber:D4}";
                _nextInvoiceNumber++;
            }
            while (_invoices.Any(i => i.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase)));

            return invoiceNumber;
        }

        /// <summary>
        /// Valide les données d'une facture avec gestion d'erreurs améliorée
        /// </summary>
        private static void ValidateInvoiceData(Invoice invoice)
        {
            try
            {
                // Validation du nom du client
                ValidationHelper.ValidateNotNullOrWhiteSpace(invoice.CustomerName, nameof(invoice.CustomerName));

                // Validation des dates
                if (invoice.InvoiceDate > DateTime.Now.AddDays(1))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"La date de facture ne peut pas être dans le futur. Date reçue: {invoice.InvoiceDate:yyyy-MM-dd}");
                }

                if (invoice.DueDate < invoice.InvoiceDate)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"La date d'échéance ({invoice.DueDate:yyyy-MM-dd}) ne peut pas être antérieure à la date de facture ({invoice.InvoiceDate:yyyy-MM-dd}).");
                }

                // Vérifier que le client existe
                var customer = CustomerService.GetCustomerByName(invoice.CustomerName);
                if (customer == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Le client '{invoice.CustomerName}' n'existe pas.");
                }

                // Valider l'email du client si fourni
                if (!string.IsNullOrEmpty(invoice.CustomerEmail))
                {
                    ValidationHelper.ValidateEmail(invoice.CustomerEmail, nameof(invoice.CustomerEmail));
                }

                // Valider le téléphone du client si fourni
                if (!string.IsNullOrEmpty(invoice.CustomerPhone))
                {
                    ValidationHelper.ValidatePhoneNumber(invoice.CustomerPhone, nameof(invoice.CustomerPhone));
                }

                // Valider le statut
                var validStatuses = new[] { "Non payée", "Payée", "Partiellement payée", "En retard", "Annulée" };
                if (!validStatuses.Contains(invoice.Status))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"Le statut '{invoice.Status}' n'est pas valide. Statuts valides: {string.Join(", ", validStatuses)}");
                }

                // Valider la vente associée si présente
                if (invoice.Sale != null)
                {
                    ValidationHelper.ValidateNonNegativeAmount(invoice.Sale.Total, "Montant de la vente associée");
                }

                // Valider les montants de la facture
                ValidationHelper.ValidateNonNegativeAmount(invoice.Subtotal, nameof(invoice.Subtotal));
                ValidationHelper.ValidateNonNegativeAmount(invoice.TPS, nameof(invoice.TPS));
                ValidationHelper.ValidateNonNegativeAmount(invoice.TVQ, nameof(invoice.TVQ));
                ValidationHelper.ValidateNonNegativeAmount(invoice.TotalAmount, nameof(invoice.TotalAmount));
                ValidationHelper.ValidateNonNegativeAmount(invoice.AmountPaid, nameof(invoice.AmountPaid));

                // Valider la cohérence des calculs fiscaux si les montants sont définis
                if (invoice.Subtotal > 0)
                {
                    var (expectedTPS, expectedTVQ, expectedTotal) = CalculateTaxes(invoice.Subtotal);
                    
                    // Tolérance pour les arrondis
                    const decimal tolerance = 0.01m;
                    
                    if (Math.Abs(invoice.TPS - expectedTPS) > tolerance)
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR,
                            $"Le montant TPS ({invoice.TPS:C}) ne correspond pas au calcul attendu ({expectedTPS:C})");
                    }
                    
                    if (Math.Abs(invoice.TVQ - expectedTVQ) > tolerance)
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR,
                            $"Le montant TVQ ({invoice.TVQ:C}) ne correspond pas au calcul attendu ({expectedTVQ:C})");
                    }
                    
                    if (Math.Abs(invoice.TotalAmount - expectedTotal) > tolerance)
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR,
                            $"Le montant total ({invoice.TotalAmount:C}) ne correspond pas au calcul attendu ({expectedTotal:C})");
                    }
                }

                // Valider que le montant payé ne dépasse pas le montant total
                if (invoice.AmountPaid > invoice.TotalAmount)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR,
                        $"Le montant payé ({invoice.AmountPaid:C}) ne peut pas dépasser le montant total ({invoice.TotalAmount:C})");
                }

                ServiceLogger.LogInfo("InvoiceService", "ValidateInvoiceData", 
                    $"Validation réussie pour la facture {invoice.InvoiceNumber ?? "nouvelle"} - Client: {invoice.CustomerName}, Statut: {invoice.Status}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("InvoiceService", "ValidateInvoiceData", "Erreur lors de la validation de la facture", ex);
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    "Erreur lors de la validation des données de la facture", ex);
            }
        }
  
        /// <summary>
        /// Remet à zéro les données de test (pour les tests unitaires)
        /// </summary>
        public static void ResetData()
        {
            _invoices.Clear();
            _nextInvoiceNumber = 1;
            LoadSampleInvoices();
        }

        /// <summary>
        /// Charge des factures d'exemple
        /// </summary>
        private static void LoadSampleInvoices()
        {
            _invoices = new List<Invoice>();

            // Obtenir les ventes existantes pour créer des factures
            var sales = SaleService.GetAllSales();

            // Facture 1 - Jean Tremblay (Vente V-2025-001)
            var sale1 = sales.FirstOrDefault(s => s.SaleId == "V-2025-001");
            if (sale1 != null)
            {
                var customer1 = CustomerService.GetCustomerByName("Jean Tremblay");
                var invoice1 = new Invoice
                {
                    InvoiceNumber = "F-2025-0001",
                    InvoiceDate = sale1.Date,
                    DueDate = sale1.Date.AddDays(30),
                    CustomerName = customer1?.Name ?? "Jean Tremblay",
                    CustomerAddress = customer1?.Address ?? "123 Rue Principale, Québec, QC G1A 1A1",
                    CustomerEmail = customer1?.Email ?? "jean.tremblay@email.com",
                    CustomerPhone = customer1?.Phone ?? "(418) 555-0001",
                    Sale = sale1,
                    Status = "Payée",
                    Notes = "Facture payée par carte de crédit"
                };
                
                // Créer les lignes de facture et calculer les taxes
                CreateInvoiceLineItems(invoice1, sale1);
                CalculateInvoiceTaxes(invoice1);
                invoice1.AmountPaid = invoice1.TotalAmount; // Marquer comme payée
                
                _invoices.Add(invoice1);
            }

            // Facture 2 - Marie Dubois (Vente V-2025-002)
            var sale2 = sales.FirstOrDefault(s => s.SaleId == "V-2025-002");
            if (sale2 != null)
            {
                var customer2 = CustomerService.GetCustomerByName("Marie Dubois");
                var invoice2 = new Invoice
                {
                    InvoiceNumber = "F-2025-0002",
                    InvoiceDate = sale2.Date,
                    DueDate = sale2.Date.AddDays(30),
                    CustomerName = customer2?.Name ?? "Marie Dubois",
                    CustomerAddress = customer2?.Address ?? "456 Avenue des Érables, Montréal, QC H2X 2Y2",
                    CustomerEmail = customer2?.Email ?? "marie.dubois@email.com",
                    CustomerPhone = customer2?.Phone ?? "(514) 555-0002",
                    Sale = sale2,
                    Status = "Non payée",
                    Notes = "En attente de paiement par virement"
                };
                
                // Créer les lignes de facture et calculer les taxes
                CreateInvoiceLineItems(invoice2, sale2);
                CalculateInvoiceTaxes(invoice2);
                
                _invoices.Add(invoice2);
            }

            // Facture 3 - Pierre Gagnon (Vente V-2025-003)
            var sale3 = sales.FirstOrDefault(s => s.SaleId == "V-2025-003");
            if (sale3 != null)
            {
                var customer3 = CustomerService.GetCustomerByName("Pierre Gagnon");
                var invoice3 = new Invoice
                {
                    InvoiceNumber = "F-2025-0003",
                    InvoiceDate = sale3.Date,
                    DueDate = sale3.Date.AddDays(30),
                    CustomerName = customer3?.Name ?? "Pierre Gagnon",
                    CustomerAddress = customer3?.Address ?? "789 Boulevard Saint-Laurent, Sherbrooke, QC J1H 3H3",
                    CustomerEmail = customer3?.Email ?? "pierre.gagnon@email.com",
                    CustomerPhone = customer3?.Phone ?? "(819) 555-0003",
                    Sale = sale3,
                    Status = "Payée",
                    Notes = "Paiement comptant reçu"
                };
                
                // Créer les lignes de facture et calculer les taxes
                CreateInvoiceLineItems(invoice3, sale3);
                CalculateInvoiceTaxes(invoice3);
                invoice3.AmountPaid = invoice3.TotalAmount; // Marquer comme payée
                
                _invoices.Add(invoice3);
            }

            // Facture 4 - Sophie Lavoie (Vente V-2025-004)
            var sale4 = sales.FirstOrDefault(s => s.SaleId == "V-2025-004");
            if (sale4 != null)
            {
                var customer4 = CustomerService.GetCustomerByName("Sophie Lavoie");
                var invoice4 = new Invoice
                {
                    InvoiceNumber = "F-2025-0004",
                    InvoiceDate = sale4.Date,
                    DueDate = sale4.Date.AddDays(30),
                    CustomerName = customer4?.Name ?? "Sophie Lavoie",
                    CustomerAddress = customer4?.Address ?? "321 Rue de la Paix, Trois-Rivières, QC G9A 4A4",
                    CustomerEmail = customer4?.Email ?? "sophie.lavoie@email.com",
                    CustomerPhone = customer4?.Phone ?? "(819) 555-0004",
                    Sale = sale4,
                    Status = "Partiellement payée",
                    Notes = "Paiement partiel reçu, solde en attente"
                };
                
                // Créer les lignes de facture et calculer les taxes
                CreateInvoiceLineItems(invoice4, sale4);
                CalculateInvoiceTaxes(invoice4);
                invoice4.AmountPaid = invoice4.TotalAmount * 0.5m; // Paiement partiel (50%)
                
                _invoices.Add(invoice4);
            }

            // Facture 5 - Marc Bouchard (Vente V-2025-005)
            var sale5 = sales.FirstOrDefault(s => s.SaleId == "V-2025-005");
            if (sale5 != null)
            {
                var customer5 = CustomerService.GetCustomerByName("Marc Bouchard");
                var invoice5 = new Invoice
                {
                    InvoiceNumber = "F-2025-0005",
                    InvoiceDate = sale5.Date,
                    DueDate = sale5.Date.AddDays(30),
                    CustomerName = customer5?.Name ?? "Marc Bouchard",
                    CustomerAddress = customer5?.Address ?? "654 Chemin du Lac, Rimouski, QC G5L 5L5",
                    CustomerEmail = customer5?.Email ?? "marc.bouchard@email.com",
                    CustomerPhone = customer5?.Phone ?? "(418) 555-0005",
                    Sale = sale5,
                    Status = "En retard",
                    Notes = "Facture en retard, relance nécessaire"
                };
                
                // Créer les lignes de facture et calculer les taxes
                CreateInvoiceLineItems(invoice5, sale5);
                CalculateInvoiceTaxes(invoice5);
                // Pas de paiement reçu (en retard)
                
                _invoices.Add(invoice5);
            }

            // Facture 6 - Isabelle Roy (Vente V-2025-006)
            var sale6 = sales.FirstOrDefault(s => s.SaleId == "V-2025-006");
            if (sale6 != null)
            {
                var customer6 = CustomerService.GetCustomerByName("Isabelle Roy");
                var invoice6 = new Invoice
                {
                    InvoiceNumber = "F-2025-0006",
                    InvoiceDate = sale6.Date,
                    DueDate = sale6.Date.AddDays(30),
                    CustomerName = customer6?.Name ?? "Isabelle Roy",
                    CustomerAddress = customer6?.Address ?? "987 Avenue du Parc, Gatineau, QC J8X 6X6",
                    CustomerEmail = customer6?.Email ?? "isabelle.roy@email.com",
                    CustomerPhone = customer6?.Phone ?? "(819) 555-0006",
                    Sale = sale6,
                    Status = "Payée",
                    Notes = "Paiement par carte de débit"
                };
                
                // Créer les lignes de facture et calculer les taxes
                CreateInvoiceLineItems(invoice6, sale6);
                CalculateInvoiceTaxes(invoice6);
                invoice6.AmountPaid = invoice6.TotalAmount; // Marquer comme payée
                
                _invoices.Add(invoice6);
            }

            // Facture supplémentaire en retard pour les tests
            var overdueInvoice = new Invoice
            {
                InvoiceNumber = "F-2024-0099",
                InvoiceDate = DateTime.Now.AddDays(-45),
                DueDate = DateTime.Now.AddDays(-15),
                CustomerName = "Client Test",
                CustomerAddress = "123 Rue Test, Test, QC T1T 1T1",
                CustomerEmail = "test@email.com",
                CustomerPhone = "(418) 555-9999",
                Sale = null,
                Status = "En retard",
                Notes = "Facture de test en retard"
            };
            _invoices.Add(overdueInvoice);

            // Mettre à jour le compteur pour les prochains numéros
            _nextInvoiceNumber = 7;
        }
    }
}