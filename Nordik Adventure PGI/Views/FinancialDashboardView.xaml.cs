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
                "PurchasesPage" => new Pages.PurchasesPage(),
                "ExpensesPage" => new Pages.ExpensesPage(),
                "AccountingPage" => new Pages.AccountingPage(),
                "ReportsPage" => new Pages.FinancialReportsPage(),
                _ => null
            };

            if (pageContent != null)
            {
                // Afficher la page et cacher le dashboard
                MainContentControl.Content = pageContent;
                MainContentControl.Visibility = Visibility.Visible;
                DashboardContent.Visibility = Visibility.Collapsed;
            }
            else if (selectedItem.Id == "Dashboard")
            {
                // Retour au tableau de bord
                MainContentControl.Content = null;
                MainContentControl.Visibility = Visibility.Collapsed;
                DashboardContent.Visibility = Visibility.Visible;
            }
        }
    }
}
