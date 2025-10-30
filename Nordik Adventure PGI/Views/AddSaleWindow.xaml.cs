using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddSaleWindow : Window
    {
        public Sale? CreatedSale { get; private set; }
        private ObservableCollection<SaleItem> Items { get; set; }

        public AddSaleWindow()
        {
            InitializeComponent();
            Items = new ObservableCollection<SaleItem>();
            ItemsDataGrid.ItemsSource = Items;
            Items.CollectionChanged += (s, e) => CalculateTotals();
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(ItemSkuTextBox.Text))
            {
                MessageBox.Show("Le SKU est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ItemNameTextBox.Text))
            {
                MessageBox.Show("Le nom du produit est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(ItemQuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("La quantité doit être un nombre positif.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(ItemPriceTextBox.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Le prix doit être un nombre positif.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ajouter l'article
            var item = new SaleItem
            {
                ProductSku = ItemSkuTextBox.Text,
                ProductName = ItemNameTextBox.Text,
                Quantity = quantity,
                UnitPrice = price
            };

            Items.Add(item);

            // Réinitialiser les champs
            ItemSkuTextBox.Clear();
            ItemNameTextBox.Clear();
            ItemQuantityTextBox.Text = "1";
            ItemPriceTextBox.Clear();
            ItemSkuTextBox.Focus();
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
            // Validation
            if (string.IsNullOrWhiteSpace(CustomerNameTextBox.Text))
            {
                MessageBox.Show("Le nom du client est obligatoire.", "Validation", 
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
            CreatedSale = new Sale
            {
                SaleId = $"V-{DateTime.Now:yyyy}-{new Random().Next(1000, 9999)}",
                Date = SaleDatePicker.SelectedDate ?? DateTime.Now,
                CustomerName = CustomerNameTextBox.Text,
                Items = Items.ToList(),
                PaymentMethod = (PaymentMethodComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Comptant",
                PaymentStatus = (PaymentStatusComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Payé"
            };

            CreatedSale.CalculateTotals();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
