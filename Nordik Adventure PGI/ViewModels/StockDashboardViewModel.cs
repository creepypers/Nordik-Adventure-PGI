using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Controls;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels;

/// <summary>
/// ViewModel principal pour le tableau de bord de gestion des stocks
/// </summary>
public class StockDashboardViewModel : INotifyPropertyChanged
{
    private ObservableCollection<Product> _products;
    private ObservableCollection<StockMovement> _stockMovements;
    private DashboardSummary _dashboardSummary;
    private Product? _selectedProduct;
    private string _searchText = string.Empty;
    private bool _isLoading;
    private ObservableCollection<CategoryStockViewModel> _categoryStockData;
    private ObservableCollection<StockTrendData> _trendData;

    public StockDashboardViewModel()
    {
        _products = new ObservableCollection<Product>();
        _stockMovements = new ObservableCollection<StockMovement>();
        _dashboardSummary = new DashboardSummary();
        _categoryStockData = new ObservableCollection<CategoryStockViewModel>();
        _trendData = new ObservableCollection<StockTrendData>();

        // Initialisation des commandes
        AddProductCommand = new RelayCommand(AddProduct);
        EditProductCommand = new RelayCommand(EditProduct, CanEditProduct);
        DeleteProductCommand = new RelayCommand(DeleteProduct, CanDeleteProduct);
        CreateSupplierOrderCommand = new RelayCommand(CreateSupplierOrder, CanCreateSupplierOrder);
        SearchCommand = new RelayCommand(ExecuteSearch);
        RefreshDataCommand = new RelayCommand(RefreshData);

        // Chargement initial des données de démonstration
        LoadSampleData();
    }

    #region Propriétés

    /// <summary>
    /// Collection observable des produits
    /// </summary>
    public ObservableCollection<Product> Products
    {
        get => _products;
        set => SetProperty(ref _products, value);
    }

    /// <summary>
    /// Collection observable des mouvements de stock
    /// </summary>
    public ObservableCollection<StockMovement> StockMovements
    {
        get => _stockMovements;
        set => SetProperty(ref _stockMovements, value);
    }

    /// <summary>
    /// Données de synthèse pour les cartes du tableau de bord
    /// </summary>
    public DashboardSummary DashboardSummary
    {
        get => _dashboardSummary;
        set => SetProperty(ref _dashboardSummary, value);
    }

