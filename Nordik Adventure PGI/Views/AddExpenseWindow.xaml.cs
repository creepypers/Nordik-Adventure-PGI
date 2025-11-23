using System;
using System.Windows;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddExpenseWindow : Window
    {
        public Expense? CreatedExpense { get; private set; }

        public AddExpenseWindow()
        {
            InitializeComponent();
            ExpenseDatePicker.SelectedDate = DateTime.Now;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Load Suppliers
                var suppliers = SupplierService.GetAllSuppliers();
                SupplierComboBox.ItemsSource = suppliers;

                // Load Purchase Orders for Reference
                var orders = PurchaseOrderService.GetAllPurchaseOrders();
                ReferenceComboBox.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                // Silently fail or log if DB is not accessible yet
                System.Diagnostics.Debug.WriteLine($"Error loading data: {ex.Message}");
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show("La description est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(AmountTextBox.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Le montant doit être un nombre positif.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CreatedExpense = new Expense
            {
                Date = ExpenseDatePicker.SelectedDate ?? DateTime.Now,
                Category = (CategoryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Autre",
                Description = DescriptionTextBox.Text,
                Supplier = SupplierComboBox.Text, // Use Text property to allow custom entry if IsEditable=True
                Amount = amount,
                PaymentMethod = (PaymentMethodComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Virement bancaire",
                Reference = ReferenceComboBox.Text, // Use Text property
                Status = (StatusComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Payée"
            };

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
