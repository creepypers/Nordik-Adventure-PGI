using System.Collections.ObjectModel;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the Marketing Campaigns Page
    /// </summary>
    public class MarketingCampaignsPageViewModel : ViewModelBase
    {
        private ObservableCollection<MarketingCampaign> _campaigns;

        public MarketingCampaignsPageViewModel()
        {
            _campaigns = new ObservableCollection<MarketingCampaign>();
            LoadCampaigns();
        }

        public ObservableCollection<MarketingCampaign> Campaigns
        {
            get => _campaigns;
            set => SetProperty(ref _campaigns, value);
        }

        private void LoadCampaigns()
        {
            // TODO: Load from MarketingCampaignService when implemented
            Campaigns.Clear();
        }
    }
}
