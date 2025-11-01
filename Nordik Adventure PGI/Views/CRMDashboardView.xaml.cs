using System.Windows;
using Nordik_Adventure_PGI.ViewModels;
using Nordik_Adventure_PGI.Views.Pages;

namespace Nordik_Adventure_PGI.Views
{
    public partial class CRMDashboardView : Window
    {
        private readonly CRMDashboardViewModel _viewModel;

        public CRMDashboardView()
        {
            InitializeComponent();
            _viewModel = new CRMDashboardViewModel();
            DataContext = _viewModel;
            
            // Démarrer directement sur la page Clients
            ContentFrame.Navigate(new CustomersPage(_viewModel));
            
            CRMNavigation.DashboardClicked += (s, e) => ContentFrame.Navigate(new CustomersPage(_viewModel));
            CRMNavigation.CustomersClicked += (s, e) => ContentFrame.Navigate(new CustomersPage(_viewModel));
            CRMNavigation.InteractionsClicked += (s, e) => ContentFrame.Navigate(new InteractionsPage(_viewModel));
            CRMNavigation.MarketingCampaignsClicked += (s, e) => ContentFrame.Navigate(new MarketingCampaignsPage());
            CRMNavigation.SalesReportsClicked += (s, e) => ContentFrame.Navigate(new CustomerSalesReportsPage(_viewModel));
        }
    }
}
