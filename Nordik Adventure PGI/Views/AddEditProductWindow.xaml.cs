using System.Windows;
using Nordik_Adventure_PGI.Models;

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
        }
        else
        {
            IsEditMode = false;
            Product = new Product
            {
                Status = ProductStatus.Active
            };
            Title = "Ajouter un produit";
        }
        
        DataContext = Product;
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
