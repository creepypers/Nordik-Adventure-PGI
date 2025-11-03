using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service d'automatisation CRM pour gérer les processus automatiques
    /// Exigences: 6.3, 6.4, 6.7
    /// </summary>
    public static class CrmAutomationService
    {
        private static List<CrmAlert> _crmAlerts = new();
        private static List<EmailLog> _emailLogs = new();

        /// <summary>
        /// Détecte automatiquement les clients inactifs (12 mois sans activité)
        /// Exigence 6.3: QUAND un client n'a aucune activité pendant 12 mois ALORS le système DOIT automatiquement changer son statut à Inactif
        /// </summary>
        public static List<Customer> DetectInactiveCustomers()
        {
            var cutoffDate = DateTime.Now.AddMonths(-12);
            var inactiveCustomers = new List<Customer>();
            var allCustomers = CustomerService.GetAllCustomers();

            foreach (var customer in allCustomers.Where(c => c.Status == CustomerStatus.Actif || c.Status == CustomerStatus.Fidèle))
            {
                // Vérifier la dernière activité (vente)
                var recentSales = SaleService.GetSalesByCustomer(customer.Name)
                                           .Where(s => s.Date >= cutoffDate);

                if (!recentSales.Any())
                {
                    // Marquer comme inactif
                    CustomerService.UpdateCustomerStatus(customer.CustomerId, CustomerStatus.Inactif);
                    
                    // Enregistrer une interaction système
                    RecordSystemInteraction(customer.CustomerId, 
                        "Changement automatique vers statut Inactif",
                        "Statut automatiquement changé - aucune activité depuis 12 mois");
                    
                    inactiveCustomers.Add(customer);
                }
            }

            return inactiveCustomers;
        }

        /// <summary>
        /// Génère des alertes pour les évaluations négatives (≤2)
        /// Exigence 6.4: QUAND un client laisse une évaluation ≤ 2 ALORS le système DOIT générer une alerte service client
        /// </summary>
        public static List<CrmAlert> GenerateLowRatingAlerts()
        {
            var newAlerts = new List<CrmAlert>();
            var lowRatingInteractions = InteractionService.GetLowRatingInteractions(2.0m);

            foreach (var interaction in lowRatingInteractions)
            {
                // Vérifier si une alerte existe déjà pour cette interaction
                if (!_crmAlerts.Any(a => a.RelatedInteractionId == interaction.InteractionId && !a.IsResolved))
                {
                    var customer = CustomerService.GetCustomerById(interaction.CustomerId);
                    if (customer != null)
                    {
                        var alert = new CrmAlert
                        {
                            AlertId = GenerateAlertId(),
                            AlertType = CrmAlertType.LowRating,
                            Severity = CrmAlertSeverity.High,
                            CustomerId = interaction.CustomerId,
                            CustomerName = customer.Name,
                            RelatedInteractionId = interaction.InteractionId,
                            Message = $"Évaluation faible reçue: {interaction.Rating}/5 - {interaction.Subject}",
                            Description = $"Le client {customer.Name} a donné une évaluation de {interaction.Rating}/5 pour l'interaction '{interaction.Subject}'. Action requise du service client.",
                            CreatedDate = DateTime.Now,
                            IsResolved = false,
                            RequiresAction = true,
                            ActionRequired = "Contacter le client pour résoudre le problème et améliorer la satisfaction"
                        };

                        _crmAlerts.Add(alert);
                        newAlerts.Add(alert);
                    }
                }
            }

            return newAlerts;
        }

        /// <summary>
        /// Enregistre automatiquement une interaction lors d'une vente
        /// Exigence 6.7: Enregistrement automatique des interactions lors des ventes
        /// </summary>
        public static void RecordSaleInteraction(string customerId, Sale sale)
        {
            if (string.IsNullOrEmpty(customerId) || sale == null)
                return;

            var customer = CustomerService.GetCustomerById(customerId);
            if (customer == null)
                return;

            var interaction = new CustomerInteraction
            {
                InteractionId = Guid.NewGuid().ToString(),
                CustomerId = customerId,
                Date = sale.Date,
                Type = "Vente",
                Subject = $"Vente automatique - ID {sale.SaleId}",
                Description = $"Vente automatiquement enregistrée: {sale.Items.Count} article(s) pour un total de {sale.Total:C}",
                CreatedBy = "Système",
                IsSystemGenerated = true
            };

            InteractionService.CreateInteraction(interaction);
            customer.Interactions.Add(interaction);

            // Mettre à jour la date de dernière activité
            customer.LastActivityDate = DateTime.Now;
        }

        /// <summary>
        /// Envoie automatiquement un email de bienvenue aux nouveaux clients
        /// Exigence 6.7: Implémentation de l'envoi automatique d'emails de bienvenue
        /// </summary>
        public static bool SendWelcomeEmail(string customerId)
        {
            var customer = CustomerService.GetCustomerById(customerId);
            if (customer == null)
                return false;

            // Vérifier si un email de bienvenue a déjà été envoyé
            if (_emailLogs.Any(e => e.CustomerId == customerId && e.EmailType == EmailType.Welcome))
                return false;

            try
            {
                // Simuler l'envoi d'email (dans une vraie implémentation, utiliser un service d'email)
                var emailContent = GenerateWelcomeEmailContent(customer);
                
                var emailLog = new EmailLog
                {
                    EmailId = Guid.NewGuid().ToString(),
                    CustomerId = customerId,
                    CustomerEmail = customer.Email,
                    EmailType = EmailType.Welcome,
                    Subject = "Bienvenue chez Nordik Adventure PGI!",
                    Content = emailContent,
                    SentDate = DateTime.Now,
                    Status = EmailStatus.Sent,
                    SentBy = "Système"
                };

                _emailLogs.Add(emailLog);

                // Enregistrer une interaction pour tracer l'envoi
                RecordSystemInteraction(customerId, 
                    "Email de bienvenue envoyé",
                    "Email de bienvenue automatiquement envoyé au nouveau client");

                return true;
            }
            catch (Exception ex)
            {
                // Log de l'erreur
                var emailLog = new EmailLog
                {
                    EmailId = Guid.NewGuid().ToString(),
                    CustomerId = customerId,
                    CustomerEmail = customer.Email,
                    EmailType = EmailType.Welcome,
                    Subject = "Bienvenue chez Nordik Adventure PGI!",
                    SentDate = DateTime.Now,
                    Status = EmailStatus.Failed,
                    ErrorMessage = ex.Message,
                    SentBy = "Système"
                };

                _emailLogs.Add(emailLog);
                return false;
            }
        }

        /// <summary>
        /// Traite un nouveau client (envoi email de bienvenue)
        /// </summary>
        public static void ProcessNewCustomer(string customerId)
        {
            SendWelcomeEmail(customerId);
        }

        /// <summary>
        /// Traite une nouvelle interaction avec rating
        /// </summary>
        public static void ProcessInteractionWithRating(CustomerInteraction interaction)
        {
            if (interaction.Rating.HasValue && interaction.Rating.Value <= 2.0m)
            {
                GenerateLowRatingAlerts();
            }
        }

        /// <summary>
        /// Exécute toutes les tâches d'automatisation CRM
        /// </summary>
        public static CrmAutomationReport RunAutomationTasks()
        {
            var report = new CrmAutomationReport
            {
                ExecutionDate = DateTime.Now
            };

            // 1. Détecter les clients inactifs
            var inactiveCustomers = DetectInactiveCustomers();
            report.InactiveCustomersDetected = inactiveCustomers.Count;
            report.InactiveCustomers = inactiveCustomers.Select(c => c.Name).ToList();

            // 2. Générer les alertes pour ratings faibles
            var lowRatingAlerts = GenerateLowRatingAlerts();
            report.LowRatingAlertsGenerated = lowRatingAlerts.Count;
            report.LowRatingAlerts = lowRatingAlerts;

            // 3. Statistiques des emails
            report.WelcomeEmailsSent = _emailLogs.Count(e => e.EmailType == EmailType.Welcome && e.Status == EmailStatus.Sent);
            report.EmailFailures = _emailLogs.Count(e => e.Status == EmailStatus.Failed);

            return report;
        }

        /// <summary>
        /// Obtient toutes les alertes CRM actives
        /// </summary>
        public static List<CrmAlert> GetActiveAlerts()
        {
            return _crmAlerts.Where(a => !a.IsResolved).OrderByDescending(a => a.CreatedDate).ToList();
        }

        /// <summary>
        /// Obtient toutes les alertes CRM par type
        /// </summary>
        public static List<CrmAlert> GetAlertsByType(CrmAlertType alertType)
        {
            return _crmAlerts.Where(a => a.AlertType == alertType).OrderByDescending(a => a.CreatedDate).ToList();
        }

        /// <summary>
        /// Résout une alerte CRM
        /// </summary>
        public static bool ResolveAlert(string alertId, string resolvedBy, string resolutionNotes)
        {
            var alert = _crmAlerts.FirstOrDefault(a => a.AlertId == alertId);
            if (alert == null)
                return false;

            alert.IsResolved = true;
            alert.ResolvedDate = DateTime.Now;
            alert.ResolvedBy = resolvedBy;
            alert.ResolutionNotes = resolutionNotes;

            return true;
        }

        /// <summary>
        /// Obtient l'historique des emails pour un client
        /// </summary>
        public static List<EmailLog> GetEmailHistory(string customerId)
        {
            return _emailLogs.Where(e => e.CustomerId == customerId).OrderByDescending(e => e.SentDate).ToList();
        }

        /// <summary>
        /// Obtient les statistiques d'automatisation CRM
        /// </summary>
        public static CrmAutomationStatistics GetAutomationStatistics()
        {
            return new CrmAutomationStatistics
            {
                TotalAlertsGenerated = _crmAlerts.Count,
                ActiveAlerts = _crmAlerts.Count(a => !a.IsResolved),
                ResolvedAlerts = _crmAlerts.Count(a => a.IsResolved),
                LowRatingAlerts = _crmAlerts.Count(a => a.AlertType == CrmAlertType.LowRating),
                InactivityAlerts = _crmAlerts.Count(a => a.AlertType == CrmAlertType.Inactivity),
                TotalEmailsSent = _emailLogs.Count(e => e.Status == EmailStatus.Sent),
                WelcomeEmailsSent = _emailLogs.Count(e => e.EmailType == EmailType.Welcome && e.Status == EmailStatus.Sent),
                EmailFailures = _emailLogs.Count(e => e.Status == EmailStatus.Failed),
                LastAutomationRun = DateTime.Now
            };
        }

        #region Méthodes privées

        /// <summary>
        /// Enregistre une interaction système
        /// </summary>
        private static void RecordSystemInteraction(string customerId, string subject, string description)
        {
            var interaction = new CustomerInteraction
            {
                InteractionId = Guid.NewGuid().ToString(),
                CustomerId = customerId,
                Date = DateTime.Now,
                Type = "Système",
                Subject = subject,
                Description = description,
                CreatedBy = "Système",
                IsSystemGenerated = true
            };

            InteractionService.CreateInteraction(interaction);
            
            var customer = CustomerService.GetCustomerById(customerId);
            if (customer != null)
            {
                customer.Interactions.Add(interaction);
            }
        }

        /// <summary>
        /// Génère le contenu de l'email de bienvenue
        /// </summary>
        private static string GenerateWelcomeEmailContent(Customer customer)
        {
            return $@"
Bonjour {customer.Name},

Bienvenue chez Nordik Adventure PGI!

Nous sommes ravis de vous compter parmi nos clients. Notre équipe d'experts est là pour vous accompagner dans tous vos projets d'aventure et d'équipement de plein air.

Voici ce que vous pouvez attendre de nous:
• Des produits de qualité supérieure
• Des conseils d'experts personnalisés  
• Un service client exceptionnel
• Des prix compétitifs

N'hésitez pas à nous contacter si vous avez des questions ou besoin d'assistance.

Cordialement,
L'équipe Nordik Adventure PGI

---
Cet email a été envoyé automatiquement le {DateTime.Now:dd/MM/yyyy à HH:mm}
";
        }

        /// <summary>
        /// Génère un ID unique pour une alerte
        /// </summary>
        private static string GenerateAlertId()
        {
            return $"CRM-ALERT-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        }

        #endregion
    }
}