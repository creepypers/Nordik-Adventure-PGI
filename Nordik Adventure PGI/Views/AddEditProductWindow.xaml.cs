using System.Windows;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views;

public partial class AddEditProductWindow : Window
{
    public Product Product { get; set; }
    public bool IsEditMode { get; set; }
    
    public AddEditProductWindow(Product? product = null)
    {
        InitializeComponent();
        
        if (product != null)
        {
            IsEditMode = true;
            Product = new Product
            {
                ProductId = product.ProductId,
                SKU = product.SKU,
                Name = product.Name,
                Category = product.Category,
                CategoryId = product.CategoryId,
                Quantity = product.Quantity,
                Threshold = product.Threshold,
                Supplier = product.Supplier,
                SupplierId = product.SupplierId,
                Warehouse = product.Warehouse,
                WarehouseId = product.WarehouseId,
                SalePrice = product.SalePrice,
                CostPrice = product.CostPrice,
                Status = product.Status
            };
            Title = "Modifier le produit";
            WindowTitleTextBlock.Text = "Modifier un produit";
        }
        else
        {
            IsEditMode = false;
            Product = new Product
            {
                Status = ProductStatus.Actif
            };
            Title = "Ajouter un produit";
            WindowTitleTextBlock.Text = "Ajouter un produit";
        }
        
        LoadComboBoxData();
        DataContext = Product;
    }
    
    private void LoadComboBoxData()
    {
        // Charger les catégories actives
        var categories = CategoryService.GetActiveCategories();
        CategoryComboBox.ItemsSource = categories;
        
        // Charger les fournisseurs actifs
        var suppliers = SupplierService.GetActiveSuppliers();
        SupplierComboBox.ItemsSource = suppliers;

        // Assurer qu'un entrepôt existe et charger les entrepôts
        WarehouseService.EnsureDefaultWarehouseExists();
        var warehouses = WarehouseService.GetActiveWarehouses();
        WarehouseComboBox.ItemsSource = warehouses;
        
        // Si c'est un nouveau produit, sélectionner l'entrepôt par défaut
        if (!IsEditMode && Product.WarehouseId == 0 && warehouses.Any())
        {
            Product.WarehouseId = warehouses.First().WarehouseId;
        }
    }
    
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        // Validation basique
        if (string.IsNullOrWhiteSpace(Product.SKU) ||
            string.IsNullOrWhiteSpace(Product.Name) ||
            Product.CategoryId == 0 ||
            Product.SupplierId == 0 ||
            Product.WarehouseId == 0)
        {
            MessageBox.Show("Veuillez remplir tous les champs obligatoires (y compris l'entrepôt).", 
                "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        
        DialogResult = true;
        Close();
    }
    
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
