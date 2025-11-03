using System.Windows;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views;

public partial class AddEditProductWindow : Window
{
    public Product Product { get; set; }
    public bool IsEditMode { get; set; }
    private readonly CategoryService _categoryService;
    private readonly SupplierService _supplierService;
    
    public AddEditProductWindow(Product? product = null)
    {
        InitializeComponent();
        
        _categoryService = new CategoryService();
        _supplierService = new SupplierService();
        
        LoadComboBoxData();
        
        if (product != null)
        {
            IsEditMode = true;
            Product = new Product
            {
                SKU = product.SKU,
                Name = product.Name,
                Category = product.Category,
                Quantity = product.Quantity,
                Threshold = product.Threshold,
                Supplier = product.Supplier,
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
        
        DataContext = Product;
    }
    
    private void LoadComboBoxData()
    {
        // Charger les catégories actives
        var categories = _categoryService.GetActiveCategories();
        CategoryComboBox.ItemsSource = categories;
        
        // Charger les fournisseurs actifs
        var suppliers = _supplierService.GetActiveSuppliers();
        SupplierComboBox.ItemsSource = suppliers;
    }
    
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        // Validation basique
        if (string.IsNullOrWhiteSpace(Product.SKU) ||
            string.IsNullOrWhiteSpace(Product.Name) ||
            string.IsNullOrWhiteSpace(Product.Category) ||
            string.IsNullOrWhiteSpace(Product.Supplier))
        {
            MessageBox.Show("Veuillez remplir tous les champs obligatoires.", 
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
