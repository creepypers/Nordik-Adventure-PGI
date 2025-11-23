using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views;

public class RestockProduct
{
    public bool IsSelected { get; set; } = true;
    public int ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int Threshold { get; set; }
    public int OrderQuantity { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal Cost { get; set; }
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
                ProductId = p.ProductId,
                SKU = p.SKU,
                Name = p.Name,
                Quantity = p.Quantity,
                Threshold = p.Threshold,
                OrderQuantity = (p.Threshold * 2) - p.Quantity,
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier?.Name ?? "Inconnu",
                Cost = p.Cost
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

        try 
        {
            // Group by supplier to create separate orders
            var ordersBySupplier = selectedProducts.GroupBy(p => p.SupplierId);
            int ordersCreated = 0;

            foreach (var supplierGroup in ordersBySupplier)
            {
                var firstProduct = supplierGroup.First();
                var order = new PurchaseOrder
                {
                    OrderDate = DateTime.Now,
                    OrderId = $"PO-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}",
                    OrderNumber = $"CMD-{DateTime.Now:yyyyMMdd}-{supplierGroup.Key}",
                    SupplierId = supplierGroup.Key,
                    SupplierName = firstProduct.SupplierName,
                    Status = "En attente",
                    Items = new List<PurchaseOrderItem>()
                };

                foreach (var product in supplierGroup)
                {
                    order.Items.Add(new PurchaseOrderItem
                    {
                        ProductId = product.ProductId,
                        ProductSku = product.SKU,
                        ProductName = product.Name,
                        Quantity = product.OrderQuantity,
                        UnitCost = product.Cost
                    });
                }

                order.CalculateTotals();
                PurchaseOrderService.AddPurchaseOrder(order);
                ordersCreated++;
            }
            
            MessageBox.Show($"{ordersCreated} commande(s) créée(s) avec succès pour {selectedProducts.Count} produit(s).", 
                "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
            
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la création des commandes : {ex.Message}", 
                "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
