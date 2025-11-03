using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les paiements
    /// </summary>
    public static class PaymentService
    {
        private static List<Payment> _payments = new();
        private static int _nextPaymentId = 1;

        static PaymentService()
        {
            LoadSamplePayments();
        }

        /// <summary>
        /// Obtient tous les paiements
        /// </summary>
        public static List<Payment> GetAllPayments()
        {
            try
            {
                ServiceLogger.LogInfo("PaymentService", "GetAllPayments", $"Récupération de {_payments.Count} paiements");
                return _payments.ToList();
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "GetAllPayments", "Erreur lors de la récupération des paiements", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la récupération des paiements", ex);
            }
        }

        /// <summary>
        /// Trouve un paiement par son ID
        /// </summary>
        public static Payment? GetPaymentById(string paymentId)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(paymentId, nameof(paymentId));

                var payment = _payments.FirstOrDefault(p => p.PaymentId.Equals(paymentId, StringComparison.OrdinalIgnoreCase));
                if (payment == null)
                {
                    ServiceLogger.LogWarning("PaymentService", "GetPaymentById", $"Paiement non trouvé: {paymentId}");
                }
                else
                {
                    ServiceLogger.LogInfo("PaymentService", "GetPaymentById", $"Paiement trouvé: {paymentId}");
                }

                return payment;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "GetPaymentById", $"Erreur lors de la recherche du paiement {paymentId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la recherche du paiement {paymentId}", ex);
            }
        }

        /// <summary>
        /// Enregistre un nouveau paiement avec mise à jour automatique du statut de facture
        /// </summary>
        public static void RecordPayment(Payment payment)
        {
            try
            {
                ValidationHelper.ValidateNotNull(payment, nameof(payment));

                // Générer un ID automatique si nécessaire
                if (string.IsNullOrEmpty(payment.PaymentId))
                {
                    payment.PaymentId = GenerateNextPaymentId();
                }

                // Vérifier que l'ID n'existe pas déjà
                if (_payments.Any(p => p.PaymentId.Equals(payment.PaymentId, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.DUPLICATE_KEY, 
                        $"Un paiement avec l'ID {payment.PaymentId} existe déjà.");
                }

                // Valider les données du paiement (inclut la validation du montant vs montant dû)
                ValidatePaymentData(payment);

                // Ajouter le paiement
                _payments.Add(payment);

                // Mettre à jour automatiquement le statut de la facture si applicable
                if (!string.IsNullOrEmpty(payment.InvoiceNumber) && payment.Status == "Reçu")
                {
                    UpdateInvoiceStatusAfterPayment(payment.InvoiceNumber);
                }

                // Déclencher la mise à jour de cohérence des données
                DataConsistencyService.OnPaymentRecorded(payment);
                
                ServiceLogger.LogCritical("PaymentService", "RecordPayment", 
                    $"Paiement enregistré: {payment.PaymentId} - {payment.CustomerName}, montant: {payment.Amount:C}, méthode: {payment.PaymentMethod}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "RecordPayment", "Erreur lors de l'enregistrement du paiement", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de l'enregistrement du paiement", ex);
            }
        }

        /// <summary>
        /// Met à jour un paiement existant avec mise à jour automatique du statut de facture
        /// </summary>
        public static void UpdatePayment(Payment payment)
        {
            try
            {
                ValidationHelper.ValidateNotNull(payment, nameof(payment));
                ValidationHelper.ValidateNotNullOrWhiteSpace(payment.PaymentId, nameof(payment.PaymentId));

                var existingPayment = GetPaymentById(payment.PaymentId);
                if (existingPayment == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Aucun paiement trouvé avec l'ID {payment.PaymentId}.");
                }

                // Valider les données du paiement (inclut la validation du montant vs montant dû)
                ValidatePaymentData(payment);

                // Sauvegarder l'ancien numéro de facture pour mise à jour du statut
                var oldInvoiceNumber = existingPayment.InvoiceNumber;

                // Remplacer le paiement existant
                var index = _payments.IndexOf(existingPayment);
                _payments[index] = payment;

                // Mettre à jour automatiquement le statut des factures affectées
                if (!string.IsNullOrEmpty(oldInvoiceNumber))
                {
                    UpdateInvoiceStatusAfterPayment(oldInvoiceNumber);
                }
                if (!string.IsNullOrEmpty(payment.InvoiceNumber) && payment.InvoiceNumber != oldInvoiceNumber)
                {
                    UpdateInvoiceStatusAfterPayment(payment.InvoiceNumber);
                }

                // Déclencher la mise à jour de cohérence des données
                DataConsistencyService.OnPaymentUpdated(existingPayment, payment);
                
                ServiceLogger.LogCritical("PaymentService", "UpdatePayment", 
                    $"Paiement mis à jour: {payment.PaymentId}, nouveau montant: {payment.Amount:C}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "UpdatePayment", $"Erreur lors de la mise à jour du paiement {payment?.PaymentId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la mise à jour du paiement {payment?.PaymentId}", ex);
            }
        }

        /// <summary>
        /// Supprime un paiement avec mise à jour automatique du statut de facture
        /// </summary>
        public static void DeletePayment(string paymentId)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(paymentId, nameof(paymentId));
                
                var payment = GetPaymentById(paymentId);
                if (payment == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Aucun paiement trouvé avec l'ID {paymentId}.");
                }

                // Sauvegarder le numéro de facture pour mise à jour du statut
                var invoiceNumber = payment.InvoiceNumber;

                _payments.Remove(payment);

                // Mettre à jour automatiquement le statut de la facture si applicable
                if (!string.IsNullOrEmpty(invoiceNumber))
                {
                    UpdateInvoiceStatusAfterPayment(invoiceNumber);
                }

                // Déclencher la restauration de cohérence des données
                DataConsistencyService.OnPaymentDeleted(payment);
                
                ServiceLogger.LogCritical("PaymentService", "DeletePayment", 
                    $"Paiement supprimé: {paymentId}, montant: {payment.Amount:C}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "DeletePayment", $"Erreur lors de la suppression du paiement {paymentId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la suppression du paiement {paymentId}", ex);
            }
        }

        /// <summary>
        /// Obtient les paiements pour une facture spécifique
        /// </summary>
        public static List<Payment> GetPaymentsByInvoice(string invoiceNumber)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
                return new List<Payment>();

            return _payments.Where(p => p.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase))
                           .OrderByDescending(p => p.PaymentDate)
                           .ToList();
        }

        /// <summary>
        /// Obtient les paiements d'un client spécifique
        /// </summary>
        public static List<Payment> GetPaymentsByCustomer(string customerName)
        {
            if (string.IsNullOrEmpty(customerName))
                return new List<Payment>();

            return _payments.Where(p => p.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                           .OrderByDescending(p => p.PaymentDate)
                           .ToList();
        }

        /// <summary>
        /// Obtient les paiements dans une plage de dates
        /// </summary>
        public static List<Payment> GetPaymentsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _payments.Where(p => p.PaymentDate.Date >= startDate.Date && p.PaymentDate.Date <= endDate.Date)
                           .OrderByDescending(p => p.PaymentDate)
                           .ToList();
        }

        /// <summary>
        /// Obtient les paiements par méthode de paiement
        /// </summary>
        public static List<Payment> GetPaymentsByMethod(string paymentMethod)
        {
            if (string.IsNullOrEmpty(paymentMethod))
                return new List<Payment>();

            return _payments.Where(p => p.PaymentMethod.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase))
                           .OrderByDescending(p => p.PaymentDate)
                           .ToList();
        }

        /// <summary>
        /// Obtient les paiements par statut
        /// </summary>
        public static List<Payment> GetPaymentsByStatus(string status)
        {
            if (string.IsNullOrEmpty(status))
                return new List<Payment>();

            return _payments.Where(p => p.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                           .OrderByDescending(p => p.PaymentDate)
                           .ToList();
        }

        /// <summary>
        /// Calcule le montant total des paiements pour une facture
        /// </summary>
        public static decimal GetTotalPaymentsForInvoice(string invoiceNumber)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
                return 0;

            return _payments.Where(p => p.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase) &&
                                       p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase))
                           .Sum(p => p.Amount);
        }

        /// <summary>
        /// Obtient les paiements récents (derniers jours spécifiés)
        /// </summary>
        public static List<Payment> GetRecentPayments(int days = 30)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            return _payments.Where(p => p.PaymentDate >= cutoffDate)
                           .OrderByDescending(p => p.PaymentDate)
                           .ToList();
        }

        /// <summary>
        /// Recherche des paiements par terme de recherche
        /// </summary>
        public static List<Payment> SearchPayments(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return GetAllPayments();

            var term = searchTerm.ToLower();
            return _payments.Where(p => 
                p.PaymentId.ToLower().Contains(term) ||
                p.InvoiceNumber.ToLower().Contains(term) ||
                p.CustomerName.ToLower().Contains(term) ||
                p.PaymentMethod.ToLower().Contains(term) ||
                p.Status.ToLower().Contains(term) ||
                (p.Reference != null && p.Reference.ToLower().Contains(term)))
                .OrderByDescending(p => p.PaymentDate)
                .ToList();
        }

        /// <summary>
        /// Calcule le montant total des paiements reçus
        /// </summary>
        public static decimal GetTotalReceivedPayments()
        {
            return _payments.Where(p => p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase))
                           .Sum(p => p.Amount);
        }

        /// <summary>
        /// Valide que le montant du paiement n'excède pas le montant dû pour une facture
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture</param>
        /// <param name="paymentAmount">Montant du paiement</param>
        /// <param name="excludePaymentId">ID du paiement à exclure (pour les mises à jour)</param>
        /// <returns>True si le montant est valide</returns>
        public static bool ValidatePaymentAmount(string invoiceNumber, decimal paymentAmount, string? excludePaymentId = null)
        {
            try
            {
                if (string.IsNullOrEmpty(invoiceNumber) || paymentAmount <= 0)
                    return false;

                var invoice = InvoiceService.GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                    return false;

                // Calculer le montant total des paiements existants (excluant le paiement en cours de modification)
                var totalExistingPayments = _payments
                    .Where(p => p.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase) &&
                               p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase) &&
                               (excludePaymentId == null || !p.PaymentId.Equals(excludePaymentId, StringComparison.OrdinalIgnoreCase)))
                    .Sum(p => p.Amount);

                var remainingBalance = invoice.TotalAmount - totalExistingPayments;
                return paymentAmount <= remainingBalance;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "ValidatePaymentAmount", 
                    $"Erreur lors de la validation du montant pour la facture {invoiceNumber}", ex);
                return false;
            }
        }

        /// <summary>
        /// Met à jour automatiquement le statut d'une facture après un paiement
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture</param>
        public static void UpdateInvoiceStatusAfterPayment(string invoiceNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(invoiceNumber))
                    return;

                var invoice = InvoiceService.GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                {
                    ServiceLogger.LogWarning("PaymentService", "UpdateInvoiceStatusAfterPayment", 
                        $"Facture non trouvée: {invoiceNumber}");
                    return;
                }

                // Calculer le montant total des paiements reçus pour cette facture
                var totalPayments = GetTotalPaymentsForInvoice(invoiceNumber);
                
                // Mettre à jour le montant payé dans la facture
                invoice.AmountPaid = totalPayments;

                // Déterminer le nouveau statut
                string newStatus;
                if (totalPayments >= invoice.TotalAmount)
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

                // Mettre à jour le statut si nécessaire
                if (invoice.Status != newStatus)
                {
                    invoice.Status = newStatus;
                    ServiceLogger.LogInfo("PaymentService", "UpdateInvoiceStatusAfterPayment", 
                        $"Statut de la facture {invoiceNumber} mis à jour: {newStatus} (montant payé: {totalPayments:C}/{invoice.TotalAmount:C})");
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "UpdateInvoiceStatusAfterPayment", 
                    $"Erreur lors de la mise à jour du statut de la facture {invoiceNumber}", ex);
            }
        }

        /// <summary>
        /// Vérifie si une facture peut être supprimée (contrainte: factures non payées seulement)
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture</param>
        /// <returns>True si la facture peut être supprimée</returns>
        public static bool CanDeleteInvoice(string invoiceNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(invoiceNumber))
                    return false;

                var invoice = InvoiceService.GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                    return true; // Si la facture n'existe pas, pas de contrainte

                // Vérifier s'il y a des paiements reçus pour cette facture
                var hasReceivedPayments = _payments.Any(p => 
                    p.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase) &&
                    p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase));

                if (hasReceivedPayments)
                {
                    ServiceLogger.LogWarning("PaymentService", "CanDeleteInvoice", 
                        $"Suppression refusée pour la facture {invoiceNumber}: des paiements ont été reçus");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "CanDeleteInvoice", 
                    $"Erreur lors de la vérification des contraintes de suppression pour la facture {invoiceNumber}", ex);
                return false;
            }
        }

        /// <summary>
        /// Obtient le montant restant à payer pour une facture
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture</param>
        /// <returns>Montant restant à payer</returns>
        public static decimal GetRemainingBalanceForInvoice(string invoiceNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(invoiceNumber))
                    return 0;

                var invoice = InvoiceService.GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                    return 0;

                var totalPayments = GetTotalPaymentsForInvoice(invoiceNumber);
                return Math.Max(0, invoice.TotalAmount - totalPayments);
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "GetRemainingBalanceForInvoice", 
                    $"Erreur lors du calcul du solde restant pour la facture {invoiceNumber}", ex);
                return 0;
            }
        }

        /// <summary>
        /// Génère le prochain ID de paiement
        /// </summary>
        private static string GenerateNextPaymentId()
        {
            var year = DateTime.Now.Year;
            string paymentId;
            
            do
            {
                paymentId = $"P-{year}-{_nextPaymentId:D4}";
                _nextPaymentId++;
            }
            while (_payments.Any(p => p.PaymentId.Equals(paymentId, StringComparison.OrdinalIgnoreCase)));

            return paymentId;
        }

        /// <summary>
        /// Valide les données d'un paiement avec gestion d'erreurs améliorée
        /// </summary>
        private static void ValidatePaymentData(Payment payment)
        {
            try
            {
                // Validation du nom du client
                ValidationHelper.ValidateNotNullOrWhiteSpace(payment.CustomerName, nameof(payment.CustomerName));

                // Validation du montant
                ValidationHelper.ValidatePositiveAmount(payment.Amount, nameof(payment.Amount));

                // Validation de la date de paiement
                if (payment.PaymentDate > DateTime.Now.AddDays(1))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"La date de paiement ne peut pas être dans le futur. Date reçue: {payment.PaymentDate:yyyy-MM-dd}");
                }

                // Validation de la méthode de paiement
                ValidationHelper.ValidateNotNullOrWhiteSpace(payment.PaymentMethod, nameof(payment.PaymentMethod));

                // Vérifier que le client existe
                var customer = CustomerService.GetCustomerByName(payment.CustomerName);
                if (customer == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Le client '{payment.CustomerName}' n'existe pas.");
                }

                // Valider le statut
                var validStatuses = new[] { "Reçu", "En attente", "Refusé", "Annulé" };
                if (!validStatuses.Contains(payment.Status))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"Le statut '{payment.Status}' n'est pas valide. Statuts valides: {string.Join(", ", validStatuses)}");
                }

                // Valider la méthode de paiement
                var validMethods = new[] { "Comptant", "Carte de crédit", "Carte de débit", "Virement", "Chèque" };
                if (!validMethods.Contains(payment.PaymentMethod))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"La méthode de paiement '{payment.PaymentMethod}' n'est pas valide. Méthodes valides: {string.Join(", ", validMethods)}");
                }

                // Si un numéro de facture est spécifié, vérifier qu'elle existe
                if (!string.IsNullOrEmpty(payment.InvoiceNumber))
                {
                    var invoice = InvoiceService.GetInvoiceByNumber(payment.InvoiceNumber);
                    if (invoice == null)
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                            $"La facture '{payment.InvoiceNumber}' n'existe pas.");
                    }

                    // Vérifier que le client correspond
                    if (!invoice.CustomerName.Equals(payment.CustomerName, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                            $"Le client du paiement ({payment.CustomerName}) ne correspond pas au client de la facture ({invoice.CustomerName}).");
                    }

                    // Vérifier que le montant ne dépasse pas le solde dû
                    if (!ValidatePaymentAmount(payment.InvoiceNumber, payment.Amount, payment.PaymentId))
                    {
                        var remainingBalance = GetRemainingBalanceForInvoice(payment.InvoiceNumber);
                        
                        // Si c'est une mise à jour, ajuster le solde restant
                        var existingPayment = GetPaymentById(payment.PaymentId);
                        if (existingPayment != null && existingPayment.InvoiceNumber == payment.InvoiceNumber)
                        {
                            remainingBalance += existingPayment.Amount;
                        }

                        throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                            $"Le montant du paiement ({payment.Amount:C}) dépasse le solde dû ({remainingBalance:C}) pour la facture {payment.InvoiceNumber}.");
                    }
                }

                ServiceLogger.LogInfo("PaymentService", "ValidatePaymentData", 
                    $"Validation réussie pour le paiement {payment.PaymentId ?? "nouveau"} - {payment.CustomerName}, montant: {payment.Amount:C}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PaymentService", "ValidatePaymentData", "Erreur lors de la validation du paiement", ex);
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    "Erreur lors de la validation des données du paiement", ex);
            }
        }


 
        /// <summary>
        /// Remet à zéro les données de test (pour les tests unitaires)
        /// </summary>
        public static void ResetData()
        {
            _payments.Clear();
            _nextPaymentId = 1;
            LoadSamplePayments();
        }

        /// <summary>
        /// Charge des paiements d'exemple
        /// </summary>
        private static void LoadSamplePayments()
        {
            _payments = new List<Payment>();

            // Paiement 1 - Jean Tremblay (Facture F-2025-0001)
            var payment1 = new Payment
            {
                PaymentId = "P-2025-0001",
                PaymentDate = DateTime.Now.AddDays(-5),
                InvoiceNumber = "F-2025-0001",
                CustomerName = "Jean Tremblay",
                Amount = 1299.99m,
                PaymentMethod = "Carte de crédit",
                Status = "Reçu",
                Reference = "CC-4532-****-1234"
            };
            _payments.Add(payment1);

            // Paiement 2 - Pierre Gagnon (Facture F-2025-0003)
            var payment2 = new Payment
            {
                PaymentId = "P-2025-0002",
                PaymentDate = DateTime.Now.AddDays(-3),
                InvoiceNumber = "F-2025-0003",
                CustomerName = "Pierre Gagnon",
                Amount = 899.99m,
                PaymentMethod = "Comptant",
                Status = "Reçu",
                Reference = "CASH-001"
            };
            _payments.Add(payment2);

            // Paiement 3 - Sophie Lavoie (Facture F-2025-0004) - Paiement partiel
            var payment3 = new Payment
            {
                PaymentId = "P-2025-0003",
                PaymentDate = DateTime.Now.AddDays(-2),
                InvoiceNumber = "F-2025-0004",
                CustomerName = "Sophie Lavoie",
                Amount = 500.00m,
                PaymentMethod = "Virement",
                Status = "Reçu",
                Reference = "VIR-2025-001"
            };
            _payments.Add(payment3);

            // Paiement 4 - Isabelle Roy (Facture F-2025-0006)
            var payment4 = new Payment
            {
                PaymentId = "P-2025-0004",
                PaymentDate = DateTime.Now.AddDays(-1),
                InvoiceNumber = "F-2025-0006",
                CustomerName = "Isabelle Roy",
                Amount = 749.99m,
                PaymentMethod = "Carte de débit",
                Status = "Reçu",
                Reference = "DB-5678-****-9012"
            };
            _payments.Add(payment4);

            // Paiement 5 - Marie Dubois (En attente)
            var payment5 = new Payment
            {
                PaymentId = "P-2025-0005",
                PaymentDate = DateTime.Now,
                InvoiceNumber = "F-2025-0002",
                CustomerName = "Marie Dubois",
                Amount = 1599.99m,
                PaymentMethod = "Chèque",
                Status = "En attente",
                Reference = "CHQ-789456"
            };
            _payments.Add(payment5);

            // Paiement 6 - Jean Tremblay (Paiement sans facture - acompte)
            var payment6 = new Payment
            {
                PaymentId = "P-2025-0006",
                PaymentDate = DateTime.Now.AddDays(-7),
                InvoiceNumber = "",
                CustomerName = "Jean Tremblay",
                Amount = 200.00m,
                PaymentMethod = "Carte de crédit",
                Status = "Reçu",
                Reference = "CC-4532-****-1234-ADV"
            };
            _payments.Add(payment6);

            // Paiement 7 - Marc Bouchard (Tentative de paiement refusée)
            var payment7 = new Payment
            {
                PaymentId = "P-2025-0007",
                PaymentDate = DateTime.Now.AddDays(-4),
                InvoiceNumber = "F-2025-0005",
                CustomerName = "Marc Bouchard",
                Amount = 1199.99m,
                PaymentMethod = "Carte de crédit",
                Status = "Refusé",
                Reference = "CC-DECLINED-001"
            };
            _payments.Add(payment7);

            // Mettre à jour le compteur pour les prochains IDs
            _nextPaymentId = 8;
        }
    }
}