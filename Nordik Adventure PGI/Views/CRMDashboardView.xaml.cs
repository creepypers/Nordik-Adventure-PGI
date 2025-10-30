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
            
            ContentFrame.Navigate(new CRMOverviewPage(_viewModel));
            
            CRMNavigation.DashboardClicked += (s, e) => ContentFrame.Navigate(new CRMOverviewPage(_viewModel));
            CRMNavigation.CustomersClicked += (s, e) => ContentFrame.Navigate(new CustomersPage(_viewModel));
            CRMNavigation.InteractionsClicked += (s, e) => ContentFrame.Navigate(new InteractionsPage(_viewModel));
            CRMNavigation.SalesReportsClicked += (s, e) => ContentFrame.Navigate(new CustomerSalesReportsPage(_viewModel));
        }
    }
}
