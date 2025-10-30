using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddPurchaseOrderWindow : Window
    {
        public PurchaseOrder? CreatedOrder { get; private set; }
        private ObservableCollection<PurchaseOrderItem> Items { get; set; }

        public AddPurchaseOrderWindow()
        {
            InitializeComponent();
            Items = new ObservableCollection<PurchaseOrderItem>();
            ItemsDataGrid.ItemsSource = Items;
            Items.CollectionChanged += (s, e) => CalculateTotals();
            
            // Initialiser les dates
            OrderDatePicker.SelectedDate = DateTime.Now;
            DeliveryDatePicker.SelectedDate = DateTime.Now.AddDays(7);
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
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

            if (!decimal.TryParse(ItemCostTextBox.Text, out decimal cost) || cost <= 0)
            {
                MessageBox.Show("Le coût doit être un nombre positif.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var item = new PurchaseOrderItem
            {
                ProductSku = ItemSkuTextBox.Text,
                ProductName = ItemNameTextBox.Text,
                Quantity = quantity,
                UnitCost = cost
            };

            Items.Add(item);

            ItemSkuTextBox.Clear();
            ItemNameTextBox.Clear();
            ItemQuantityTextBox.Text = "1";
            ItemCostTextBox.Clear();
            ItemSkuTextBox.Focus();
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is PurchaseOrderItem item)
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
            if (string.IsNullOrWhiteSpace(SupplierNameTextBox.Text))
            {
                MessageBox.Show("Le nom du fournisseur est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Items.Count == 0)
            {
                MessageBox.Show("Ajoutez au moins un article à la commande.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CreatedOrder = new PurchaseOrder
            {
                OrderId = $"CA-{DateTime.Now:yyyy}-{new Random().Next(1000, 9999)}",
                OrderDate = OrderDatePicker.SelectedDate ?? DateTime.Now,
                ExpectedDeliveryDate = DeliveryDatePicker.SelectedDate ?? DateTime.Now.AddDays(7),
                SupplierName = SupplierNameTextBox.Text,
                SupplierContact = SupplierContactTextBox.Text,
                Items = Items.ToList(),
                Status = (StatusComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "En attente",
                Notes = NotesTextBox.Text
            };

            CreatedOrder.CalculateTotals();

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
