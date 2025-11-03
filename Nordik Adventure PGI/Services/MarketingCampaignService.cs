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
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "La campagne ne peut pas être nulle.");

            // Générer un ID automatique si nécessaire
            if (string.IsNullOrEmpty(campaign.CampaignId))
            {
                campaign.CampaignId = GenerateNextCampaignId();
            }

            // Vérifier que l'ID n'existe pas déjà
            if (_campaigns.Any(c => c.CampaignId.Equals(campaign.CampaignId, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ServiceException(ServiceException.ErrorCodes.DUPLICATE_KEY, $"Une campagne avec l'ID {campaign.CampaignId} existe déjà.");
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
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "La campagne ne peut pas être nulle.");

            var existingCampaign = GetCampaignById(campaign.CampaignId);
            if (existingCampaign == null)
                throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, $"Aucune campagne trouvée avec l'ID {campaign.CampaignId}.");

            // Vérifier si la campagne peut être modifiée (exigence 9.5)
            if (existingCampaign.Status == "Terminée" && !existingCampaign.IsArchived)
            {
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Une campagne terminée ne peut pas être modifiée. Seul l'archivage est autorisé.");
            }

            if (existingCampaign.IsArchived)
            {
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Une campagne archivée ne peut pas être modifiée.");
            }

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
                throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, $"Aucune campagne trouvée avec l'ID {campaignId}.");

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
                var previousStatus = campaign.Status;
                UpdateCampaignStatus(campaign);
                
                // Si la campagne vient de se terminer, calculer automatiquement le taux de réponse (exigence 6.5)
                if (previousStatus != "Terminée" && campaign.Status == "Terminée")
                {
                    CalculateResponseRate(campaign);
                }
            }
        }

        /// <summary>
        /// Calcule automatiquement le taux de réponse d'une campagne terminée (exigence 6.5)
        /// </summary>
        public static void CalculateResponseRate(MarketingCampaign campaign)
        {
            if (campaign == null)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "La campagne ne peut pas être nulle.");

            if (campaign.Status != "Terminée")
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Le taux de réponse ne peut être calculé que pour les campagnes terminées.");

            // Si aucune donnée de réponse n'est disponible, utiliser des valeurs par défaut basées sur le type
            if (campaign.TotalSent == 0)
            {
                // Simuler des données basées sur le nombre de clients ciblés et le type de campagne
                campaign.TotalSent = campaign.TargetCustomersCount > 0 ? campaign.TargetCustomersCount : 100;
                
                // Taux de réponse typiques par type de campagne
                var responseRateByType = new Dictionary<string, decimal>
                {
                    { "Email", 0.15m },        // 15% pour email
                    { "Réseaux sociaux", 0.08m }, // 8% pour réseaux sociaux
                    { "Publicité", 0.05m },    // 5% pour publicité
                    { "Événement", 0.25m }     // 25% pour événements
                };

                var baseRate = responseRateByType.ContainsKey(campaign.Type) ? responseRateByType[campaign.Type] : 0.10m;
                campaign.TotalResponses = (int)(campaign.TotalSent * baseRate);
            }

            // Calculer le taux de réponse
            if (campaign.TotalSent > 0)
            {
                campaign.ResponseRate = (decimal)campaign.TotalResponses / campaign.TotalSent * 100;
            }
            else
            {
                campaign.ResponseRate = 0;
            }
        }

        /// <summary>
        /// Archive une campagne terminée (exigence 9.5)
        /// </summary>
        public static void ArchiveCampaign(string campaignId)
        {
            var campaign = GetCampaignById(campaignId);
            if (campaign == null)
                throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, $"Aucune campagne trouvée avec l'ID {campaignId}.");

            if (campaign.Status != "Terminée")
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Seules les campagnes terminées peuvent être archivées.");

            if (campaign.IsArchived)
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "La campagne est déjà archivée.");

            campaign.IsArchived = true;
            campaign.ArchivedDate = DateTime.Now;
        }

        /// <summary>
        /// Obtient les campagnes archivées
        /// </summary>
        public static List<MarketingCampaign> GetArchivedCampaigns()
        {
            return _campaigns.Where(c => c.IsArchived)
                            .OrderByDescending(c => c.ArchivedDate)
                            .ToList();
        }

        /// <summary>
        /// Obtient les campagnes non archivées
        /// </summary>
        public static List<MarketingCampaign> GetNonArchivedCampaigns()
        {
            return _campaigns.Where(c => !c.IsArchived)
                            .OrderByDescending(c => c.StartDate)
                            .ToList();
        }

        /// <summary>
        /// Conclut une campagne terminée avec ses résultats finaux
        /// </summary>
        public static void ConcludeCampaign(string campaignId, CampaignConclusionData conclusionData)
        {
            var campaign = GetCampaignById(campaignId);
            if (campaign == null)
                throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, $"Aucune campagne trouvée avec l'ID {campaignId}.");

            if (campaign.Status != "Terminée")
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Seules les campagnes terminées peuvent être conclues.");

            if (campaign.IsConcluded)
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "La campagne est déjà conclue.");

            // Valider les données de conclusion
            ValidateConclusionData(conclusionData);

            // Appliquer les données de conclusion
            campaign.IsConcluded = true;
            campaign.ConcludedDate = DateTime.Now;
            campaign.ConclusionSummary = conclusionData.ConclusionSummary;
            campaign.ActualSpent = conclusionData.ActualSpent;
            campaign.LeadsGenerated = conclusionData.LeadsGenerated;
            campaign.RevenueGenerated = conclusionData.RevenueGenerated;
            campaign.KeyInsights = conclusionData.KeyInsights ?? string.Empty;
            campaign.RecommendationsForFuture = conclusionData.RecommendationsForFuture ?? string.Empty;

            // Mettre à jour les données de réponse si fournies
            if (conclusionData.FinalTotalSent.HasValue)
            {
                campaign.TotalSent = conclusionData.FinalTotalSent.Value;
            }

            if (conclusionData.FinalTotalResponses.HasValue)
            {
                campaign.TotalResponses = conclusionData.FinalTotalResponses.Value;
            }

            // Recalculer le taux de réponse avec les données finales
            if (campaign.TotalSent > 0)
            {
                campaign.ResponseRate = (decimal)campaign.TotalResponses / campaign.TotalSent * 100;
            }
        }

        /// <summary>
        /// Obtient le rapport de résultats d'une campagne conclue
        /// </summary>
        public static CampaignResultsReport GetCampaignResults(string campaignId)
        {
            var campaign = GetCampaignById(campaignId);
            if (campaign == null)
                throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, $"Aucune campagne trouvée avec l'ID {campaignId}.");

            if (!campaign.IsConcluded)
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Les résultats ne sont disponibles que pour les campagnes conclues.");

            return new CampaignResultsReport
            {
                CampaignId = campaign.CampaignId,
                CampaignName = campaign.Name,
                CampaignType = campaign.Type,
                StartDate = campaign.StartDate,
                EndDate = campaign.EndDate,
                ConcludedDate = campaign.ConcludedDate.Value,
                
                // Données budgétaires
                PlannedBudget = campaign.Budget,
                ActualSpent = campaign.ActualSpent,
                BudgetVariance = campaign.Budget - campaign.ActualSpent,
                BudgetVariancePercentage = campaign.Budget > 0 ? ((campaign.Budget - campaign.ActualSpent) / campaign.Budget) * 100 : 0,
                
                // Données de performance
                TargetCustomersCount = campaign.TargetCustomersCount,
                TotalSent = campaign.TotalSent,
                TotalResponses = campaign.TotalResponses,
                ResponseRate = campaign.ResponseRate,
                LeadsGenerated = campaign.LeadsGenerated,
                RevenueGenerated = campaign.RevenueGenerated,
                
                // Métriques calculées
                ROI = campaign.ROI,
                CostPerLead = campaign.CostPerLead,
                CostPerResponse = campaign.TotalResponses > 0 ? campaign.ActualSpent / campaign.TotalResponses : 0,
                RevenuePerLead = campaign.LeadsGenerated > 0 ? campaign.RevenueGenerated / campaign.LeadsGenerated : 0,
                
                // Évaluation
                EfficiencyStatus = campaign.EfficiencyStatus,
                ConclusionSummary = campaign.ConclusionSummary,
                KeyInsights = campaign.KeyInsights,
                RecommendationsForFuture = campaign.RecommendationsForFuture
            };
        }

        /// <summary>
        /// Obtient toutes les campagnes conclues
        /// </summary>
        public static List<MarketingCampaign> GetConcludedCampaigns()
        {
            return _campaigns.Where(c => c.IsConcluded)
                            .OrderByDescending(c => c.ConcludedDate)
                            .ToList();
        }

        /// <summary>
        /// Obtient les campagnes terminées mais pas encore conclues
        /// </summary>
        public static List<MarketingCampaign> GetCampaignsPendingConclusion()
        {
            return _campaigns.Where(c => c.Status == "Terminée" && !c.IsConcluded)
                            .OrderBy(c => c.EndDate)
                            .ToList();
        }

        /// <summary>
        /// Génère un rapport de performance pour toutes les campagnes conclues
        /// </summary>
        public static CampaignPerformanceReport GeneratePerformanceReport(DateTime? startDate = null, DateTime? endDate = null)
        {
            var concludedCampaigns = GetConcludedCampaigns();

            // Filtrer par dates si spécifiées
            if (startDate.HasValue)
            {
                concludedCampaigns = concludedCampaigns.Where(c => c.EndDate >= startDate.Value).ToList();
            }

            if (endDate.HasValue)
            {
                concludedCampaigns = concludedCampaigns.Where(c => c.StartDate <= endDate.Value).ToList();
            }

            if (!concludedCampaigns.Any())
            {
                return new CampaignPerformanceReport
                {
                    ReportGeneratedDate = DateTime.Now,
                    PeriodStart = startDate,
                    PeriodEnd = endDate,
                    TotalCampaigns = 0
                };
            }

            return new CampaignPerformanceReport
            {
                ReportGeneratedDate = DateTime.Now,
                PeriodStart = startDate ?? concludedCampaigns.Min(c => c.StartDate),
                PeriodEnd = endDate ?? concludedCampaigns.Max(c => c.EndDate),
                TotalCampaigns = concludedCampaigns.Count,
                TotalPlannedBudget = concludedCampaigns.Sum(c => c.Budget),
                TotalActualSpent = concludedCampaigns.Sum(c => c.ActualSpent),
                TotalRevenueGenerated = concludedCampaigns.Sum(c => c.RevenueGenerated),
                TotalLeadsGenerated = concludedCampaigns.Sum(c => c.LeadsGenerated),
                TotalResponsesSent = concludedCampaigns.Sum(c => c.TotalSent),
                TotalResponsesReceived = concludedCampaigns.Sum(c => c.TotalResponses),
                AverageROI = concludedCampaigns.Average(c => c.ROI),
                AverageResponseRate = concludedCampaigns.Average(c => c.ResponseRate),
                AverageCostPerLead = concludedCampaigns.Where(c => c.LeadsGenerated > 0).Any() ? 
                    concludedCampaigns.Where(c => c.LeadsGenerated > 0).Average(c => c.CostPerLead) : 0,
                BestPerformingCampaign = concludedCampaigns.OrderByDescending(c => c.ROI).FirstOrDefault()?.Name ?? "Aucune",
                WorstPerformingCampaign = concludedCampaigns.OrderBy(c => c.ROI).FirstOrDefault()?.Name ?? "Aucune",
                CampaignsByType = concludedCampaigns.GroupBy(c => c.Type)
                    .ToDictionary(g => g.Key, g => g.Count()),
                CampaignsByEfficiency = concludedCampaigns.GroupBy(c => c.EfficiencyStatus)
                    .ToDictionary(g => g.Key, g => g.Count())
            };
        }

        /// <summary>
        /// Met à jour les données de réponse d'une campagne
        /// </summary>
        public static void UpdateCampaignResponseData(string campaignId, int totalSent, int totalResponses)
        {
            var campaign = GetCampaignById(campaignId);
            if (campaign == null)
                throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, $"Aucune campagne trouvée avec l'ID {campaignId}.");

            if (totalSent < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre total d'envois ne peut pas être négatif.");

            if (totalResponses < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre total de réponses ne peut pas être négatif.");

            if (totalResponses > totalSent)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre de réponses ne peut pas dépasser le nombre d'envois.");

            campaign.TotalSent = totalSent;
            campaign.TotalResponses = totalResponses;

            // Recalculer le taux de réponse
            if (totalSent > 0)
            {
                campaign.ResponseRate = (decimal)totalResponses / totalSent * 100;
            }
            else
            {
                campaign.ResponseRate = 0;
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
        /// Valide les données d'une campagne avec validation des dates améliorée
        /// </summary>
        private static void ValidateCampaign(MarketingCampaign campaign)
        {
            // Validation des champs requis
            if (string.IsNullOrWhiteSpace(campaign.Name))
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nom de la campagne est requis.");

            if (string.IsNullOrWhiteSpace(campaign.Type))
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le type de campagne est requis.");

            if (string.IsNullOrWhiteSpace(campaign.CreatedBy))
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "L'identifiant du créateur est requis.");

            // Validation du budget
            if (campaign.Budget < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le budget ne peut pas être négatif.");

            // Validation des dates améliorée
            ValidateCampaignDates(campaign);

            // Valider le statut
            var validStatuses = new[] { "Planifiée", "Active", "Terminée", "Annulée" };
            if (!validStatuses.Contains(campaign.Status))
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Statut invalide. Les statuts valides sont: {string.Join(", ", validStatuses)}");

            // Valider le type
            var validTypes = new[] { "Email", "Réseaux sociaux", "Publicité", "Événement" };
            if (!validTypes.Contains(campaign.Type))
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Type invalide. Les types valides sont: {string.Join(", ", validTypes)}");

            // Validation des données de réponse
            if (campaign.TotalResponses < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre de réponses ne peut pas être négatif.");

            if (campaign.TotalSent < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre d'envois ne peut pas être négatif.");

            if (campaign.TotalResponses > campaign.TotalSent)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre de réponses ne peut pas dépasser le nombre d'envois.");

            // Vérifier que les clients ciblés existent (si spécifiés)
            if (campaign.TargetCustomers != null && campaign.TargetCustomers.Any())
            {
                foreach (var customerName in campaign.TargetCustomers)
                {
                    var customer = CustomerService.GetCustomerByName(customerName);
                    if (customer == null)
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                            $"Le client ciblé '{customerName}' n'existe pas.");
                    }
                }
            }
        }

        /// <summary>
        /// Valide les données de conclusion d'une campagne
        /// </summary>
        private static void ValidateConclusionData(CampaignConclusionData conclusionData)
        {
            if (conclusionData == null)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Les données de conclusion ne peuvent pas être nulles.");

            if (string.IsNullOrWhiteSpace(conclusionData.ConclusionSummary))
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le résumé de conclusion est requis.");

            if (conclusionData.ActualSpent < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le montant dépensé ne peut pas être négatif.");

            if (conclusionData.LeadsGenerated < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre de prospects générés ne peut pas être négatif.");

            if (conclusionData.RevenueGenerated < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Les revenus générés ne peuvent pas être négatifs.");

            if (conclusionData.FinalTotalSent.HasValue && conclusionData.FinalTotalSent.Value < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre total d'envois ne peut pas être négatif.");

            if (conclusionData.FinalTotalResponses.HasValue && conclusionData.FinalTotalResponses.Value < 0)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre total de réponses ne peut pas être négatif.");

            if (conclusionData.FinalTotalSent.HasValue && conclusionData.FinalTotalResponses.HasValue &&
                conclusionData.FinalTotalResponses.Value > conclusionData.FinalTotalSent.Value)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre de réponses ne peut pas dépasser le nombre d'envois.");
        }

        /// <summary>
        /// Valide les dates d'une campagne avec des règles métier strictes
        /// </summary>
        private static void ValidateCampaignDates(MarketingCampaign campaign)
        {
            // La date de fin doit être postérieure à la date de début
            if (campaign.EndDate <= campaign.StartDate)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    "La date de fin doit être postérieure à la date de début.");

            // La durée minimale d'une campagne est d'1 jour
            if ((campaign.EndDate - campaign.StartDate).TotalDays < 1)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    "La durée minimale d'une campagne est d'1 jour.");

            // La durée maximale d'une campagne est de 2 ans
            if ((campaign.EndDate - campaign.StartDate).TotalDays > 730)
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    "La durée maximale d'une campagne est de 2 ans.");

            // Pour les nouvelles campagnes, la date de début ne peut pas être dans le passé (plus de 24h)
            if (string.IsNullOrEmpty(campaign.CampaignId) && campaign.StartDate < DateTime.Now.AddDays(-1))
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    "La date de début d'une nouvelle campagne ne peut pas être antérieure à hier.");

            // Validation spécifique selon le type de campagne
            switch (campaign.Type)
            {
                case "Événement":
                    // Les événements doivent être planifiés au moins 7 jours à l'avance
                    if (campaign.StartDate < DateTime.Now.AddDays(7) && campaign.Status == "Planifiée")
                        throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                            "Les événements doivent être planifiés au moins 7 jours à l'avance.");
                    break;

                case "Email":
                    // Les campagnes email ne peuvent pas durer plus de 90 jours
                    if ((campaign.EndDate - campaign.StartDate).TotalDays > 90)
                        throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                            "Les campagnes email ne peuvent pas durer plus de 90 jours.");
                    break;
            }
        }

        /// <summary>
        /// Remet à zéro les données pour les tests
        /// </summary>
        public static void ResetData()
        {
            _campaigns.Clear();
            _nextCampaignNumber = 1;
            LoadSampleCampaigns();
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
                TargetCustomers = new List<string> { "Jean Tremblay", "Marie Dubois", "Pierre Gagnon" },
                TotalSent = 150,
                TotalResponses = 23,
                ResponseRate = 15.33m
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

            // Campagne 3 - Publicité terminée et conclue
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
                TargetCustomers = new List<string> { "Jean Tremblay", "Marie Dubois", "Pierre Gagnon", "Sophie Lavoie" },
                TotalSent = 2000,
                TotalResponses = 95,
                ResponseRate = 4.75m,
                IsArchived = true,
                ArchivedDate = DateTime.Now.AddDays(-25),
                IsConcluded = true,
                ConcludedDate = DateTime.Now.AddDays(-28),
                ConclusionSummary = "Campagne très réussie avec un excellent ROI. Les offres Black Friday ont généré un fort engagement client.",
                ActualSpent = 7200.00m,
                LeadsGenerated = 45,
                RevenueGenerated = 18500.00m,
                KeyInsights = "Les promotions sur l'équipement de ski ont eu le meilleur taux de conversion. Les clients répondent bien aux offres limitées dans le temps.",
                RecommendationsForFuture = "Répéter ce type de campagne pour les événements saisonniers. Augmenter le budget pour les promotions ski en hiver."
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
                TargetCustomers = new List<string> { "Jean Tremblay", "Pierre Gagnon" },
                TotalSent = 0,
                TotalResponses = 0,
                ResponseRate = 0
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

            // Campagne 8 - Email terminée et conclue
            var campaign8 = new MarketingCampaign
            {
                CampaignId = "CAMP-2024-020",
                Name = "Rentrée Outdoor",
                Description = "Campagne email de rentrée pour promouvoir les activités outdoor d'automne.",
                StartDate = DateTime.Now.AddDays(-90),
                EndDate = DateTime.Now.AddDays(-60),
                Budget = 3000.00m,
                Status = "Terminée",
                Type = "Email",
                CreatedBy = "marketing_manager",
                TargetCustomers = new List<string> { "Marie Dubois", "Sophie Lavoie", "Isabelle Roy" },
                TotalSent = 800,
                TotalResponses = 120,
                ResponseRate = 15.00m,
                IsConcluded = true,
                ConcludedDate = DateTime.Now.AddDays(-58),
                ConclusionSummary = "Campagne modérément réussie avec un bon taux de réponse mais ROI limité.",
                ActualSpent = 2850.00m,
                LeadsGenerated = 25,
                RevenueGenerated = 4200.00m,
                KeyInsights = "Les emails personnalisés ont eu un meilleur taux d'ouverture. Les produits de randonnée ont généré plus d'intérêt que prévu.",
                RecommendationsForFuture = "Segmenter davantage la liste de diffusion par type d'activité. Tester des créneaux d'envoi différents."
            };
            _campaigns.Add(campaign8);

            // Mettre à jour le compteur pour les prochains IDs
            _nextCampaignNumber = 8;

            // Mettre à jour les statuts selon les dates actuelles
            UpdateAllCampaignStatuses();
        }
    }
}