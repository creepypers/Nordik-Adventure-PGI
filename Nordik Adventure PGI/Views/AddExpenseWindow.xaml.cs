using System;
using System.Windows;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddExpenseWindow : Window
    {
        public Expense? CreatedExpense { get; private set; }

        public AddExpenseWindow()
        {
            InitializeComponent();
            ExpenseDatePicker.SelectedDate = DateTime.Now;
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
                ExpenseId = $"D-{DateTime.Now:yyyy}-{new Random().Next(1000, 9999)}",
                Date = ExpenseDatePicker.SelectedDate ?? DateTime.Now,
                Category = (CategoryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Autre",
                Description = DescriptionTextBox.Text,
                Supplier = SupplierTextBox.Text,
                Amount = amount,
                PaymentMethod = (PaymentMethodComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Virement bancaire",
                Reference = ReferenceTextBox.Text,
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
