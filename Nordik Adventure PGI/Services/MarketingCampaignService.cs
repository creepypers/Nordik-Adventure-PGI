using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les campagnes marketing
    /// </summary>
    public static class MarketingCampaignService
    {
        private static List<MarketingCampaign> _campaigns = new();
        private static int _nextCampaignNumber = 1;

        static MarketingCampaignService()
        {
            LoadSampleCampaigns();
        }

        /// <summary>
        /// Obtient toutes les campagnes marketing
        /// </summary>
        public static List<MarketingCampaign> GetAllCampaigns()
        {
            return _campaigns.ToList();
        }

        /// <summary>
        /// Trouve une campagne par son ID
        /// </summary>
        public static MarketingCampaign? GetCampaignById(string campaignId)
        {
            if (string.IsNullOrEmpty(campaignId))
                return null;

            return _campaigns.FirstOrDefault(c => c.CampaignId.Equals(campaignId, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Crée une nouvelle campagne marketing
        /// </summary>
        public static void CreateCampaign(MarketingCampaign campaign)
        {
            if (campaign == null)
                throw new ArgumentNullException(nameof(campaign));

            // Générer un ID automatique si nécessaire
            if (string.IsNullOrEmpty(campaign.CampaignId))
            {
                campaign.CampaignId = GenerateNextCampaignId();
            }

            // Vérifier que l'ID n'existe pas déjà
            if (_campaigns.Any(c => c.CampaignId.Equals(campaign.CampaignId, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Une campagne avec l'ID {campaign.CampaignId} existe déjà.");
            }

            // Valider les données de la campagne
            ValidateCampaign(campaign);

            // Mettre à jour le statut automatiquement selon les dates
            UpdateCampaignStatus(campaign);

            _campaigns.Add(campaign);
        }

        /// <summary>
        /// Met à jour une campagne existante
        /// </summary>
        public static void UpdateCampaign(MarketingCampaign campaign)
        {
            if (campaign == null)
                throw new ArgumentNullException(nameof(campaign));

            var existingCampaign = GetCampaignById(campaign.CampaignId);
            if (existingCampaign == null)
                throw new InvalidOperationException($"Aucune campagne trouvée avec l'ID {campaign.CampaignId}.");

            // Valider les données de la campagne
            ValidateCampaign(campaign);

            // Mettre à jour le statut automatiquement selon les dates
            UpdateCampaignStatus(campaign);

            // Remplacer la campagne existante
            var index = _campaigns.IndexOf(existingCampaign);
            _campaigns[index] = campaign;
        }

        /// <summary>
        /// Supprime une campagne
        /// </summary>
        public static void DeleteCampaign(string campaignId)
        {
            var campaign = GetCampaignById(campaignId);
            if (campaign == null)
                throw new InvalidOperationException($"Aucune campagne trouvée avec l'ID {campaignId}.");

            _campaigns.Remove(campaign);
        }

        /// <summary>
        /// Obtient les campagnes actives
        /// </summary>
        public static List<MarketingCampaign> GetActiveCampaigns()
        {
            var now = DateTime.Now;
            return _campaigns.Where(c => c.Status == "Active" && 
                                        c.StartDate <= now && 
                                        c.EndDate >= now)
                            .OrderBy(c => c.StartDate)
                            .ToList();
        }

        /// <summary>
        /// Obtient les campagnes par statut
        /// </summary>
        public static List<MarketingCampaign> GetCampaignsByStatus(string status)
        {
            if (string.IsNullOrEmpty(status))
                return new List<MarketingCampaign>();

            return _campaigns.Where(c => c.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(c => c.StartDate)
                            .ToList();
        }

        /// <summary>
        /// Obtient les campagnes par type
        /// </summary>
        public static List<MarketingCampaign> GetCampaignsByType(string type)
        {
            if (string.IsNullOrEmpty(type))
                return new List<MarketingCampaign>();

            return _campaigns.Where(c => c.Type.Equals(type, StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(c => c.StartDate)
                            .ToList();
        }

        /// <summary>
        /// Obtient les campagnes dans une plage de dates
        /// </summary>
        public static List<MarketingCampaign> GetCampaignsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _campaigns.Where(c => c.StartDate.Date <= endDate.Date && c.EndDate.Date >= startDate.Date)
                            .OrderBy(c => c.StartDate)
                            .ToList();
        }

        /// <summary>
        /// Obtient les campagnes par budget minimum
        /// </summary>
        public static List<MarketingCampaign> GetCampaignsByMinBudget(decimal minBudget)
        {
            return _campaigns.Where(c => c.Budget >= minBudget)
                            .OrderByDescending(c => c.Budget)
                            .ToList();
        }

        /// <summary>
        /// Obtient les campagnes créées par un utilisateur spécifique
        /// </summary>
        public static List<MarketingCampaign> GetCampaignsByCreator(string createdBy)
        {
            if (string.IsNullOrEmpty(createdBy))
                return new List<MarketingCampaign>();

            return _campaigns.Where(c => c.CreatedBy.Equals(createdBy, StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(c => c.StartDate)
                            .ToList();
        }

        /// <summary>
        /// Obtient les campagnes qui se terminent bientôt (dans les X jours)
        /// </summary>
        public static List<MarketingCampaign> GetCampaignsEndingSoon(int days = 7)
        {
            var cutoffDate = DateTime.Now.AddDays(days);
            return _campaigns.Where(c => c.Status == "Active" && 
                                        c.EndDate <= cutoffDate && 
                                        c.EndDate >= DateTime.Now)
                            .OrderBy(c => c.EndDate)
                            .ToList();
        }

        /// <summary>
        /// Calcule le budget total des campagnes actives
        /// </summary>
        public static decimal GetTotalActiveBudget()
        {
            return GetActiveCampaigns().Sum(c => c.Budget);
        }

        /// <summary>
        /// Met à jour automatiquement les statuts des campagnes selon les dates
        /// </summary>
        public static void UpdateAllCampaignStatuses()
        {
            foreach (var campaign in _campaigns)
            {
                UpdateCampaignStatus(campaign);
            }
        }

        /// <summary>
        /// Génère le prochain ID de campagne
        /// </summary>
        private static string GenerateNextCampaignId()
        {
            var year = DateTime.Now.Year;
            string campaignId;
            
            do
            {
                campaignId = $"CAMP-{year}-{_nextCampaignNumber:D3}";
                _nextCampaignNumber++;
            }
            while (_campaigns.Any(c => c.CampaignId.Equals(campaignId, StringComparison.OrdinalIgnoreCase)));

            return campaignId;
        }

        /// <summary>
        /// Met à jour le statut d'une campagne selon les dates
        /// </summary>
        private static void UpdateCampaignStatus(MarketingCampaign campaign)
        {
            var now = DateTime.Now;

            // Ne pas modifier le statut si la campagne est annulée
            if (campaign.Status == "Annulée")
                return;

            if (now < campaign.StartDate)
            {
                campaign.Status = "Planifiée";
            }
            else if (now >= campaign.StartDate && now <= campaign.EndDate)
            {
                // Ne changer en "Active" que si ce n'est pas déjà "Terminée"
                if (campaign.Status != "Terminée")
                {
                    campaign.Status = "Active";
                }
            }
            else if (now > campaign.EndDate)
            {
                campaign.Status = "Terminée";
            }
        }

        /// <summary>
        /// Valide les données d'une campagne
        /// </summary>
        private static void ValidateCampaign(MarketingCampaign campaign)
        {
            if (string.IsNullOrEmpty(campaign.Name))
                throw new ArgumentException("Le nom de la campagne est requis.");

            if (string.IsNullOrEmpty(campaign.Type))
                throw new ArgumentException("Le type de campagne est requis.");

            if (campaign.Budget < 0)
                throw new ArgumentException("Le budget ne peut pas être négatif.");

            if (campaign.EndDate < campaign.StartDate)
                throw new ArgumentException("La date de fin ne peut pas être antérieure à la date de début.");

            // Valider le statut
            var validStatuses = new[] { "Planifiée", "Active", "Terminée", "Annulée" };
            if (!validStatuses.Contains(campaign.Status))
                throw new ArgumentException($"Statut invalide. Les statuts valides sont: {string.Join(", ", validStatuses)}");

            // Valider le type
            var validTypes = new[] { "Email", "Réseaux sociaux", "Publicité", "Événement" };
            if (!validTypes.Contains(campaign.Type))
                throw new ArgumentException($"Type invalide. Les types valides sont: {string.Join(", ", validTypes)}");

            // Vérifier que les clients ciblés existent (si spécifiés)
            if (campaign.TargetCustomers != null && campaign.TargetCustomers.Any())
            {
                foreach (var customerName in campaign.TargetCustomers)
                {
                    var customer = CustomerService.GetCustomerByName(customerName);
                    if (customer == null)
                    {
                        throw new ArgumentException($"Le client ciblé '{customerName}' n'existe pas.");
                    }
                }
            }
        }

        /// <summary>
        /// Charge des campagnes d'exemple
        /// </summary>
        private static void LoadSampleCampaigns()
        {
            _campaigns = new List<MarketingCampaign>();

            // Campagne 1 - Email active
            var campaign1 = new MarketingCampaign
            {
                CampaignId = "CAMP-2025-001",
                Name = "Promotion Hiver 2025",
                Description = "Campagne de promotion pour les équipements d'hiver avec 20% de réduction sur tous les produits de ski et raquettes.",
                StartDate = DateTime.Now.AddDays(-10),
                EndDate = DateTime.Now.AddDays(20),
                Budget = 5000.00m,
                Status = "Active",
                Type = "Email",
                CreatedBy = "admin",
                TargetCustomers = new List<string> { "Jean Tremblay", "Marie Dubois", "Pierre Gagnon" }
            };
            _campaigns.Add(campaign1);

            // Campagne 2 - Réseaux sociaux planifiée
            var campaign2 = new MarketingCampaign
            {
                CampaignId = "CAMP-2025-002",
                Name = "Aventure Printemps",
                Description = "Campagne sur les réseaux sociaux pour promouvoir les activités de plein air printanières.",
                StartDate = DateTime.Now.AddDays(15),
                EndDate = DateTime.Now.AddDays(45),
                Budget = 3500.00m,
                Status = "Planifiée",
                Type = "Réseaux sociaux",
                CreatedBy = "marketing_manager",
                TargetCustomers = new List<string> { "Sophie Lavoie", "Marc Bouchard", "Isabelle Roy" }
            };
            _campaigns.Add(campaign2);

            // Campagne 3 - Publicité terminée
            var campaign3 = new MarketingCampaign
            {
                CampaignId = "CAMP-2024-015",
                Name = "Black Friday Aventure",
                Description = "Campagne publicitaire pour le Black Friday avec des offres exceptionnelles sur tout l'équipement outdoor.",
                StartDate = DateTime.Now.AddDays(-60),
                EndDate = DateTime.Now.AddDays(-30),
                Budget = 8000.00m,
                Status = "Terminée",
                Type = "Publicité",
                CreatedBy = "admin",
                TargetCustomers = new List<string> { "Jean Tremblay", "Marie Dubois", "Pierre Gagnon", "Sophie Lavoie" }
            };
            _campaigns.Add(campaign3);

            // Campagne 4 - Événement active
            var campaign4 = new MarketingCampaign
            {
                CampaignId = "CAMP-2025-003",
                Name = "Salon Plein Air Montréal",
                Description = "Participation au salon du plein air de Montréal avec stand d'exposition et démonstrations produits.",
                StartDate = DateTime.Now.AddDays(-5),
                EndDate = DateTime.Now.AddDays(5),
                Budget = 12000.00m,
                Status = "Active",
                Type = "Événement",
                CreatedBy = "event_coordinator",
                TargetCustomers = new List<string> { "Marc Bouchard", "Isabelle Roy" }
            };
            _campaigns.Add(campaign4);

            // Campagne 5 - Email annulée
            var campaign5 = new MarketingCampaign
            {
                CampaignId = "CAMP-2025-004",
                Name = "Liquidation Été",
                Description = "Campagne email pour liquider les stocks d'été - ANNULÉE en raison de problèmes d'approvisionnement.",
                StartDate = DateTime.Now.AddDays(-20),
                EndDate = DateTime.Now.AddDays(-10),
                Budget = 2500.00m,
                Status = "Annulée",
                Type = "Email",
                CreatedBy = "admin",
                TargetCustomers = new List<string> { "Jean Tremblay", "Pierre Gagnon" }
            };
            _campaigns.Add(campaign5);

            // Campagne 6 - Réseaux sociaux planifiée (été)
            var campaign6 = new MarketingCampaign
            {
                CampaignId = "CAMP-2025-005",
                Name = "Camping Familial",
                Description = "Promotion des équipements de camping familial pour les vacances d'été.",
                StartDate = DateTime.Now.AddDays(60),
                EndDate = DateTime.Now.AddDays(120),
                Budget = 4200.00m,
                Status = "Planifiée",
                Type = "Réseaux sociaux",
                CreatedBy = "marketing_manager",
                TargetCustomers = new List<string> { "Marie Dubois", "Sophie Lavoie", "Isabelle Roy" }
            };
            _campaigns.Add(campaign6);

            // Campagne 7 - Publicité active (fin bientôt)
            var campaign7 = new MarketingCampaign
            {
                CampaignId = "CAMP-2025-006",
                Name = "Équipement Escalade Pro",
                Description = "Campagne publicitaire ciblant les grimpeurs professionnels avec du matériel haut de gamme.",
                StartDate = DateTime.Now.AddDays(-25),
                EndDate = DateTime.Now.AddDays(3),
                Budget = 6800.00m,
                Status = "Active",
                Type = "Publicité",
                CreatedBy = "admin",
                TargetCustomers = new List<string> { "Pierre Gagnon", "Marc Bouchard" }
            };
            _campaigns.Add(campaign7);

            // Mettre à jour le compteur pour les prochains IDs
            _nextCampaignNumber = 7;

            // Mettre à jour les statuts selon les dates actuelles
            UpdateAllCampaignStatuses();
        }
    }
}