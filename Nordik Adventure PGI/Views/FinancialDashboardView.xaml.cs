using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class FinancialDashboardView : Window
    {
        public FinancialDashboardView()
        {
            InitializeComponent();
        }

        private void FinancialNavigation_NavigationChanged(object sender, NavigationItem selectedItem)
        {
            if (selectedItem == null) return;

            UserControl? pageContent = selectedItem.Id switch
            {
                "Dashboard" => null, // Afficher le tableau de bord par défaut
                "SalesPage" => new Pages.SalesPage(),
                "InvoicesPage" => new Pages.InvoicesPage(),
                "PaymentsPage" => new Pages.PaymentsPage(),
                _ => null
            };

            if (pageContent != null)
            {
                MainContentControl.Content = pageContent;
            }
            else if (selectedItem.Id == "Dashboard")
            {
                // Retour au tableau de bord
                MainContentControl.Content = null;
            }
        }
    }
}