    /// <summary>
    /// Produit actuellement sélectionné dans le tableau
    /// </summary>
    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                // Notifier les commandes que l'état peut avoir changé
                CommandManager.InvalidateRequerySuggested();
                OnPropertyChanged(nameof(HasSelectedProduct));
            }
        }
    }

    /// <summary>
    /// Texte de recherche pour filtrer les produits
    /// </summary>
    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    /// <summary>
    /// Indique si une opération de chargement est en cours
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    /// <summary>
    /// Collection filtrée des produits en stock faible
    /// </summary>
    public IEnumerable<Product> LowStockProducts => Products.Where(p => p.IsLowStock);

    /// <summary>
    /// Collection des mouvements récents (derniers 10)
    /// </summary>
    public IEnumerable<StockMovement> RecentMovements => StockMovements
        .OrderByDescending(m => m.Date)
        .Take(10);

    /// <summary>
    /// Indique si un produit est sélectionné (pour l'activation des boutons)
    /// </summary>
    public bool HasSelectedProduct => SelectedProduct != null;

    /// <summary>
    /// Nombre de catégories distinctes
    /// </summary>
    public int CategoryCount => Products.Select(p => p.Category).Distinct().Count();

    /// <summary>
    /// Nombre de produits actifs
    /// </summary>
    public int ActiveProductsCount => Products.Count(p => p.Status == ProductStatus.Actif);

    /// <summary>
    /// Nombre de produits à réapprovisionner
    /// </summary>
    public int ProductsToRestock => Products.Count(p => p.IsLowStock);

    /// <summary>
    /// Données des catégories de stock pour le graphique
    /// </summary>
    public ObservableCollection<CategoryStockViewModel> CategoryStockData
    {
        get => _categoryStockData;
        set => SetProperty(ref _categoryStockData, value);
    }

    /// <summary>
    /// Données de tendance temporelle pour le graphique linéaire
    /// </summary>
    public ObservableCollection<StockTrendData> TrendData
    {
        get => _trendData;
        set => SetProperty(ref _trendData, value);
    }

    #endregion

    #region Commandes

    /// <summary>
    /// Commande pour ajouter un nouveau produit
    /// </summary>
    public ICommand AddProductCommand { get; }

    /// <summary>
    /// Commande pour modifier le produit sélectionné
    /// </summary>
    public ICommand EditProductCommand { get; }

    /// <summary>
    /// Commande pour supprimer le produit sélectionné
    /// </summary>
    public ICommand DeleteProductCommand { get; }

    /// <summary>
    /// Commande pour créer une commande fournisseur
    /// </summary>
    public ICommand CreateSupplierOrderCommand { get; }

    /// <summary>
    /// Commande pour exécuter une recherche
    /// </summary>
    public ICommand SearchCommand { get; }

    /// <summary>
    /// Commande pour actualiser les données
    /// </summary>
    public ICommand RefreshDataCommand { get; }

    #endregion

    #region Méthodes des commandes

    private void AddProduct()
    {
        var dialog = new Views.AddEditProductWindow();
        if (dialog.ShowDialog() == true)
        {
            Products.Add(dialog.Product);
            UpdateDashboardSummary();
        }
    }

    private void EditProduct()
    {
        if (SelectedProduct == null) return;

        var dialog = new Views.AddEditProductWindow(SelectedProduct);
        if (dialog.ShowDialog() == true)
        {
            var index = Products.IndexOf(SelectedProduct);
            if (index >= 0)
            {
                Products[index] = dialog.Product;
                UpdateDashboardSummary();
            }
        }
    }

    private bool CanEditProduct()
    {
        return SelectedProduct != null;
    }

    private void DeleteProduct()
    {
        if (SelectedProduct == null) return;

        Products.Remove(SelectedProduct);
        SelectedProduct = null;
        UpdateDashboardSummary();
    }

    private bool CanDeleteProduct()
    {
        return SelectedProduct != null;
    }

    private void CreateSupplierOrder()
    {
        var lowStockProducts = LowStockProducts.ToList();
        if (!lowStockProducts.Any())
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show("Aucun produit ne nécessite de réapprovisionnement.", 
                    "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            return;
        }

        Application.Current.Dispatcher.Invoke(() =>
        {
            var dialog = new Views.RestockWindow(lowStockProducts);
            if (dialog.ShowDialog() == true)
            {
                foreach (var restockProduct in dialog.Products.Where(p => p.IsSelected && p.OrderQuantity > 0))
                {
                    var movement = new StockMovement
                    {
                        Date = DateTime.Now,
                        ProductSKU = restockProduct.SKU,
                        ProductName = restockProduct.Name,
                        Quantity = restockProduct.OrderQuantity,
                        Type = MovementType.IN,
                        Reference = $"CMD{DateTime.Now:yyyyMMddHHmmss}",
                        Description = "Commande de réapprovisionnement"
                    };

                    StockMovements.Add(movement);
                }
                
                UpdateDashboardSummary();
            }
        });
    }

    private bool CanCreateSupplierOrder()
    {
        return LowStockProducts.Any();
    }

    private void ExecuteSearch()
    {
        // TODO: Implémenter la logique de recherche/filtrage
        // Pour l'instant, la recherche sera gérée par la vue
    }

    private void RefreshData()
    {
        IsLoading = true;

        // Simuler un chargement asynchrone
        Task.Run(async () =>
        {
            await Task.Delay(1000); // Simuler une opération réseau

            // Mettre à jour sur le thread UI
            Application.Current.Dispatcher.Invoke(() =>
            {
                UpdateDashboardSummary();
                IsLoading = false;
            });
        });
    }

    #endregion

    #region Méthodes privées

    /// <summary>
    /// Met à jour les données de synthèse du tableau de bord
    /// </summary>
    private void UpdateDashboardSummary()
    {
        DashboardSummary.TotalStockValue = Products.Sum(p => p.TotalStockValue);
        DashboardSummary.ProductsToRestock = Products.Count(p => p.IsLowStock);
        DashboardSummary.ActiveSuppliers = Products.Select(p => p.Supplier).Distinct().Count();

        // Notifier les changements des propriétés calculées
        OnPropertyChanged(nameof(CategoryCount));
        OnPropertyChanged(nameof(ActiveProductsCount));
        OnPropertyChanged(nameof(ProductsToRestock));
        OnPropertyChanged(nameof(LowStockProducts));

        // Mettre à jour la répartition par catégorie
        var categoryGroups = Products
            .GroupBy(p => p.Category)
            .Select(g => new CategoryStock
            {
                Category = g.Key,
                TotalQuantity = g.Sum(p => p.Quantity),
                TotalValue = g.Sum(p => p.TotalStockValue),
                ProductCount = g.Count()
            })
            .ToList();

        // Calculer les pourcentages
        var totalValue = categoryGroups.Sum(c => c.TotalValue);
        if (totalValue > 0)
        {
            foreach (var category in categoryGroups)
            {
                category.Percentage = (double)(category.TotalValue / totalValue) * 100;
            }
        }

        DashboardSummary.StockByCategory.Clear();
        CategoryStockData.Clear();
        
        // Palette de couleurs pour les catégories
        var categoryColors = new[]
        {
            new SolidColorBrush(Color.FromRgb(217, 162, 153)), // #D9A299 - Accent
            new SolidColorBrush(Color.FromRgb(220, 197, 178)), // #DCC5B2 - Interface Elements
            new SolidColorBrush(Color.FromRgb(240, 228, 211)), // #F0E4D3 - Secondary Background
            new SolidColorBrush(Color.FromRgb(76, 175, 80)),   // Vert
            new SolidColorBrush(Color.FromRgb(255, 152, 0)),   // Orange
            new SolidColorBrush(Color.FromRgb(103, 58, 183)),  // Violet
            new SolidColorBrush(Color.FromRgb(233, 30, 99)),   // Rose
            new SolidColorBrush(Color.FromRgb(0, 150, 136))    // Teal
        };
        
        for (int i = 0; i < categoryGroups.Count; i++)
        {
            var category = categoryGroups[i];
            DashboardSummary.StockByCategory.Add(category);
            
            // Créer le ViewModel étendu pour le graphique
            var categoryViewModel = new CategoryStockViewModel
            {
                Category = category.Category,
                TotalQuantity = category.TotalQuantity,
                TotalValue = category.TotalValue,
                ProductCount = category.ProductCount,
                Percentage = category.Percentage,
                CategoryColor = categoryColors[i % categoryColors.Length]
            };
            
            CategoryStockData.Add(categoryViewModel);
        }
    }

    /// <summary>
    /// Charge des données de démonstration
    /// </summary>
    private void LoadSampleData()
    {
        // Produits de démonstration
        var sampleProducts = new[]
        {
            new Product
            {
                SKU = "SKU001",
                Name = "Tente 4 saisons",
                Category = "Camping",
                Quantity = 15,
                Threshold = 5,
                Supplier = "Outdoor Gear Inc.",
                SalePrice = 299.99m,
                CostPrice = 180.00m,
                Status = ProductStatus.Actif
            },
            new Product
            {
                SKU = "SKU002",
                Name = "Sac de couchage -20°C",
                Category = "Camping",
                Quantity = 3,
                Threshold = 8,
                Supplier = "Mountain Equipment",
                SalePrice = 199.99m,
                CostPrice = 120.00m,
                Status = ProductStatus.Actif
            },
            new Product
            {
                SKU = "SKU003",
                Name = "Bottes de randonnée",
                Category = "Chaussures",
                Quantity = 25,
                Threshold = 10,
                Supplier = "Trail Masters",
                SalePrice = 149.99m,
                CostPrice = 90.00m,
                Status = ProductStatus.Actif
            },
            new Product
            {
                SKU = "SKU004",
                Name = "Veste imperméable",
                Category = "Vêtements",
                Quantity = 2,
                Threshold = 12,
                Supplier = "Weather Shield Co.",
                SalePrice = 89.99m,
                CostPrice = 55.00m,
                Status = ProductStatus.Actif
            },
            new Product
            {
                SKU = "SKU005",
                Name = "Lampe frontale LED",
                Category = "Éclairage",
                Quantity = 45,
                Threshold = 15,
                Supplier = "Bright Light Systems",
                SalePrice = 39.99m,
                CostPrice = 22.00m,
                Status = ProductStatus.Actif
            }
        };

        foreach (var product in sampleProducts)
        {
            Products.Add(product);
        }

        // Charger les mouvements de stock réels depuis le service
        LoadRealStockMovements();

        // Générer des données de tendance
        GenerateTrendData();

        // Mettre à jour les données de synthèse
        UpdateDashboardSummary();
    }

    /// <summary>
    /// Charge les mouvements de stock réels depuis le service
    /// </summary>
    private void LoadRealStockMovements()
    {
        try
        {
            // Récupérer les mouvements récents (30 derniers jours)
            var recentMovements = StockMovementService.GetRecentMovements(30);
            
            StockMovements.Clear();
            foreach (var movement in recentMovements.OrderByDescending(m => m.Date).Take(50))
            {
                StockMovements.Add(movement);
            }
            
            // Si aucun mouvement réel, ajouter quelques exemples pour la démonstration
            if (!StockMovements.Any())
            {
                LoadSampleMovements();
            }
        }
        catch (Exception ex)
        {
            ServiceLogger.LogError("StockDashboardViewModel", "LoadRealStockMovements", 
                "Erreur lors du chargement des mouvements", ex);
            LoadSampleMovements();
        }
    }

    /// <summary>
    /// Charge des mouvements d'exemple si aucun mouvement réel n'existe
    /// </summary>
    private void LoadSampleMovements()
    {
        var sampleMovements = new[]
        {
            new StockMovement
            {
                Date = DateTime.Now.AddDays(-1),
                ProductSKU = "DEMO-001",
                ProductName = "Produit de démonstration",
                Quantity = 5,
                Type = MovementType.OUT,
                Reference = "DEMO-VTE001",
                Description = "Mouvement de démonstration - Sortie"
            },
            new StockMovement
            {
                Date = DateTime.Now.AddDays(-2),
                ProductSKU = "DEMO-002",
                ProductName = "Produit de démonstration 2",
                Quantity = 10,
                Type = MovementType.IN,
                Reference = "DEMO-CMD001",
                Description = "Mouvement de démonstration - Entrée"
            }
        };

        foreach (var movement in sampleMovements)
        {
            StockMovements.Add(movement);
        }
    }

    /// <summary>
    /// Génère des données de tendance pour les 6 derniers mois
    /// </summary>
    private void GenerateTrendData()
    {
        TrendData.Clear();
        
        var baseValue = 20000m;
        var random = new Random();
        
        for (int i = 5; i >= 0; i--)
        {
            var date = DateTime.Now.AddMonths(-i);
            var variation = (decimal)(random.NextDouble() * 0.3 - 0.15); // Variation de ±15%
            var value = baseValue * (1 + variation);
            
            var trendData = new StockTrendData
            {
                Date = date,
                TotalValue = value,
                TotalQuantity = (int)(value / 50), // Approximation basée sur la valeur
                Period = date.ToString("MMM yyyy")
            };
            
            TrendData.Add(trendData);
            baseValue = value; // Utiliser la valeur précédente comme base pour la suivante
        }
    }

    #endregion

    #region INotifyPropertyChanged

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    #endregion
}