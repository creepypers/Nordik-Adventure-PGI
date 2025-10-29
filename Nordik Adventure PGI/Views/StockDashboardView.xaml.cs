using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.ViewModels;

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