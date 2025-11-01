using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddInvoiceItemWindow : Window
    {
        public InvoiceItem InvoiceItem { get; private set; }

        public AddInvoiceItemWindow()
        {
            InitializeComponent();
            InvoiceItem = new InvoiceItem();
            UpdateTotal();
        }

        private void QuantityOrPrice_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            if (int.TryParse(QuantityTextBox.Text, out int quantity) && 
                decimal.TryParse(UnitPriceTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal unitPrice))
            {
                decimal total = quantity * unitPrice;
                TotalTextBlock.Text = total.ToString("C");
            }
            else
            {
                TotalTextBlock.Text = "0,00 €";
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(DescriptionComboBox.Text))
            {
                MessageBox.Show("Veuillez saisir une description.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DescriptionComboBox.Focus();
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Veuillez saisir une quantité valide.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityTextBox.Focus();
                return;
            }

            if (!decimal.TryParse(UnitPriceTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Veuillez saisir un prix unitaire valide.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                UnitPriceTextBox.Focus();
                return;
            }

            // Créer l'article
            InvoiceItem = new InvoiceItem
            {
                Description = DescriptionComboBox.Text,
                Quantity = quantity,
                UnitPrice = unitPrice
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