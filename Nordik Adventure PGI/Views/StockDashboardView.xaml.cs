using System.Windows;
using Nordik_Adventure_PGI.Views.Pages;

namespace Nordik_Adventure_PGI.Views;

/// <summary>
/// Fenêtre principale du tableau de bord de gestion des stocks
/// </summary>
public partial class StockDashboardView : Window
{
    public StockDashboardView()
    {
        InitializeComponent();
        Loaded += StockDashboardView_Loaded;
    }

    private void StockDashboardView_Loaded(object sender, RoutedEventArgs e)
    {
        // Charger la page Produits par défaut au démarrage
        NavigateToPage("products");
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
    /// Navigation vers une page spécifique
    /// </summary>
    private void NavigateToPage(string? pageId)
    {
        if (string.IsNullOrEmpty(pageId))
            return;

        object? pageContent = pageId switch
        {
            "products" => new ProductsPage(),
            "categories" => new CategoriesPage(),
            "suppliers" => new SuppliersPage(),
            "purchases" => new PurchasesPage(),
            "restocking" => new RestockingPage(),
            "movements" => new MovementsPage(),
            _ => new ProductsPage()
        };

        if (pageContent != null)
        {
            MainContentControl.Content = pageContent;
        }
    }

    private void SideNavigation_Loaded(object sender, RoutedEventArgs e)
    {

    }
}