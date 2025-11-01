using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Controls
{
    public partial class CRMNavigationPanel : UserControl
    {
        public event RoutedEventHandler? DashboardClicked;
        public event RoutedEventHandler? CustomersClicked;
        public event RoutedEventHandler? InteractionsClicked;
        public event RoutedEventHandler? MarketingCampaignsClicked;
        public event RoutedEventHandler? SalesReportsClicked;

        public CRMNavigationPanel()
        {
            InitializeComponent();
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            DashboardClicked?.Invoke(this, e);
        }

        private void Customers_Click(object sender, RoutedEventArgs e)
        {
            CustomersClicked?.Invoke(this, e);
        }

        private void Interactions_Click(object sender, RoutedEventArgs e)
        {
            InteractionsClicked?.Invoke(this, e);
        }

        private void MarketingCampaigns_Click(object sender, RoutedEventArgs e)
        {
            MarketingCampaignsClicked?.Invoke(this, e);
        }

        private void SalesReports_Click(object sender, RoutedEventArgs e)
        {
            SalesReportsClicked?.Invoke(this, e);
        }
    }
}
