using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddSaleWindow : Window
    {
        public Sale? CreatedSale { get; private set; }
        private ObservableCollection<SaleItem> Items { get; set; }
        private Product? SelectedProduct { get; set; }
        private Customer? SelectedCustomer { get; set; }

        public AddSaleWindow()
        {
            InitializeComponent();
            Items = new ObservableCollection<SaleItem>();
            Items.CollectionChanged += (s, e) => CalculateTotals();
            
            // Charger les données
            LoadProducts();
            LoadCustomers();
        }

        private void LoadProducts()
        {
            var availableProducts = ProductService.GetAvailableProducts();
            ProductComboBox.ItemsSource = availableProducts;
            
            if (availableProducts.Any())
            {
                ProductComboBox.SelectedIndex = 0;
            }
        }

        private void LoadCustomers()
        {
            var customers = CustomerService.GetAllCustomers();
            CustomerComboBox.ItemsSource = customers;
            
            if (customers.Any())
            {
                CustomerComboBox.SelectedIndex = 0;
            }
        }

        private void CustomerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomerComboBox.SelectedItem is Customer customer)
            {
                SelectedCustomer = customer;
                
                // Afficher les informations du client
                var companyInfo = !string.IsNullOrEmpty(customer.Company) ? $" | 🏢 {customer.Company}" : "";
                var purchaseInfo = customer.TotalOrders > 0 ? $" | 🛒 {customer.TotalOrders} commandes ({customer.TotalPurchases:C})" : " | 🆕 Nouveau client";
                
                CustomerInfoTextBlock.Text = $"📞 {customer.Phone} | 📧 {customer.Email}{companyInfo}{purchaseInfo}";
                CustomerInfoTextBlock.Visibility = Visibility.Visible;
            }
            else
            {
                CustomerInfoTextBlock.Visibility = Visibility.Collapsed;
            }
        }

        private void ProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductComboBox.SelectedItem is Product product)
            {
                SelectedProduct = product;
                ItemPriceTextBox.Text = product.SalePrice.ToString("F2");
                
                // Afficher les informations du produit
                ProductInfoTextBlock.Text = $"📦 Stock disponible: {product.Quantity} | 🏷️ Catégorie: {product.Category} | 🏭 Fournisseur: {product.Supplier}";
                ProductInfoTextBlock.Visibility = Visibility.Visible;
                
                // Avertissement si stock faible
                if (product.IsLowStock)
                {
                    ProductInfoTextBlock.Text += " ⚠️ Stock faible!";
                    ProductInfoTextBlock.Foreground = System.Windows.Media.Brushes.Orange;
                }
                else
                {
                    ProductInfoTextBlock.Foreground = System.Windows.Media.Brushes.Gray;
                }
            }
            else
            {
                ProductInfoTextBlock.Visibility = Visibility.Collapsed;
            }
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (SelectedProduct == null)
            {
                MessageBox.Show("Veuillez sélectionner un produit.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(ItemQuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("La quantité doit être un nombre positif.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Vérifier la disponibilité en stock
            if (quantity > SelectedProduct.Quantity)
            {
                MessageBox.Show($"Stock insuffisant. Quantité disponible : {SelectedProduct.Quantity}", 
                    "Stock insuffisant", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Vérifier si le produit n'est pas déjà dans la liste
            var existingItem = Items.FirstOrDefault(i => i.ProductSku == SelectedProduct.SKU);
            if (existingItem != null)
            {
                // Mettre à jour la quantité existante
                int newQuantity = existingItem.Quantity + quantity;
                if (newQuantity > SelectedProduct.Quantity)
                {
                    MessageBox.Show($"Stock insuffisant. Quantité disponible : {SelectedProduct.Quantity}", 
                        "Stock insuffisant", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                existingItem.Quantity = newQuantity;
            }
            else
            {
                // Ajouter un nouvel article
                var item = new SaleItem
                {
                    ProductSku = SelectedProduct.SKU,
                    ProductName = SelectedProduct.Name,
                    Quantity = quantity,
                    UnitPrice = SelectedProduct.SalePrice
                };
                Items.Add(item);
            }

            // Réinitialiser la quantité
            ItemQuantityTextBox.Text = "1";
            ItemQuantityTextBox.Focus();
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is SaleItem item)
            {
                Items.Remove(item);
            }
        }

        private void CalculateTotals()
        {
            decimal subtotal = Items.Sum(i => i.Total);
            decimal tps = Math.Round(subtotal * 0.05m, 2);
            decimal tvq = Math.Round(subtotal * 0.09975m, 2);
            decimal total = subtotal + tps + tvq;

            SubtotalText.Text = $"{subtotal:C}";
            TpsText.Text = $"{tps:C}";
            TvqText.Text = $"{tvq:C}";
            TotalText.Text = $"{total:C}";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (SelectedCustomer == null)
                {
                    MessageBox.Show("Veuillez sélectionner un client.", "Validation", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (Items.Count == 0)
                {
                    MessageBox.Show("Ajoutez au moins un article à la vente.", "Validation", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Créer la vente
                var newSale = new Sale
                {
                    Date = SaleDatePicker.SelectedDate ?? DateTime.Now,
                    CustomerName = SelectedCustomer.Name,
                    Items = Items.ToList(),
                    PaymentMethod = (PaymentMethodComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Comptant",
                    PaymentStatus = (PaymentStatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Payé"
                };

                newSale.CalculateTotals();

                // Utiliser le service pour créer la vente (qui gère automatiquement les stocks et statistiques client)
                SaleService.CreateSale(newSale);
                
                CreatedSale = newSale;
                DialogResult = true;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Erreur de validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur inattendue lors de la création de la vente: {ex.Message}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
