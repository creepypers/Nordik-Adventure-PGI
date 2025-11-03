using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.ViewModels
{
    public class MarketingCampaignsPageViewModel : PerformanceOptimizationService.OptimizedViewModelBase
    {
        private ObservableCollection<MarketingCampaign> _campaigns = new();
        private ObservableCollection<MarketingCampaign> _allCampaigns = new();
        private ObservableCollection<MarketingAlert> _alerts = new();

        public ObservableCollection<MarketingCampaign> Campaigns
        {
            get => _campaigns;
            set => SetProperty(value);
        }

        public ObservableCollection<MarketingAlert> Alerts
        {
            get => _alerts;
            set => SetProperty(value);
        }

        // KPI Properties
        public string ActiveCampaigns => _allCampaigns?.Count(c => c.Status == "Active").ToString() ?? "0";
        public string TotalBudget => _allCampaigns?.Sum(c => c.Budget).ToString("C") ?? "0 €";
        public string AverageROI => "N/A"; // ROI calculation would need additional data not available in current model
        public string TotalConversions => "N/A"; // Conversions would need additional data not available in current model

        public MarketingCampaignsPageViewModel()
        {
            // Utiliser les collections optimisées
            Campaigns = PerformanceOptimizationService.CreateOptimizedCollection<MarketingCampaign>();
            _allCampaigns = PerformanceOptimizationService.CreateOptimizedCollection<MarketingCampaign>();
            Alerts = PerformanceOptimizationService.CreateOptimizedCollection<MarketingAlert>();
        }

        public void LoadCampaigns()
        {
            try
            {
                // Utiliser le cache pour améliorer les performances
                var campaigns = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllMarketingCampaigns",
                    () => MarketingCampaignService.GetAllCampaigns());
                
                // Mettre à jour les collections de manière optimisée
                PerformanceOptimizationService.UpdateCollectionOptimized(_allCampaigns, campaigns);
                PerformanceOptimizationService.UpdateCollectionOptimized(Campaigns, campaigns);
                
                LoadSampleAlerts();
                UpdateKPIs();
                
                System.Diagnostics.Debug.WriteLine($"MarketingCampaignsPageViewModel: {campaigns.Count} campagnes chargées (optimisé)");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors du chargement des campagnes: {ex.Message}");
            }
        }

        private void LoadSampleAlerts()
        {
            Alerts.Clear();
            
            var sampleAlerts = new[]
            {
                new MarketingAlert
                {
                    Id = 1,
                    Title = "Budget Presque Épuisé",
                    Message = "La campagne 'Été Nordique' a utilisé 73% de son budget",
                    Type = "Warning",
                    Icon = "⚠️"
                },
                new MarketingAlert
                {
                    Id = 2,
                    Title = "ROI Faible Détecté",
                    Message = "La campagne 'Familles Aventurières' a un ROI de seulement 8%",
                    Type = "Error",
                    Icon = "🔴"
                },
                new MarketingAlert
                {
                    Id = 3,
                    Title = "Opportunité d'Optimisation",
                    Message = "Augmentez le budget de 'Aventure Hivernale 2024' pour maximiser les conversions",
                    Type = "Info",
                    Icon = "💡"
                }
            };

            foreach (var alert in sampleAlerts)
            {
                Alerts.Add(alert);
            }
        }

        public void FilterCampaignsByStatus(string status)
        {
            try
            {
                if (status == "Tous les statuts" || status == "Toutes les campagnes")
                {
                    PerformanceOptimizationService.UpdateCollectionOptimized(Campaigns, _allCampaigns);
                }
                else
                {
                    // Map UI status to service status
                    string serviceStatus = status switch
                    {
                        "Actives" => "Active",
                        "Planifiées" => "Planifiée",
                        "Terminées" => "Terminée",
                        "Annulées" => "Annulée",
                        _ => status
                    };

                    // Utiliser le filtrage optimisé
                    var filtered = PerformanceOptimizationService.ApplyFiltersOptimized(
                        _allCampaigns,
                        campaign => campaign.Status == serviceStatus);
                    
                    PerformanceOptimizationService.UpdateCollectionOptimized(Campaigns, filtered);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors du filtrage des campagnes: {ex.Message}");
            }
        }

        public void CreateCampaign(MarketingCampaign campaign)
        {
            try
            {
                MarketingCampaignService.CreateCampaign(campaign);
                
                // Invalider le cache
                PerformanceOptimizationService.CacheManager.InvalidateCache("AllMarketingCampaigns");
                
                // Ajouter de manière optimisée sur le thread UI
                PerformanceOptimizationService.ExecuteOnUIThread(() =>
                {
                    _allCampaigns.Add(campaign);
                    
                    // Add to current view if it matches current filter
                    var currentFilter = GetCurrentStatusFilter();
                    if (ShouldShowCampaignInFilter(campaign, currentFilter))
                    {
                        Campaigns.Add(campaign);
                    }
                });
                
                UpdateKPIs();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la création de la campagne: {ex.Message}");
                throw; // Re-throw to let the UI handle the error
            }
        }

        public void UpdateCampaign(MarketingCampaign campaign)
        {
            try
            {
                MarketingCampaignService.UpdateCampaign(campaign);
                
                // Invalider le cache
                PerformanceOptimizationService.CacheManager.InvalidateCache("AllMarketingCampaigns");
                
                // Mettre à jour de manière optimisée sur le thread UI
                PerformanceOptimizationService.ExecuteOnUIThread(() =>
                {
                    // Find and update in collections
                    var existingInAll = _allCampaigns.FirstOrDefault(c => c.CampaignId == campaign.CampaignId);
                    if (existingInAll != null)
                    {
                        var index = _allCampaigns.IndexOf(existingInAll);
                        _allCampaigns[index] = campaign;
                    }

                    var existingInFiltered = Campaigns.FirstOrDefault(c => c.CampaignId == campaign.CampaignId);
                    if (existingInFiltered != null)
                    {
                        var index = Campaigns.IndexOf(existingInFiltered);
                        Campaigns[index] = campaign;
                    }
                });
                
                UpdateKPIs();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la mise à jour de la campagne: {ex.Message}");
                throw; // Re-throw to let the UI handle the error
            }
        }

        public void DeleteCampaign(MarketingCampaign campaign)
        {
            try
            {
                MarketingCampaignService.DeleteCampaign(campaign.CampaignId);
                
                // Invalider le cache
                PerformanceOptimizationService.CacheManager.InvalidateCache("AllMarketingCampaigns");
                
                // Supprimer de manière optimisée sur le thread UI
                PerformanceOptimizationService.ExecuteOnUIThread(() =>
                {
                    _allCampaigns.Remove(campaign);
                    Campaigns.Remove(campaign);
                });
                
                UpdateKPIs();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la suppression de la campagne: {ex.Message}");
                throw; // Re-throw to let the UI handle the error
            }
        }

        public void FilterCampaignsByType(string type)
        {
            try
            {
                if (string.IsNullOrEmpty(type) || type == "Tous les types")
                {
                    PerformanceOptimizationService.UpdateCollectionOptimized(Campaigns, _allCampaigns);
                }
                else
                {
                    // Utiliser le filtrage optimisé
                    var filtered = PerformanceOptimizationService.ApplyFiltersOptimized(
                        _allCampaigns,
                        campaign => campaign.Type == type);
                    
                    PerformanceOptimizationService.UpdateCollectionOptimized(Campaigns, filtered);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors du filtrage des campagnes par type: {ex.Message}");
            }
        }

        public List<Customer> GetAvailableCustomers()
        {
            try
            {
                // Utiliser le cache pour les clients
                return PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllCustomers",
                    () => CustomerService.GetAllCustomers());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la récupération des clients: {ex.Message}");
                return new List<Customer>();
            }
        }

        private string GetCurrentStatusFilter()
        {
            // This would need to be tracked when filtering is applied
            // For now, return empty to show all
            return string.Empty;
        }

        private bool ShouldShowCampaignInFilter(MarketingCampaign campaign, string filter)
        {
            if (string.IsNullOrEmpty(filter) || filter == "Tous les statuts")
                return true;

            string serviceStatus = filter switch
            {
                "Actives" => "Active",
                "Planifiées" => "Planifiée", 
                "Terminées" => "Terminée",
                "Annulées" => "Annulée",
                _ => filter
            };

            return campaign.Status == serviceStatus;
        }

        public void ConcludeCampaign(string campaignId, CampaignConclusionData conclusionData)
        {
            try
            {
                MarketingCampaignService.ConcludeCampaign(campaignId, conclusionData);
                
                // Invalider le cache
                PerformanceOptimizationService.CacheManager.InvalidateCache("AllMarketingCampaigns");
                
                // Recharger les campagnes pour refléter les changements
                LoadCampaigns();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la conclusion de la campagne: {ex.Message}");
                throw; // Re-throw to let the UI handle the error
            }
        }

        public CampaignResultsReport GetCampaignResults(string campaignId)
        {
            try
            {
                return MarketingCampaignService.GetCampaignResults(campaignId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la récupération des résultats: {ex.Message}");
                throw; // Re-throw to let the UI handle the error
            }
        }

        public List<MarketingCampaign> GetCampaignsPendingConclusion()
        {
            try
            {
                return MarketingCampaignService.GetCampaignsPendingConclusion();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la récupération des campagnes en attente: {ex.Message}");
                return new List<MarketingCampaign>();
            }
        }

        public List<MarketingCampaign> GetConcludedCampaigns()
        {
            try
            {
                return MarketingCampaignService.GetConcludedCampaigns();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la récupération des campagnes conclues: {ex.Message}");
                return new List<MarketingCampaign>();
            }
        }

        public void DismissAlert(MarketingAlert alert)
        {
            Alerts.Remove(alert);
        }

        private void UpdateKPIs()
        {
            OnPropertyChanged(nameof(ActiveCampaigns));
            OnPropertyChanged(nameof(TotalBudget));
            OnPropertyChanged(nameof(AverageROI));
            OnPropertyChanged(nameof(TotalConversions));
        }

        // PropertyChanged is now handled by OptimizedViewModelBase
    }



    public class MarketingAlert : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;

        public Brush AlertColor
        {
            get
            {
                return Type switch
                {
                    "Error" => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                    "Warning" => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                    "Info" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
                    _ => new SolidColorBrush(Color.FromRgb(96, 125, 139))
                };
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}