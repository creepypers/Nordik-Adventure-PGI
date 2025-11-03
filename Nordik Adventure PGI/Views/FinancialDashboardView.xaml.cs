using System.Windows;
using Nordik_Adventure_PGI.Views.Pages;

namespace Nordik_Adventure_PGI.Views;

/// <summary>
/// Fenêtre principale du tableau de bord financier
/// </summary>
public partial class FinancialDashboardView : Window
{
    public FinancialDashboardView()
    {
        InitializeComponent();
        Loaded += FinancialDashboardView_Loaded;
    }

    private void FinancialDashboardView_Loaded(object sender, RoutedEventArgs e)
    {
        // Charger la page Tableau de bord par défaut au démarrage
        NavigateToPage("Dashboard");
    }

    /// <summary>
    /// Gestionnaire de changement de navigation
    /// </summary>
    private void SideNavigation_NavigationChanged(object sender, Models.NavigationItem selectedItem)
    {
        NavigateToPage(selectedItem?.Id);
    }

    /// <summary>
    /// Navigation vers une page spécifique du module financier
    /// </summary>
    private void NavigateToPage(string? pageId)
    {
        if (string.IsNullOrEmpty(pageId))
            return;

        object? pageContent = pageId switch
        {
            "Dashboard" => new FinancialOverviewPage(),
            "SalesPage" => new SalesPage(),
            "CustomerOrdersPage" => new CustomerOrdersPage(),
            "InvoicesPage" => new InvoicesPage(),
            "PaymentsPage" => new PaymentsPage(),
            "PaymentRecordingPage" => new PaymentRecordingPage(),
            "PurchasesPage" => new PurchasesPage(),
            "ExpensesPage" => new ExpensesPage(),
            "AccountingPage" => new AccountingPage(),
            "TaxConfigurationPage" => new TaxConfigurationPage(),
            "ReportsPage" => new FinancialReportsPage(),
            "overview" => new FinancialOverviewPage(),
            "financial-reports" => new FinancialReportsPage(),
            "expenses" => new ExpensesPage(),
            "invoices" => new InvoicesPage(),
            "payments" => new PaymentsPage(),
            "purchases" => new PurchasesPage(),
            "accounting" => new AccountingPage(),
            _ => new FinancialOverviewPage()
        };

        if (pageContent != null)
        {
            MainContentControl.Content = pageContent;
        }
    }


}