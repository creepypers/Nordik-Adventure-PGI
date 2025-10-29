using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.ViewModels;
using Nordik_Adventure_PGI.Views.Pages;

namespace Nordik_Adventure_PGI.Views;

/// <summary>
/// Fenêtre principale du tableau de bord de gestion des stocks
/// Interface complète avec tous les contrôles et fonctionnalités
/// </summary>
public partial class StockDashboardView : Window
{
    public StockDashboardView()
    {
        InitializeComponent();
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
            "dashboard" => CreateDashboardContent(),
            "products" => new ProductsPage(),
            "suppliers" => new SuppliersPage(),
            "restocking" => new RestockingPage(),
            "movements" => new MovementsPage(),
            "reports" => new ReportsPage(),
            _ => CreateDashboardContent()
        };

        if (pageContent != null)
        {
            MainContentControl.Content = pageContent;
        }
    }

    /// <summary>
    /// Crée le contenu du tableau de bord principal
    /// </summary>
    private ScrollViewer CreateDashboardContent()
    {
        var scrollViewer = new ScrollViewer
        {
            Style = (Style)FindResource("MainScrollViewerStyle")
        };

        var stackPanel = new StackPanel();

        // Summary Cards Grid
        var cardsGrid = new Grid { Margin = new Thickness(0, 10, 0, 30) };
        cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        if (DataContext is ViewModels.StockDashboardViewModel vm)
        {
            // Carte Valeur totale
            var card1 = new Controls.BlobCard
            {
                Title = "Valeur totale du stock",
                Value = vm.DashboardSummary.FormattedTotalStockValue,
                Icon = "💰",
                Height = 160,
                Margin = new Thickness(0, 0, 10, 0)
            };
            Grid.SetColumn(card1, 0);
            cardsGrid.Children.Add(card1);

            // Carte Produits à réapprovisionner
            var card2 = new Controls.BlobCard
            {
                Title = "Produits à réapprovisionner",
                Value = vm.DashboardSummary.ProductsToRestock.ToString(),
                Icon = "⚠️",
                Height = 160,
                Margin = new Thickness(10, 0, 10, 0)
            };
            Grid.SetColumn(card2, 1);
            cardsGrid.Children.Add(card2);

            // Carte Fournisseurs actifs
            var card3 = new Controls.BlobCard
            {
                Title = "Fournisseurs actifs",
                Value = vm.DashboardSummary.ActiveSuppliers.ToString(),
                Icon = "🏢",
                Height = 160,
                Margin = new Thickness(10, 0, 0, 0)
            };
            Grid.SetColumn(card3, 2);
            cardsGrid.Children.Add(card3);
        }

        stackPanel.Children.Add(cardsGrid);

        // Charts Grid
        var chartsGrid = new Grid { Margin = new Thickness(0, 0, 0, 30) };
        chartsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        chartsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        if (DataContext is ViewModels.StockDashboardViewModel vm2)
        {
            // Graphique circulaire
            var pieChart = new Controls.StockChartSection
            {
                CategoryStockData = vm2.CategoryStockData,
                Height = 450,
                Margin = new Thickness(0, 0, 15, 0)
            };
            Grid.SetColumn(pieChart, 0);
            chartsGrid.Children.Add(pieChart);

            // Graphique linéaire
            var lineChart = new Controls.LineChartSection
            {
                TrendData = vm2.TrendData,
                Height = 450,
                Margin = new Thickness(15, 0, 0, 0)
            };
            Grid.SetColumn(lineChart, 1);
            chartsGrid.Children.Add(lineChart);

            stackPanel.Children.Add(chartsGrid);

            // Graphique en barres
            var barChart = new Controls.BarChartSection
            {
                CategoryStockData = vm2.CategoryStockData,
                Height = 400,
                Margin = new Thickness(0, 0, 0, 30)
            };
            stackPanel.Children.Add(barChart);
        }

        scrollViewer.Content = stackPanel;
        return scrollViewer;
    }

    /// <summary>
    /// Gestionnaire d'événement pour l'initialisation de la fenêtre
    /// </summary>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Vérifier que le DataContext est correctement configuré
        if (DataContext is StockDashboardViewModel viewModel)
        {
            // Le ViewModel est déjà initialisé avec des données de démonstration
            // Aucune action supplémentaire nécessaire pour l'instant
        }
        
        // Ajuster la mise en page initiale
        AdjustLayoutForSize();
        
        // Donner le focus au champ de recherche si disponible
        FocusSearchBox();
    }

    /// <summary>
    /// Gestionnaire d'événement pour les changements de taille
    /// Permet une mise en page responsive
    /// </summary>
    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        AdjustLayoutForSize();
    }

    /// <summary>
    /// Ajuste la mise en page selon la taille de la fenêtre
    /// </summary>
    private void AdjustLayoutForSize()
    {
        // Pour les écrans très larges (> 1400px), on pourrait ajuster l'espacement
        if (ActualWidth > 1400)
        {
            // Augmenter l'espacement pour les grands écrans
            if (FindName("MainScrollViewer") is ScrollViewer scrollViewer)
            {
                scrollViewer.Padding = new Thickness(30);
            }
        }
        else if (ActualWidth < 1000)
        {
            // Réduire l'espacement pour les écrans plus petits
            if (FindName("MainScrollViewer") is ScrollViewer scrollViewer)
            {
                scrollViewer.Padding = new Thickness(15);
            }
        }
    }

    /// <summary>
    /// Méthode pour actualiser les données du tableau de bord
    /// </summary>
    public void RefreshDashboard()
    {
        if (DataContext is StockDashboardViewModel viewModel)
        {
            viewModel.RefreshDataCommand.Execute(null);
        }
    }

    /// <summary>
    /// Méthode pour définir le focus sur le champ de recherche
    /// </summary>
    public void FocusSearchBox()
    {
        // Rechercher le champ de recherche dans l'arbre visuel et lui donner le focus
        // Cette méthode sera appelée après le chargement de la fenêtre
    }
}