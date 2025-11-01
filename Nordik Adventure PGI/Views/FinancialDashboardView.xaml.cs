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
        // Initialiser la navigation pour le module financier
        InitializeFinancialNavigation();
        
        // Charger la page Vue d'ensemble par défaut au démarrage
        NavigateToPage("overview");
    }

    /// <summary>
    /// Initialise les éléments de navigation spécifiques au module financier
    /// </summary>
    private void InitializeFinancialNavigation()
    {
        if (SideNavigation != null)
        {
            SideNavigation.NavigationItems = new System.Collections.ObjectModel.ObservableCollection<Models.NavigationItem>
            {
                new Models.NavigationItem { Id = "overview", Name = "Vue d'ensemble", Icon = "📊", IsSelected = true },
                new Models.NavigationItem { Id = "payments", Name = "Paiements", Icon = "💳" },
                new Models.NavigationItem { Id = "purchases", Name = "Achats", Icon = "🛒" },
                new Models.NavigationItem { Id = "invoices", Name = "Factures", Icon = "📄" },
                new Models.NavigationItem { Id = "accounting", Name = "Comptabilité", Icon = "🧮" },
                new Models.NavigationItem { Id = "expenses", Name = "Dépenses", Icon = "💸" },
                new Models.NavigationItem { Id = "financial-reports", Name = "Rapports Financiers", Icon = "📈" }
            };
        }
    }

    /// <summary>
    /// Gestionnaire de changement de navigation
    /// </summary>
    private void SideNavigation_NavigationChanged(object sender, RoutedEventArgs e)
    {
        var navigationId = SideNavigation.GetSelectedNavigationId();
        NavigateToPage(navigationId);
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