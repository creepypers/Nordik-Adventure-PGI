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
        /// Supprime une facture
        /// </summary>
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
        /// Crée une facture à partir d'une vente
        /// </summary>
        public static Invoice CreateInvoiceFromSale(Sale sale)
        {
            if (sale == null)
                throw new ArgumentNullException(nameof(sale));

            // Obtenir les informations du client
            var customer = CustomerService.GetCustomerByName(sale.CustomerName);
            if (customer == null)
                throw new InvalidOperationException($"Le client '{sale.CustomerName}' n'existe pas.");

            var invoice = new Invoice
            {
                InvoiceNumber = GenerateNextInvoiceNumber(),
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

            CreateInvoice(invoice);
            return invoice;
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