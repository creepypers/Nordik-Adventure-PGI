using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views;

public class RestockProduct
{
    public bool IsSelected { get; set; } = true;
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int Threshold { get; set; }
    public int OrderQuantity { get; set; }
}

public partial class RestockWindow : Window
{
    public ObservableCollection<RestockProduct> Products { get; set; }
    
    public RestockWindow(IEnumerable<Product> lowStockProducts)
    {
        InitializeComponent();
        
        Products = new ObservableCollection<RestockProduct>(
            lowStockProducts.Select(p => new RestockProduct
            {
                SKU = p.SKU,
                Name = p.Name,
                Quantity = p.Quantity,
                Threshold = p.Threshold,
                OrderQuantity = (p.Threshold * 2) - p.Quantity
            })
        );
        
        ProductsGrid.ItemsSource = Products;
    }
    
    private void CreateOrder_Click(object sender, RoutedEventArgs e)
    {
        var selectedProducts = Products.Where(p => p.IsSelected && p.OrderQuantity > 0).ToList();
        
        if (!selectedProducts.Any())
        {
            MessageBox.Show("Veuillez sélectionner au moins un produit avec une quantité à commander.", 
                "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        
        MessageBox.Show($"Commande créée pour {selectedProducts.Count} produit(s).", 
            "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
        
        DialogResult = true;
        Close();
    }
    
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
