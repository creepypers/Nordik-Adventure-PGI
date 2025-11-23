using System.Collections.ObjectModel;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;
using System.Linq;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the Marketing Campaigns Page
    /// </summary>
    public class MarketingCampaignsPageViewModel : ViewModelBase
    {
        private ObservableCollection<MarketingCampaign> _campaigns;
        private ObservableCollection<MarketingAlert> _alerts;
        private int _activeCampaigns;
        private string _totalBudget;
        private string _averageROI;
        private int _totalConversions;

        public MarketingCampaignsPageViewModel()
        {
            _campaigns = new ObservableCollection<MarketingCampaign>();
            _alerts = new ObservableCollection<MarketingAlert>();
            LoadCampaigns();
            LoadAlerts();
        }

        public ObservableCollection<MarketingCampaign> Campaigns
        {
            get => _campaigns;
            set => SetProperty(ref _campaigns, value);
        }

        public ObservableCollection<MarketingAlert> Alerts
        {
            get => _alerts;
            set => SetProperty(ref _alerts, value);
        }

        public int ActiveCampaigns
        {
            get => _activeCampaigns;
            set => SetProperty(ref _activeCampaigns, value);
        }

        public string TotalBudget
        {
            get => _totalBudget;
            set => SetProperty(ref _totalBudget, value);
        }

        public string AverageROI
        {
            get => _averageROI;
            set => SetProperty(ref _averageROI, value);
        }

        public int TotalConversions
        {
            get => _totalConversions;
            set => SetProperty(ref _totalConversions, value);
        }

        public void LoadCampaigns()
        {
            Campaigns.Clear();
            var campaigns = MarketingCampaignService.GetAllCampaigns();
            foreach (var campaign in campaigns)
            {
                Campaigns.Add(campaign);
            }
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            if (Campaigns != null)
            {
                ActiveCampaigns = Campaigns.Count(c => c.IsActive);
                TotalBudget = Campaigns.Sum(c => c.Budget).ToString("C");
                
                var roi = Campaigns.Any() ? Campaigns.Average(c => c.ROI) : 0;
                AverageROI = $"{roi:F2}%";
                
                TotalConversions = Campaigns.Sum(c => c.ConversionsAchieved);
            }
        }

        private void LoadAlerts()
        {
            Alerts.Clear();
            Alerts.Add(new MarketingAlert { Title = "Budget dépassé", Message = "La campagne 'Été 2024' a dépassé son budget.", Severity = "Warning" });
        }

        public void CreateCampaign(MarketingCampaign campaign)
        {
            MarketingCampaignService.AddCampaign(campaign);
            LoadCampaigns();
        }

        public void UpdateCampaign(MarketingCampaign campaign)
        {
            MarketingCampaignService.UpdateCampaign(campaign);
            LoadCampaigns();
        }

        public void DeleteCampaign(MarketingCampaign campaign)
        {
            MarketingCampaignService.DeleteCampaign(campaign.CampaignId);
            LoadCampaigns();
        }

        public void FilterCampaignsByStatus(string filter)
        {
            // TODO: Implement filtering logic
            // This might require keeping a separate list of all campaigns
        }

        public void FilterCampaignsByType(string filter)
        {
            // TODO: Implement filtering logic
        }

        public void DismissAlert(MarketingAlert alert)
        {
            Alerts.Remove(alert);
        }
    }
}
